using GameStore.Application.Interfaces;
using GameStore.Application.ViewModels;
using GameStore.Domain.Entities;
using GameStore.Infrastructure.Interfaces;

namespace GameStore.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryViewModel>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(MapToViewModel);
        }

        public async Task<CategoryViewModel?> GetByIdAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return category != null ? MapToViewModel(category) : null;
        }

        public async Task<CategoryViewModel> CreateAsync(CategoryViewModel viewModel)
        {
            var category = new Category(viewModel.Name, viewModel.Description);
            
            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToViewModel(category);
        }

        public async Task<CategoryViewModel> UpdateAsync(CategoryViewModel viewModel)
        {
            var category = await _categoryRepository.GetByIdAsync(viewModel.Id);
            
            if (category == null)
                throw new KeyNotFoundException($"Categoria com ID {viewModel.Id} não encontrada");

            category.Update(viewModel.Name, viewModel.Description);
            
            if (viewModel.IsActive)
                category.Activate();
            else
                category.Deactivate();

            _categoryRepository.Update(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToViewModel(category);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            
            if (category == null)
                return false;

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _categoryRepository.ExistsAsync(id);
        }

        private static CategoryViewModel MapToViewModel(Category category)
        {
            return new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }
    }
}
