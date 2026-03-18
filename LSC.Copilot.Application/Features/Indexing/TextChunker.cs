using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LSC.Copilot.Application.Features.Indexing
{
    public static class TextChunker
    {
        public static IReadOnlyList<ChunkItem> Chunk(string text, int chunkSize = 900, int overlap = 120)
        {
            text = Normalize(text);
            if (text.Length == 0) return Array.Empty<ChunkItem>();

            var items = new List<ChunkItem>();
            int idx = 0;
            int start = 0;

            while (start < text.Length)
            {
                int end = Math.Min(text.Length, start + chunkSize);
                var chunk = text.Substring(start, end - start).Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    items.Add(new ChunkItem(
                        Index: idx++,
                        Text: chunk,
                        StartOffset: start,
                        EndOffset: end,
                        Hash32: Sha256_32(chunk)
                    ));
                }

                if (end >= text.Length) break;
                start = Math.Max(0, end - overlap);
            }

            return items;
        }

        private static string Normalize(string s)
            => (s ?? "").Replace("\r", " ").Replace("\n", " ").Trim();

        private static byte[] Sha256_32(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return bytes.Take(32).ToArray();
        }

        public sealed record ChunkItem(int Index, string Text, int StartOffset, int EndOffset, byte[] Hash32);
    }
}
