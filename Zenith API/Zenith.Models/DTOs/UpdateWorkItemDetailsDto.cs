using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.DTOs
{
    public record UpdateWorkItemDetailsDto(
    [Required] string Title,
    string? Description,
    Guid? AssigneeUserPublicId);
}