using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.Services.Creators;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CreatorIntelligence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CreatorsController : ControllerBase
{
    private readonly ICreatorRegistrationService _registrationService;
    private readonly ICreatorQueryService _creatorQueryService;
    private readonly ICreatorProfileService _creatorProfileService;

    public CreatorsController(
        ICreatorRegistrationService registrationService, ICreatorProfileService creatorProfileService,
        ICreatorQueryService creatorQueryService)
    {
        _registrationService = registrationService;
        _creatorQueryService = creatorQueryService;
        _creatorProfileService = creatorProfileService;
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

            return StatusCode(StatusCodes.Status201Created, result);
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

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var creator = await _creatorQueryService.GetByIdAsync(
            id,
            cancellationToken);

        if (creator is null)
            return NotFound(new
            {
                message = "Creator not found."
            });

        return Ok(creator);
    }

    [HttpPut("{id:guid}/profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProfile(
    Guid id,
    [FromBody] UpdateCreatorProfileRequest request,
    CancellationToken cancellationToken)
    {
        try
        {
            var result = await _creatorProfileService.UpdateAsync(
                id, request, cancellationToken);

            if (result is null)
                return NotFound(new { message = "Creator not found." });

            return Ok(result);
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