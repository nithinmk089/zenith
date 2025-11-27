namespace Zenith.Models.DTOs
{
    public record WorkItemDto(
        Guid PublicId,
        string Title,
        Guid StatePublicId,
        string? AssigneeName
    );
}