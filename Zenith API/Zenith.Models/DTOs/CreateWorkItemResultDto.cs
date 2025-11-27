namespace Zenith.Models.DTOs
{
    public record CreateWorkItemResultDto(Guid PublicId, string Title, Guid StatePublicId);
}