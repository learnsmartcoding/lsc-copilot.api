using LSC.Copilot.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IYouTubeService
    {
        Task<string> GetUploadsPlaylistId(string channelId);
        Task<List<string>> GetVideosFromPlaylist(string playlistId);
        Task<List<YouTubeVideoDetails>> GetVideosFromPlaylist(string playlistId, int pageNumber = 10);
    }
}
