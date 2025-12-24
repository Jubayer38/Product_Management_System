using MediatR;
using ProductManagement.Application.DTOs.Category;
using ProductManagement.Application.Features.Categories.Queries;
using ProductManagement.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Categories.Handlers
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
    {
        private const string CacheKey = "categories:all";
        private readonly ICategoryRepository _repository;
        private readonly ICacheService _cache;

        public GetAllCategoriesHandler(ICategoryRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var cached = await _cache.GetAsync<List<CategoryDto>>(CacheKey);
            if (cached != null)
                return cached;

            var categories = await _repository.GetAllAsync();
            var result = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();

            await _cache.SetAsync(CacheKey, result, System.TimeSpan.FromMinutes(5));
            return result;
        }
    }
}
