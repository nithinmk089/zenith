using System.ComponentModel.DataAnnotations;
namespace Zenith.Models.DTOs
{
    public record UpdateProjectDto(
        [Required][StringLength(100, MinimumLength = 3)] string Name,
        [StringLength(500)] string? Description);
}