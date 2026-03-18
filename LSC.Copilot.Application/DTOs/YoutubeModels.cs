using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.DTOs
{
    public class ChannelResponse
    {
        public string Kind { get; set; }
        public List<ChannelItem> Items { get; set; }
    }

    public class ChannelItem
    {
        public Snippet Snippet { get; set; }
        public ContentDetails ContentDetails { get; set; }
    }
    public class PlaylistItem
    {
        public PlaylistSnippet Snippet { get; set; }
    }

    public class PlaylistSnippet
    {
        public string Title { get; set; }
        public string Description { get; set; } // Add this
        public ResourceId ResourceId { get; set; }
        public DateTime? PublishedAt { get; set; } // Useful for sorting
        public Thumbnails Thumbnails { get; set; } // Adding thumbnails as they are "important"
    }

    // Add these to support Thumbnails
    public class Thumbnails
    {
        public ThumbnailDetails High { get; set; }
        public ThumbnailDetails Medium { get; set; }
    }

    public class ThumbnailDetails
    {
        public string Url { get; set; }
    }

    public class ResourceId
    {
        public string VideoId { get; set; }
    }

    public class Snippet
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class ContentDetails
    {
        public RelatedPlaylists RelatedPlaylists { get; set; }
    }

    public class RelatedPlaylists
    {
        public string Uploads { get; set; }
    }

    public class PlaylistResponse
    {
        public string Kind { get; set; }
        public List<PlaylistItem> Items { get; set; }
        public string NextPageToken { get; set; }
    }


    public class VideoSnippet
    {
        public string Title { get; set; }
        public string ResourceId { get; set; }
    }

    public class YouTubeOptions
    {
        public string ApiKey { get; set; }
    }

    public class YouTubeVideoDetails
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string VideoId { get; set; }
        public string VideoUrl { get; set; }
        public string ThumbnailUrl { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}
