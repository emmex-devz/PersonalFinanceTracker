using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Application.Interfaces;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CreateCategoryRequestDto request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var category = await _categoryService.CreateCategoryAsync(
                userId,
                request.Name,
                request.Type);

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

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var categories = await _categoryService.GetCategoriesAsync(userId);

            var result = categories.Select(c => new
            {
                c.Id,
                c.Name,
                c.Type,
                c.CreatedAt
            });

            return Ok(result);
        }
    }
}