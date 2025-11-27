using System;

namespace Zenith.Models.DTOs
{
    public record AuthResultDto(
        bool IsSuccess,
        string Token,
        Guid? UserPublicId,
        string Message);
}