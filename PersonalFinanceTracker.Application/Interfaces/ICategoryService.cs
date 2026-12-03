using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<Category> CreateCategoryAsync(int userId, string name, string type);
        Task<List<Category>> GetCategoriesAsync(int userId);
    }
}