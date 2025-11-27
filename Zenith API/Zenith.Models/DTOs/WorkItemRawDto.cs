namespace Zenith.Models.DTOs
{
    public record WorkItemRawDto(
        Guid PublicId,
        string Title,
        string? Description,
        Guid StatePublicId,
        string? AssigneeName
    );
}