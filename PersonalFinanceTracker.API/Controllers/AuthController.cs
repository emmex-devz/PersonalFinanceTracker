
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequestDto request)
        {
            var user = await _authService.RegisterAsync(
                request.FullName,
                request.Email,
                request.Password);

            if (user == null)
            {
                return Conflict(new
                {
                    message = "An account with this email already exists."
                });
            }

            var response = new
            {
                message = "Account created successfully.",
                user = new
                {
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.CreatedAt
                }
            };

            return CreatedAtAction(
                nameof(ProfileController.GetProfile),
                "Profile",
                null,
                response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(
                request.Email,
                request.Password);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            User user = result.User;

            return Ok(new
            {
                message = "Login successful.",
                accessToken = result.AccessToken,
                expiresAt = result.ExpiresAt,
                user = new
                {
                    user.Id,
                    user.FullName,
                    user.Email
                }
            });
        }
    }
}
