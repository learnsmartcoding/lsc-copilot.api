namespace LSC.Copilot.Api.Helpers;

public static class UserIdHeader
{
    public const string HeaderName = "X-User-Id";

    public static string? ReadUserId(HttpRequest req)
    {
        if (req.Headers.TryGetValue(HeaderName, out var values))
        {
            var v = values.ToString()?.Trim();
            if (!string.IsNullOrWhiteSpace(v) && v.Length <= 100) return v;
        }
        return null;
    }
}
