using MediatR;
using ProductManagement.Application.Features.Products.Commands;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Products.Handlers
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Unit>
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public UpdateProductHandler(
            IProductRepository repository,
            ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            // Fetch the existing product
            var existingProduct = await _repository.GetByIdAsync(request.Id);
            if (existingProduct == null)
                throw new Exception($"Product with Id {request.Id} not found.");

            // Update fields
            existingProduct.Name = request.Product.Name;
            existingProduct.Description = request.Product.Description;
            existingProduct.Price = request.Product.Price;
            existingProduct.CategoryId = request.Product.CategoryId;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(existingProduct);

            // Invalidate caches
            await _cache.RemoveAsync("products:all");
            await _cache.RemoveAsync($"products:{request.Id}");

            return Unit.Value;
        }
    }
}
