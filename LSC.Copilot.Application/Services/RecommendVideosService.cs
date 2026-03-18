using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using System.Text.RegularExpressions;

namespace LSC.Copilot.Application.Features.Copilot;

public sealed class RecommendVideosService
{
    private readonly IVideoSearchRepository _repo;

    // Common stopwords + your “spammy” words that dominate titles on YouTube
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "how","to","a","an","the","and","or","but","if","then","else",
        "in","on","at","of","for","from","with","without","into","via",
        "is","are","was","were","be","been","being",
        "this","that","these","those","it","its","you","your","we","our",
        "build","create","setup","set","up","guide","tutorial","tips","trick","tricks",
        "learn","beginner","beginners","easy","fast","quick","step","steps"
        //,"app","apps" // optional: keep if you want; removes a lot of generic matches
    };

    // Words that are valuable even if short (because they’re tech tokens)
    private static readonly HashSet<string> KeepShortTokens = new(StringComparer.OrdinalIgnoreCase)
    {
        "ai", "ml", "sql", "jwt", "api", "http", "c#", ".net", "net", "b2c", "ad"
    };

    public RecommendVideosService(IVideoSearchRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<(Video video, double score, string why)>> RecommendAsync(
        string question,
        int topK,
        CancellationToken ct)
    {
        topK = Math.Clamp(topK, 1, 15);
        var q = (question ?? string.Empty).Trim();

        if (q.Length < 3)
            return Array.Empty<(Video, double, string)>();

        // tokens + phrases (bigrams) like “azure devops”, “web app”
        var queryTokens = TokenizeWithBigrams(q);

        // If after stopwords we have almost nothing, do not guess wildly.
        // This prevents “how to build…” recommendations for nonsense.
        if (queryTokens.Count == 0)
            return Array.Empty<(Video, double, string)>();

        var all = await _repo.GetAllActiveAsync(ct);

        // Pre-lowercase for speed
        var ranked = all
            .Select(v =>
            {
                var title = v.Title ?? string.Empty;
                var desc = v.Description ?? string.Empty;

                // Phrase matches are stronger than single tokens
                var titleScore = ScoreText(title, queryTokens) * 2.3; // title heavier
                var descScore = ScoreText(desc, queryTokens) * 1.0;

                var recency = RecencyBoost(v.PublishedAt);

                var score = titleScore + descScore + recency;

                var why = BuildWhy(queryTokens, title, desc, recency > 0.05);

                return (video: v, score, why);
            })
            .OrderByDescending(x => x.score)
            .Take(topK)
            .ToList();

        return ranked;
    }

    private static List<string> TokenizeWithBigrams(string text)
    {
        text = (text ?? string.Empty).ToLowerInvariant();

        // Split into base tokens (keep # + . for c#, .net, etc.)
        var raw = Regex.Split(text, @"[^a-z0-9#+\.]+")
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .ToList();

        // Normalize a few common variants
        raw = raw.Select(NormalizeToken).ToList();

        // Filter: keep >=3 OR whitelisted short tech tokens
        var baseTokens = raw
            .Where(t => t.Length >= 3 || KeepShortTokens.Contains(t))
            .Where(t => !StopWords.Contains(t))
            .Distinct()
            .Take(25)
            .ToList();

        // Build bigrams from the *original token order* (before distinct)
        // Only if both words survived stopword filtering
        var keptSet = new HashSet<string>(baseTokens, StringComparer.OrdinalIgnoreCase);
        var bigrams = new List<string>();

        for (int i = 0; i < raw.Count - 1; i++)
        {
            var a = NormalizeToken(raw[i]);
            var b = NormalizeToken(raw[i + 1]);

            if (!keptSet.Contains(a) || !keptSet.Contains(b)) continue;

            // Example: “azure devops”, “web app”
            bigrams.Add($"{a} {b}");
        }

        // Prefer bigrams first in scoring/why (strong signal)
        var result = bigrams
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .Concat(baseTokens)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(30)
            .ToList();

        return result;
    }

    private static string NormalizeToken(string t)
    {
        if (string.IsNullOrWhiteSpace(t)) return string.Empty;

        // Normalize common tech forms
        if (t == "dotnet") return ".net";
        if (t == "aspnet") return "asp.net";
        if (t == "webapi") return "web api";
        if (t == "devops") return "devops";
        return t;
    }

    private static double ScoreText(string text, List<string> tokens)
    {
        if (string.IsNullOrWhiteSpace(text) || tokens.Count == 0) return 0;

        var t = text.ToLowerInvariant();
        double score = 0;

        foreach (var token in tokens)
        {
            if (!t.Contains(token)) continue;

            // bigram phrase match is worth more
            score += token.Contains(' ') ? 2.2 : 1.0;
        }

        // Normalize: prevent long queryTokens from inflating
        return score / Math.Max(6.0, tokens.Count);
    }

    private static double RecencyBoost(DateTimeOffset publishedAt)
    {
        // Small boost for newer videos (max ~0.25)
        var days = (DateTimeOffset.UtcNow - publishedAt).TotalDays;
        if (days < 0) days = 0;

        if (days <= 30) return 0.25;
        if (days <= 90) return 0.15;
        if (days <= 365) return 0.08;
        return 0;
    }

    private static string BuildWhy(List<string> tokens, string title, string desc, bool isRecent)
    {
        // Prefer showing phrase hits
        var hits = tokens
            .Where(t => title.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                        desc.Contains(t, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(t => t.Contains(' ')) // phrases first
            .Take(4)
            .ToList();

        var why = hits.Count > 0
            ? $"Matches: {string.Join(", ", hits)}"
            : "Matches your topic keywords";

        if (isRecent) why += " • Recent upload";
        return why;
    }
}
