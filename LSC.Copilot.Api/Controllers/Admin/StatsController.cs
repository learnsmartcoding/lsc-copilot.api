using LSC.Copilot.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LSC.Copilot.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/stats")]
public sealed class StatsController : ControllerBase
{
    private readonly IVideoRepository _videos;
    public StatsController(IVideoRepository videos) => _videos = videos;

    [HttpGet("videos/count")]
    public async Task<ActionResult<object>> CountVideos(CancellationToken ct)
        => Ok(new { count = await _videos.CountAsync(ct) });
}
