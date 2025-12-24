using MediatR;
using ProductManagement.Application.Features.Categories.Commands;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Categories.Handlers
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, string>
    {
        private readonly ICategoryRepository _repository;
        private readonly ICacheService _cache;

        public CreateCategoryHandler(ICategoryRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<string> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new Category
            {
                Name = request.Category.Name,
                Description = request.Category.Description
            };

            await _repository.CreateAsync(category);
            await _cache.RemoveAsync("categories:all");

            return category.Id;
        }
    }
}
