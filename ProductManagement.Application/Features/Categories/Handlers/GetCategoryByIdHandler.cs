using MediatR;
using ProductManagement.Application.DTOs.Category;
using ProductManagement.Application.Features.Categories.Queries;
using ProductManagement.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Categories.Handlers
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
    {
        private readonly ICategoryRepository _repository;
        private readonly ICacheService _cache;

        public GetCategoryByIdHandler(ICategoryRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var cached = await _cache.GetAsync<CategoryDto>($"categories:{request.Id}");
            if (cached != null)
                return cached;

            var category = await _repository.GetByIdAsync(request.Id);
            if (category == null)
                return null;

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            await _cache.SetAsync($"categories:{request.Id}", result, System.TimeSpan.FromMinutes(5));
            return result;
        }
    }
}
