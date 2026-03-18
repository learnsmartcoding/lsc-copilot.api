using LSC.Copilot.Application.Features.Indexing;
using LSC.Copilot.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Features.Copilot
{
    public sealed class SemanticChunkSearchService
    {
        private readonly IVectorStoreRepository _repo;
        private readonly IEmbeddingGenerator _emb;

        public SemanticChunkSearchService(IVectorStoreRepository repo, IEmbeddingGenerator emb)
        {
            _repo = repo;
            _emb = emb;
        }

        public async Task<IReadOnlyList<(CitationItem cite, double score)>> SearchAsync(
            string question,
            int topK,
            CancellationToken ct)
        {
            topK = Math.Clamp(topK, 3, 20);

            var qEmb = await _emb.EmbedAsync(question, ct);
            var q = qEmb.Vector;

            var all = await _repo.GetAllEmbeddingsAsync(sourceType: 1, ct);

            var scored = all.Select(x =>
            {
                var v = VectorCodec.FromBytes(x.emb.Vector);
                var score = Cosine(q, v);

                var cite = new CitationItem(
                    Id: 0, // assign after sorting
                    VideoId: x.source.ExternalId ?? "",
                    Title: x.source.Title ?? "",
                    Url: x.source.Url ?? "",
                    ChunkIndex: x.chunk.ChunkIndex,
                    Snippet: Trim(x.chunk.ChunkText, 240)
                );

                return (cite, score);
            })
            .OrderByDescending(x => x.score)
            .Take(topK)
            .ToList();

            // assign citation ids [1..]
            for (int i = 0; i < scored.Count; i++)
                scored[i] = (scored[i].cite with { Id = i + 1 }, scored[i].score);

            return scored;
        }

        private static double Cosine(float[] a, float[] b)
        {
            // assumes same length
            double dot = 0, na = 0, nb = 0;
            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                na += a[i] * a[i];
                nb += b[i] * b[i];
            }
            if (na == 0 || nb == 0) return 0;
            return dot / (Math.Sqrt(na) * Math.Sqrt(nb));
        }

        private static string Trim(string s, int max)
        {
            s = (s ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            return s.Length <= max ? s : s[..max] + "…";
        }
    }
}
