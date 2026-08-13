using TaskManagerApi.Common;
using TaskManagerApi.Dtos;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories.Interfaces;
using TaskManagerApi.Services.Interfaces;

namespace TaskManagerApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var result = new List<CategoryResponseDto>();

            foreach (var category in categories)
            {
                var withTasks = await _unitOfWork.Categories.GetByIdWithTasksAsync(category.Id);
                result.Add(MapToDto(withTasks!));
            }

            return result;
        }

        public async Task<CategoryResponseDto> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdWithTasksAsync(id)
                ?? throw new NotFoundException(nameof(Category), id);

            return MapToDto(category);
        }

        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
        {
            if (await _unitOfWork.Categories.NameExistsAsync(dto.Name))
                throw new ConflictException($"A category named '{dto.Name}' already exists.");

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(category);
        }

        public async Task<CategoryResponseDto> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Category), id);

            if (await _unitOfWork.Categories.NameExistsAsync(dto.Name, excludeId: id))
                throw new ConflictException($"A category named '{dto.Name}' already exists.");

            category.Name = dto.Name.Trim();
            category.Description = dto.Description?.Trim();

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(category);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdWithTasksAsync(id)
                ?? throw new NotFoundException(nameof(Category), id);

            if (category.Tasks.Any())
                throw new ConflictException(
                    $"Category '{category.Name}' has {category.Tasks.Count} task(s) attached and cannot be deleted. Reassign or delete those tasks first.");

            _unitOfWork.Categories.Remove(category);
            await _unitOfWork.SaveChangesAsync();
        }

        private static CategoryResponseDto MapToDto(Category category) => new()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            TaskCount = category.Tasks?.Count ?? 0,
            CreatedAt = category.CreatedAt
        };
    }
}
