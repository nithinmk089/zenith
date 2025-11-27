namespace Zenith.Models.DTOs
{
    public record WorkItemDetailsDto(
        Guid PublicId,
        string Title,
        string? Description,
        DateTime CreatedOn,
        string StateName,
        Guid? AssigneeUserPublicId,
        string? AssigneeName,
        Guid CreatorUserPublicId,
        string CreatorName
    );
}