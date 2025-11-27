using System.ComponentModel.DataAnnotations;

namespace Zenith.Models.DTOs
{
    public record RegisterDto(
        [Required] string FirstName,
        [Required] string LastName,
        [Required][EmailAddress] string Email,
        [Required] string Password);
}