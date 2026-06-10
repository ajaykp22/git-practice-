using Microsoft.AspNetCore.Mvc;
using Timesheet.Application.DTOs.Auth;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;
using Timesheet.Domain.Enums;

namespace Timesheet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUserRepository _userRepository;

        public AuthController(
            IAuthService authService,
            IJwtTokenService jwtTokenService,
            IUserRepository userRepository)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);

            if (existingUser != null)
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = _authService.HashPassword(request.Password),
                Role = UserRole.Employee
            };

            await _userRepository.AddAsync(user);

            var token = _jwtTokenService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.ToString()
            };

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var isValid = _authService.VerifyPassword(
                user.PasswordHash,
                request.Password);

            if (!isValid)
                return Unauthorized("Invalid credentials");

            var token = _jwtTokenService.GenerateToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.ToString()
            };

            return Ok(response);
        }
    }
}