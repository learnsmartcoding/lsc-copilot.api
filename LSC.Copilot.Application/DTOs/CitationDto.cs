using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.DTOs
{
   

    public sealed class CitationDto
    {
        public int Id { get; set; }
        public string VideoId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Url { get; set; } = "";
        public int ChunkIndex { get; set; }
        public string Snippet { get; set; } = "";
        public double Score { get; set; }
    }
}
