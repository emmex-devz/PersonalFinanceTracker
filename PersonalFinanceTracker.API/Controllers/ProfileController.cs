
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var fullName = User.FindFirst(
                ClaimTypes.Name)?.Value;

            var email = User.FindFirst(
                ClaimTypes.Email)?.Value;

            return Ok(new
            {
                message = "You have successfully accessed your protected profile.",
                user = new
                {
                    Id = userId,
                    FullName = fullName,
                    Email = email
                }
            });
        }
    }
}
