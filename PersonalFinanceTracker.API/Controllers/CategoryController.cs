
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE CATEGORY
        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CreateCategoryRequestDto request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var category = new Category
            {
                UserId = userId,
                Name = request.Name.Trim(),
                Type = request.Type
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category created successfully.",
                category = new
                {
                    category.Id,
                    category.Name,
                    category.Type,
                    category.CreatedAt
                }
            });
        }

        // GET ALL USER CATEGORIES
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Type,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(categories);
        }
    }
}
