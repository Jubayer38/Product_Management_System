using MediatR;
using ProductManagement.Application.Features.Products.Commands;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Products.Handlers
{
    public class CreateProductHandler
        : IRequestHandler<CreateProductCommand, string>
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public CreateProductHandler(
            IProductRepository repository,
            ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<string> Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Product.Name,
                Description = request.Product.Description,
                Price = request.Product.Price,
                CategoryId = request.Product.CategoryId
            };

            await _repository.CreateAsync(product);

            // Invalidate cache
            await _cache.RemoveAsync("products:all");

            return product.Id;
        }
    }
}
