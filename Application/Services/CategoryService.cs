using WebApplicationLab.Domain.Entities;
using WebApplicationLab.Domain.Exceptions;
using WebApplicationLab.Domain.Interfaces;

namespace WebApplicationLab.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<Category> GetCategoryByIdAsync(int categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId);
        if (category == null)
        {
            throw new CategoryNotFoundException(categoryId);
        }
        return category;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task AddCategoryAsync(Category category)
    {
        var existingCategory = (await _categoryRepository.GetAllAsync())
            .FirstOrDefault(c => c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase));
        if (existingCategory != null)
        {
            throw new CategoryAlreadyExistsException(category.Name);
        }
        await _categoryRepository.AddAsync(category);
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        await _categoryRepository.UpdateAsync(category);
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        await _categoryRepository.DeleteAsync(categoryId);
    }
}
