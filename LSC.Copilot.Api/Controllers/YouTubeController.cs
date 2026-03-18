using LSC.Copilot.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.Copilot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class YouTubeController : ControllerBase
    {
        private readonly YouTubeService _youtubeService;

        public YouTubeController(YouTubeService youtubeService)
        {
            _youtubeService = youtubeService;
        }

        [AllowAnonymous]
        [HttpGet("{channelId}")]
        public async Task<IActionResult> GetVideos(string channelId)
        {
            try
            {
                var playlistId = await _youtubeService.GetUploadsPlaylistId(channelId);
                if (string.IsNullOrEmpty(playlistId))
                    return NotFound("Uploads playlist not found for the channel.");

                var videos = await _youtubeService.GetVideosFromPlaylist(playlistId, 20);
                return Ok(videos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
