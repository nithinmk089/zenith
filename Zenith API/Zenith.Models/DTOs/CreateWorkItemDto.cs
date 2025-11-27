using System.ComponentModel.DataAnnotations;
namespace Zenith.Models.DTOs
{
    public record CreateWorkItemDto([Required] string Title);
}