using LSC.Copilot.Api.Contracts.Copilot;
using LSC.Copilot.Application.DTOs;
using LSC.Copilot.Application.Features.Copilot;
using LSC.Copilot.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using LSC.Copilot.Api.Helpers;


namespace LSC.Copilot.Api.Controllers;

[ApiController]
[Route("api/copilot")]
public sealed class CopilotController : ControllerBase
{
    private readonly RecommendVideosService _reco;
    // constructor inject IAiTextGenerator
    private readonly IAiTextGenerator _ai;

    private readonly SemanticChunkSearchService _semantic;
    private readonly ICopilotActivityRepository _activity;

    public CopilotController(
        RecommendVideosService reco,
        IAiTextGenerator aiText,
        SemanticChunkSearchService semantic,
        ICopilotActivityRepository activity)
    {
        _reco = reco;
        _ai = aiText;
        _semantic = semantic;
        _activity = activity;
    }



    [HttpPost("query")]
    public async Task<ActionResult<CopilotQueryResponse>> Query([FromBody] CopilotQueryRequest req, CancellationToken ct)
    {
        var question = (req.Question ?? "").Trim();
        if (string.IsNullOrWhiteSpace(question))
            return BadRequest("Question is required.");

        if (question.Length > 800)
            question = question[..800];

        var languageUsed = (req.Language ?? "auto").Trim().ToLowerInvariant();
        if (languageUsed == "auto")
            languageUsed = DetectLanguage(question);

        var modeUsed = (req.Mode ?? "recommend_only").Trim().ToLowerInvariant();

        var topK = Math.Clamp(req.TopK <= 0 ? 8 : req.TopK, 1, 12);

        // Keyword-ish recommendations (your existing service)
        var ranked = await _reco.RecommendAsync(question, topK, ct);

        var response = new CopilotQueryResponse
        {
            LanguageUsed = languageUsed,
            ModeUsed = modeUsed,
            Recommendations = ranked.Select(x => new VideoRecommendationDto
            {
                VideoId = x.video.VideoId,
                Title = x.video.Title,
                VideoUrl = x.video.VideoUrl,
                ThumbnailUrl = x.video.ThumbnailUrl,
                PublishedAt = x.video.PublishedAt,
                Why = x.why,
                Score = Math.Round(x.score, 4)
            }).ToList()
        };

        if (modeUsed != "answer_plus_recommend")
            return Ok(response);

        // === Semantic citations ===
        var cites = await _semantic.SearchAsync(question, topK: 12, ct);

        var deduped = cites
            .GroupBy(x => x.cite.VideoId)
            .Select(g => g.OrderByDescending(x => x.score).First())
            .OrderByDescending(x => x.score)
            .Take(6)
            .ToList();

        double topScore = deduped.Count > 0 ? deduped[0].score : 0;
        bool lowConfidence = deduped.Count == 0 || topScore < 0.28;

        response.Citations = deduped.Select((x, i) => new CitationDto
        {
            // keep stable ids 1..N for UI + answer citations
            Id = i + 1,
            VideoId = x.cite.VideoId,
            Title = x.cite.Title,
            Url = x.cite.Url,
            ChunkIndex = x.cite.ChunkIndex,
            Snippet = x.cite.Snippet,
            Score = Math.Round(x.score, 6)
        }).ToList();

        if (lowConfidence)
        {
            response.Answer = languageUsed == "ta"
      ? "இந்த கேள்விக்கான தகவல் தற்போது உள்ள sources-ல் இல்லை..."
      : "I don’t have enough information in the indexed sources to answer confidently. I couldn’t find Rust/quantum-compiler content in the indexed videos.";

            // IMPORTANT: do not show unreliable citations
            response.Citations = new List<CitationDto>();
            // IMPORTANT: in low-confidence, show semantic-based recommendations (from citations),
            // not keyword-based "how to build" matches.
            response.Recommendations = response.Citations.Select(c => new VideoRecommendationDto
            {
                VideoId = c.VideoId,
                Title = c.Title ?? "",
                VideoUrl = c.Url ?? "",
                ThumbnailUrl = ranked.FirstOrDefault(r => r.video.VideoId == c.VideoId).video?.ThumbnailUrl
                               ?? "", // best-effort
                PublishedAt = ranked.FirstOrDefault(r => r.video.VideoId == c.VideoId).video?.PublishedAt
                              ?? default,
                Why = "Closest semantic match from indexed sources",
                Score = Math.Round(c.Score, 4)
            }).ToList();

            return Ok(response);
        }

        // Grounded answer using semantic citations
        var citationItems = response.Citations.Select(c =>
        {
            var snip = (c.Snippet ?? "");
            if (snip.Length > 260) snip = snip[..260] + "…";
            return new CitationItem(
                Id: c.Id,
                VideoId: c.VideoId ?? "",
                Title: c.Title ?? "",
                Url: c.Url ?? "",
                ChunkIndex: c.ChunkIndex,
                Snippet: snip
            );
        }).ToList();

        try
        {
            response.Answer = await _ai.GenerateGroundedAnswerAsync(question, languageUsed, citationItems, ct);
        }
        catch
        {
            response.Answer =
                languageUsed == "ta"
                    ? "AI பதிலை உருவாக்க முடியவில்லை (தற்காலிக பிழை). கீழே உள்ள வீடியோக்களை பயன்படுத்துங்கள்."
                    : "AI answer is temporarily unavailable. Please use the recommended videos below.";
        }

        var userId = UserIdHeader.ReadUserId(Request);
        if (!string.IsNullOrWhiteSpace(userId))
        {
            // save user's latest preference
            await _activity.UpsertPreferenceAsync(userId, languageUsed, modeUsed, ct);
        }

        // log query (even if userId is null, still saves for analytics)
        await _activity.LogQueryAsync(userId, question, languageUsed, modeUsed, ct);


        return Ok(response);
    }

    [HttpGet("history")]
    public async Task<ActionResult<IReadOnlyList<CopilotHistoryItemDto>>> History([FromQuery] int take = 10, CancellationToken ct = default)
    {
        var userId = UserIdHeader.ReadUserId(Request);
        if (string.IsNullOrWhiteSpace(userId))
            return Ok(Array.Empty<CopilotHistoryItemDto>());

        var items = await _activity.GetRecentQueriesAsync(userId, take, ct);

        return Ok(items.Select(x => new CopilotHistoryItemDto
        {
            QueryId = x.QueryId,
            Question = x.Question,
            Language = x.Language,
            ResponseMode = x.ResponseMode,
            CreatedAt = x.CreatedAt
        }).ToList());
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<CopilotPreferenceDto>> Preferences(CancellationToken ct)
    {
        var userId = UserIdHeader.ReadUserId(Request);
        if (string.IsNullOrWhiteSpace(userId))
            return Ok(new CopilotPreferenceDto());

        var pref = await _activity.GetPreferenceAsync(userId, ct);
        if (pref == null) return Ok(new CopilotPreferenceDto());

        return Ok(new CopilotPreferenceDto
        {
            Language = pref.Language,
            ResponseMode = pref.ResponseMode
        });
    }


    private static string DetectLanguage(string text)
    {
        // Simple heuristic MVP: Tamil unicode range check
        foreach (var ch in text)
        {
            if (ch >= 0x0B80 && ch <= 0x0BFF) return "ta";
        }
        return "en";
    }
}
