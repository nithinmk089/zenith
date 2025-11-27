using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.DTOs
{
    public record LoginDto(
        [Required][EmailAddress] string Email,
        [Required] string Password);
}