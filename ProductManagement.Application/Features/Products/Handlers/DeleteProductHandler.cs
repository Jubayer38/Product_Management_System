using MediatR;
using ProductManagement.Application.Features.Products.Commands;
using ProductManagement.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Products.Handlers
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public DeleteProductHandler(
            IProductRepository repository,
            ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            // Check if product exists
            var existingProduct = await _repository.GetByIdAsync(request.Id);
            if (existingProduct == null)
                throw new Exception($"Product with Id {request.Id} not found.");

            // Delete from MongoDB
            await _repository.DeleteAsync(request.Id);

            // Invalidate caches
            await _cache.RemoveAsync("products:all");
            await _cache.RemoveAsync($"products:{request.Id}");

            return Unit.Value;
        }
    }
}
