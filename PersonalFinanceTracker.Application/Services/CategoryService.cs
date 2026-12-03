
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Category> CreateCategoryAsync(
            int userId, string name, string type)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name is required.");

            name = name.Trim();

            if (name.Length > 50)
                throw new ArgumentException("Category name cannot exceed 50 characters.");

            if (type != "Income" && type != "Expense")
                throw new ArgumentException("Category type must be Income or Expense.");

            var category = new Category
            {
                UserId = userId,
                Name = name,
                Type = type
            };

            return await _repository.AddAsync(category);
        }

        public async Task<List<Category>> GetCategoriesAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            return await _repository.GetByUserIdAsync(userId);
        }
    }
}
