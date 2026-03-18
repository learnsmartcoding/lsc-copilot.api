using LSC.Copilot.Application.Features.Videos.Import;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LSC.Copilot.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/videos")]
public sealed class VideosAdminController : ControllerBase
{
    private readonly ImportVideosService _import;
    private readonly JsonSerializerOptions _jsonOptions;

    public VideosAdminController(ImportVideosService import)
    {
        _import = import;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    [HttpPost("import-seed")]
    public async Task<ActionResult> ImportSeed(CancellationToken ct)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data", "videos.seed.json");
        if (!System.IO.File.Exists(path))
            return NotFound($"Seed file not found at: {path}");

        var json = await System.IO.File.ReadAllTextAsync(path, ct);
        var items = JsonSerializer.Deserialize<List<YoutubeVideoDto>>(json, _jsonOptions) ?? [];

        // For now channelId/name are optional; you can pass later from YouTube API if you want.
        var result = await _import.ImportAsync(items, channelId: null, channelName: null, ct);
        return Ok(result);
    }

    [HttpPost("import-file")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ImportVideosResult>> ImportFile(
    [FromForm] ImportVideosFileRequest request,
    CancellationToken ct)
    {
        var file = request.File;
        if (file is null || file.Length == 0)
            return BadRequest("File is required.");

        using var stream = file.OpenReadStream();
        var items = await JsonSerializer.DeserializeAsync<List<YoutubeVideoDto>>(
            stream, _jsonOptions, ct) ?? [];

        var result = await _import.ImportAsync(items, channelId: null, channelName: null, ct);
        return Ok(result);
    }


}
