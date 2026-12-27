
using Microsoft.AspNetCore.Mvc;

namespace CreatorIntelligence.API.Controllers;

[ApiController]
[Route("api/ai")]
public class AiIntegrationController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public AiIntegrationController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://127.0.0.1:8000");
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

    private async Task<IActionResult> ForwardPythonRequest(string endpoint)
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
                new { message = "Could not connect to Python AI service." }
            );
        }
    }
}
