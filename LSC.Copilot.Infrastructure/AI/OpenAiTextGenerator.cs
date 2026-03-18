using LSC.Copilot.Application.Features.Copilot;
using LSC.Copilot.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LSC.Copilot.Infrastructure.AI;

public sealed class OpenAiTextGenerator : IAiTextGenerator
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _opt;

    public OpenAiTextGenerator(HttpClient http, IOptions<OpenAiOptions> opt)
    {
        _http = http;
        _opt = opt.Value;
    }

    public async Task<string> GenerateAnswerAsync(
        string question,
        string languageUsed,
        IReadOnlyList<AiVideoContext> videos,
        CancellationToken ct)
    {
        var system = BuildSystemPrompt(languageUsed);
        var context = BuildContextBlock(videos);

        var payload = new
        {
            model = _opt.Model,
            // Responses API supports a simple string input, but we’ll pass structured messages for a strong system instruction.
            input = new object[]
            {
                new {
                    role = "system",
                    content = new object[] { new { type = "input_text", text = system } }
                },
                new {
                    role = "user",
                    content = new object[] { new { type = "input_text", text = $"{question}\n\n{context}" } }
                }
            },
            temperature = 0.2,
            max_output_tokens = 350,
            store = false
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, $"{_opt.BaseUrl.TrimEnd('/')}/v1/responses");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _opt.ApiKey); // Bearer auth :contentReference[oaicite:3]{index=3}
        req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var res = await _http.SendAsync(req, ct);
        var json = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"OpenAI error {(int)res.StatusCode}: {json}");

        return ExtractText(json).Trim();
    }

    private static string BuildSystemPrompt(string languageUsed)
    {
        var lang = languageUsed == "ta" ? "Tamil" : "English";
        return $"""
You are Learn Smart Coding Copilot.
Answer in {lang}.
Be concise (5–10 lines). If unsure, say so briefly.
Do NOT invent videos. Use only the provided video list.
Do NOT output raw JSON.
""";
    }

    private static string BuildContextBlock(IReadOnlyList<AiVideoContext> videos)
    {
        // keep prompt small/cheap
        var top = videos.Take(6).ToList();

        var lines = top.Select((v, i) =>
            $"{i + 1}) {v.Title}\n   URL: {v.VideoUrl}\n   Why: {v.Why}\n   Snippet: {Trim(v.Snippet, 260)}");

        return "Candidate videos:\n" + string.Join("\n\n", lines);
    }

    private static string Trim(string? s, int max)
    {
        s ??= "";
        s = s.Replace("\r", " ").Replace("\n", " ").Trim();
        return s.Length <= max ? s : s[..max] + "…";
    }

    private static string ExtractText(string responseJson)
    {
        // Docs note: SDKs often provide output_text as a convenience, but output can be complex. :contentReference[oaicite:4]{index=4}
        using var doc = JsonDocument.Parse(responseJson);
        var root = doc.RootElement;

        // Try output_text first (if present)
        if (root.TryGetProperty("output_text", out var outputText) && outputText.ValueKind == JsonValueKind.String)
            return outputText.GetString() ?? "";

        // Fallback: walk output[].content[].text
        if (!root.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Array)
            return "";

        var sb = new StringBuilder();
        foreach (var item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
                continue;

            foreach (var c in content.EnumerateArray())
            {
                // Some content items use {type:"output_text", text:"..."} or similar
                if (c.TryGetProperty("text", out var textEl) && textEl.ValueKind == JsonValueKind.String)
                {
                    var t = textEl.GetString();
                    if (!string.IsNullOrWhiteSpace(t))
                        sb.AppendLine(t);
                }
            }
        }
        return sb.ToString();
    }


    public async Task<string> GenerateGroundedAnswerAsync(
        string question,
        string languageUsed,
        IReadOnlyList<CitationItem> citations,
        CancellationToken ct)
    {
        var system = BuildGroundedSystemPrompt(languageUsed);
        var context = BuildCitationsBlock(citations);

        var payload = new
        {
            model = _opt.Model,
            input = new object[]
            {
                new { role = "system", content = new object[] { new { type = "input_text", text = system } } },
                new { role = "user", content = new object[] { new { type = "input_text", text = $"{question}\n\n{context}" } } }
            },
            temperature = 0.1,
            max_output_tokens = 420,
            store = false
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, $"{_opt.BaseUrl.TrimEnd('/')}/v1/responses");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _opt.ApiKey);
        req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var res = await _http.SendAsync(req, ct);
        var json = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"OpenAI error {(int)res.StatusCode}: {json}");

        return ExtractText(json).Trim();
    }

    private static string BuildGroundedSystemPrompt(string languageUsed)
    {
        var lang = languageUsed == "ta" ? "Tamil" : "English";
        return $"""
You are Learn Smart Coding Copilot.
Answer in {lang}.

Rules:
- Use ONLY the provided sources.
- After every important sentence, include citations like [1] or [1][3].
- If the sources do not contain enough info, say "Not enough information in the sources" and recommend what to watch.
- Do NOT invent video titles, links, or facts.
Output format:
1) Answer (short, 5–10 lines) with citations
2) Sources used: list only the citation ids you actually used (example: [1], [3])
""";
    }

    private static string BuildCitationsBlock(IReadOnlyList<CitationItem> citations)
    {
        var top = citations.Take(10).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("Sources:");
        foreach (var c in top)
        {
            sb.AppendLine($"[{c.Id}] Title: {c.Title}");
            sb.AppendLine($"URL: {c.Url}");
            sb.AppendLine($"Snippet: {c.Snippet}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
