using MediatR;
using ProductManagement.Application.Features.Categories.Commands;
using ProductManagement.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Categories.Handlers
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _repository;
        private readonly ICacheService _cache;

        public UpdateCategoryHandler(ICategoryRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.Id);
            if (existing == null)
                throw new Exception($"Category with Id {request.Id} not found.");

            existing.Name = request.Category.Name;
            existing.Description = request.Category.Description;

            await _repository.UpdateAsync(existing);

            await _cache.RemoveAsync("categories:all");
            await _cache.RemoveAsync($"categories:{request.Id}");

            return Unit.Value;
        }
    }
}
