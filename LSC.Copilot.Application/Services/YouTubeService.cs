using LSC.Copilot.Application.DTOs;
using LSC.Copilot.Application.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace LSC.Copilot.Application.Services
{
    public class YouTubeService(HttpClient httpClient, IOptions<YouTubeOptions> options) : IYouTubeService
    {
        private readonly string _apiKey = options.Value.ApiKey;

        public async Task<string> GetUploadsPlaylistId(string channelId)
        {
            var url = $"https://www.googleapis.com/youtube/v3/channels?part=contentDetails&id={channelId}&key={_apiKey}";
            var response = await httpClient.GetFromJsonAsync<ChannelResponse>(url);

            return response?.Items?.FirstOrDefault()?.ContentDetails?.RelatedPlaylists?.Uploads;
        }

        public async Task<List<string>> GetVideosFromPlaylist(string playlistId)
        {
            var url = $"https://www.googleapis.com/youtube/v3/playlistItems?part=snippet&playlistId={playlistId}&maxResults=50&key={_apiKey}";
            var response = await httpClient.GetFromJsonAsync<PlaylistResponse>(url);

            return response?.Items?.Select(item =>
                $"Title: {item.Snippet.Title}, URL: https://www.youtube.com/watch?v={item.Snippet.ResourceId.VideoId}").ToList();
        }

        public async Task<List<YouTubeVideoDetails>> GetVideosFromPlaylist(string playlistId, int pageNumber = 10)
        {
            var allVideos = new List<YouTubeVideoDetails>();
            string pageToken = null;

            for (int currentPage = 1; currentPage <= pageNumber; currentPage++)
            {
                var url = $"https://www.googleapis.com/youtube/v3/playlistItems?part=snippet&playlistId={playlistId}&maxResults=50&key={_apiKey}" +
                          (!string.IsNullOrEmpty(pageToken) ? $"&pageToken={pageToken}" : "");

                var response = await httpClient.GetFromJsonAsync<PlaylistResponse>(url);

                if (response?.Items != null)
                {
                    allVideos.AddRange(response.Items.Select(item => new YouTubeVideoDetails
                    {
                        Title = item.Snippet.Title,
                        Description = item.Snippet.Description, // Now captured
                        VideoId = item.Snippet.ResourceId.VideoId,
                        VideoUrl = $"https://www.youtube.com/watch?v={item.Snippet.ResourceId.VideoId}",
                        ThumbnailUrl = item.Snippet.Thumbnails?.High?.Url ?? item.Snippet.Thumbnails?.Medium?.Url,
                        PublishedAt = item.Snippet.PublishedAt
                    }));
                }

                if (string.IsNullOrEmpty(response?.NextPageToken))
                    break;

                pageToken = response.NextPageToken;
            }

            return allVideos;
        }

    }
}
