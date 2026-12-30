
using CreatorIntelligence.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace CreatorIntelligence.API.Controllers;

[ApiController]
[Route("api/ai")]
public class AiIntegrationController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly ICampaignAnalysisService _analysisService;
    private readonly ICampaignAnalysisQueryService _queryService;

    public AiIntegrationController(
        IHttpClientFactory httpClientFactory,
        ICampaignAnalysisService analysisService,
        ICampaignAnalysisQueryService queryService)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://127.0.0.1:8000");

        _analysisService = analysisService;
        _queryService = queryService;
    }

    [HttpGet("health")]
    public async Task<IActionResult> CheckPythonService()
    {
        return await ForwardPythonRequest("/");
    }

    [HttpGet("creator-profile")]
    public async Task<IActionResult> GetCreatorProfile()
    {
        return await ForwardPythonRequest("/creator/profile");
    }

    [HttpGet("campaign-ideas")]
    public async Task<IActionResult> GetCampaignIdeas()
    {
        return await ForwardPythonRequest("/campaign/ideas");
    }

    [HttpGet("evidence")]
    public async Task<IActionResult> GetCampaignEvidence()
    {
        return await ForwardPythonRequest("/campaign/evidence");
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeCampaign(
        CancellationToken cancellationToken)
    {
        try
        {
            await _analysisService.AnalyzeAndSaveAsync(cancellationToken);

            return Ok(new
            {
                message = "Creator Intelligence analysis saved successfully."
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "Could not connect to Python AI service."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Could not save campaign analysis.",
                detail = ex.Message
            });
        }
    }

    [HttpGet("latest-analysis")]
    public async Task<IActionResult> GetLatestAnalysis(
        CancellationToken cancellationToken)
    {
        var result = await _queryService.GetLatestAnalysisAsync(
            cancellationToken);

        if (result == null)
            return NotFound(new { message = "No analysis found." });

        return Ok(result);
    }

    // Upload video and forward it to Python for transcription.
    [HttpPost("submissions/transcribe")]
    [RequestSizeLimit(110 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 110 * 1024 * 1024)]
    public async Task<IActionResult> TranscribeSubmission(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Please select a video."
            });
        }

        if (!Path.GetExtension(file.FileName).Equals(
            ".mp4", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Only MP4 videos are supported."
            });
        }

        if (file.Length > 100 * 1024 * 1024)
        {
            return BadRequest(new
            {
                message = "Video must be smaller than 100 MB."
            });
        }

        try
        {
            using var multipart = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            using var streamContent = new StreamContent(stream);

            streamContent.Headers.ContentType =
                new MediaTypeHeaderValue(
                    file.ContentType == "application/octet-stream"
                        ? "video/mp4"
                        : file.ContentType);

            multipart.Add(streamContent, "file", file.FileName);

            var response = await _httpClient.PostAsync(
                "/submission/transcribe",
                multipart,
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return new ContentResult
            {
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "Could not connect to Python AI service."
            });
        }
    }

    // Analyze an already-transcribed submission.
    [HttpPost("submissions/{submissionId:guid}/analyze")]
    public async Task<IActionResult> AnalyzeSubmission(
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.PostAsync(
                $"/submission/analyze/{submissionId}",
                null,
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return new ContentResult
            {
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "Could not connect to Python AI service."
            });
        }
    }

    private async Task<IActionResult> ForwardPythonRequest(
        string endpoint)
    {
        try
        {
            var response = await _httpClient.GetAsync(endpoint);
            var content = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "Could not connect to Python AI service."
            });
        }
    }
}
