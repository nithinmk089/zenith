namespace Zenith.Models.DTOs
{
    public record ProjectDto(
        Guid PublicId,
        string Name,
        string? Description,
        DateTime CreatedOn);
}