using System.ComponentModel.DataAnnotations;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.DTOs.Creators.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CreatorIntelligence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CreatorsController : ControllerBase
{
    private readonly ICreatorRegistrationService _registrationService;

    public CreatorsController(
        ICreatorRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCreatorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _registrationService.RegisterAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(Register),
                new { id = result.Id },
                result);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}