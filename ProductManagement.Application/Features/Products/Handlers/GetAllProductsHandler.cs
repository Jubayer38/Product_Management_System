using MediatR;
using ProductManagement.Application.DTOs.Product;
using ProductManagement.Application.Features.Products.Queries;
using ProductManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Products.Handlers
{
    public class GetAllProductsHandler
        : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
    {
        private const string CacheKey = "products:all";

        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public GetAllProductsHandler(
            IProductRepository repository,
            ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<ProductDto>> Handle(
            GetAllProductsQuery request,
            CancellationToken cancellationToken)
        {
            var cached = await _cache.GetAsync<List<ProductDto>>(CacheKey);
            if (cached != null)
                return cached;

            var products = await _repository.GetAllAsync();

            var result = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryId = p.CategoryId
            }).ToList();

            await _cache.SetAsync(CacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
    }
}
