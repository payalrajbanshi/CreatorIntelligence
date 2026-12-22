using System.ComponentModel.DataAnnotations;
using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;
using CreatorIntelligence.Domain.Entities;

namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorRegistrationService : ICreatorRegistrationService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorRegistrationService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<CreatorRegistrationResponse> RegisterAsync(
        RegisterCreatorRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);

        string email = request.Email.Trim();
        string username = request.Username.Trim();

        if (await _creatorRepository.ExistsByEmailAsync(
                email, cancellationToken))
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        if (await _creatorRepository.ExistsByUsernameAsync(
                username, cancellationToken))
        {
            throw new InvalidOperationException(
                "This username is already taken.");
        }

        var creator = new Creator
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Username = username,

            Profile = new CreatorProfile
            {
                ExperienceLevel = request.ExperienceLevel.Trim(),
                Bio = NormalizeOptionalValue(request.Bio),
                PreferredFormat = NormalizeOptionalValue(request.PreferredFormat)
            },

            Niches = NormalizeList(request.Niches)
                .Select(niche => new CreatorNiche
                {
                    NicheName = niche
                }).ToList(),

            ContentStyles = NormalizeList(request.ContentStyles)
                .Select(style => new CreatorContentStyle
                {
                    StyleName = style
                }).ToList()
        };

        await _creatorRepository.AddAsync(creator, cancellationToken);

        await _creatorRepository.SaveChangesAsync(cancellationToken);

        return new CreatorRegistrationResponse
        {
            Id = creator.Id,
            FullName = creator.FullName,
            Email = creator.Email,
            Username = creator.Username,
            ExperienceLevel = creator.Profile!.ExperienceLevel,
            CreatedAt = creator.CreatedAt
        };
    }

    private static void ValidateRequest(RegisterCreatorRequest request)
    {
        if (request is null)
            throw new ValidationException("Registration data is required.");

        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ValidationException("Full name is required.");

        if (request.FullName.Trim().Length > 150)
            throw new ValidationException("Full name cannot exceed 150 characters.");

        if (string.IsNullOrWhiteSpace(request.Email) ||
            !new EmailAddressAttribute().IsValid(request.Email.Trim()))
            throw new ValidationException("A valid email address is required.");

        if (request.Email.Trim().Length > 255)
            throw new ValidationException("Email cannot exceed 255 characters.");

        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ValidationException("Username is required.");

        if (request.Username.Trim().Length > 100)
            throw new ValidationException("Username cannot exceed 100 characters.");

        var experienceLevels = new[]
        {
            "Beginner",
            "Intermediate",
            "Experienced"
        };

        if (!experienceLevels.Contains(
                request.ExperienceLevel?.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ValidationException(
                "Experience level must be Beginner, Intermediate, or Experienced.");
        }

        if (request.Bio?.Trim().Length > 1000)
            throw new ValidationException("Bio cannot exceed 1000 characters.");

        if (request.PreferredFormat?.Trim().Length > 50)
            throw new ValidationException("Preferred format cannot exceed 50 characters.");

        ValidateList(request.Niches, "Niche");
        ValidateList(request.ContentStyles, "Content style");
    }

    private static void ValidateList(List<string>? values, string fieldName)
    {
        if (values is null)
            return;

        if (values.Any(value => string.IsNullOrWhiteSpace(value)))
            throw new ValidationException($"{fieldName} cannot contain empty values.");

        if (values.Any(value => value.Trim().Length > 100))
            throw new ValidationException(
                $"{fieldName} cannot exceed 100 characters.");
    }

    private static List<string> NormalizeList(List<string>? values)
    {
        return (values ?? new List<string>())
            .Select(value => value.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}