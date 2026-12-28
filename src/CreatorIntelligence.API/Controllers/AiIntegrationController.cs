
using CreatorIntelligence.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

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
            await _analysisService.AnalyzeAndSaveAsync(
                cancellationToken);

            return Ok(new
            {
                message = "Creator Intelligence analysis saved successfully."
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new
                {
                    message = "Could not connect to Python AI service."
                });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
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
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new
                {
                    message = "Could not connect to Python AI service."
                });
        }
    }
}
