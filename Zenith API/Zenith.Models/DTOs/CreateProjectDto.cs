using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.DTOs
{
    public record CreateProjectDto(
        [Required]
        [StringLength(100, MinimumLength = 3)]
        string Name,

        [StringLength(500)]
        string? Description,

        [Required]
        int TemplateId);
}