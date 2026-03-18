using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Infrastructure.AI;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LSC.Copilot.Infrastructure
{
    public sealed class OpenAiEmbeddingGenerator : IEmbeddingGenerator
    {
        private readonly HttpClient _http;
        private readonly OpenAiOptions _opt;

        public OpenAiEmbeddingGenerator(HttpClient http, IOptions<OpenAiOptions> opt)
        {
            _http = http;
            _opt = opt.Value;
        }

        public async Task<EmbeddingResult> EmbedAsync(string input, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Embedding input cannot be empty.", nameof(input));

            var payload = new
            {
                model = "text-embedding-3-small",
                input = input
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, $"{_opt.BaseUrl.TrimEnd('/')}/v1/embeddings");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _opt.ApiKey);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var res = await _http.SendAsync(req, ct);
            var json = await res.Content.ReadAsStringAsync(ct);

            if (!res.IsSuccessStatusCode)
                throw new InvalidOperationException($"OpenAI embeddings error {(int)res.StatusCode}: {json}");

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var model = root.GetProperty("model").GetString() ?? "text-embedding-3-small";
            var vecEl = root.GetProperty("data")[0].GetProperty("embedding");

            var vector = new float[vecEl.GetArrayLength()];
            int i = 0;
            foreach (var n in vecEl.EnumerateArray())
                vector[i++] = (float)n.GetDouble();

            return new EmbeddingResult(model, vector);
        }
    }
}
