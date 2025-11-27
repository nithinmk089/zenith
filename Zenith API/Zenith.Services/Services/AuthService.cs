using Zenith.Data.Interfaces;
using Zenith.Models;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetUserByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return new AuthResultDto(false, string.Empty, null, "Invalid email or password.");
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return new AuthResultDto(false, string.Empty, null, "Invalid email or password.");
            }

            var token = _tokenService.CreateToken(user);
            return new AuthResultDto(true, token, user.PublicId, "Login successful.");
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _userRepository.GetUserByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new AuthResultDto(false, string.Empty, null, "Email is already in use.");
            }

            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
            };

            var newUserPublicId = await _userRepository.CreateUserAsync(user);
            if (newUserPublicId == null)
            {
                return new AuthResultDto(false, string.Empty, null, "Failed to create user.");
            }

            var newUser = await _userRepository.GetUserByEmailAsync(user.Email);
            var token = _tokenService.CreateToken(newUser!);

            return new AuthResultDto(true, token, newUserPublicId, "Registration successful.");
        }
    }
}