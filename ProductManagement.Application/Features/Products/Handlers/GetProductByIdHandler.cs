using MediatR;
using ProductManagement.Application.DTOs.Product;
using ProductManagement.Application.Features.Products.Queries;
using ProductManagement.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace ProductManagement.Application.Features.Products.Handlers
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public GetProductByIdHandler(IProductRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var key = $"products:{request.Id}";
            var cached = await _cache.GetAsync<ProductDto>(key);
            if (cached != null)
                return cached;

            var product = await _repository.GetByIdAsync(request.Id);
            if (product == null) return null;

            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId
            };

            await _cache.SetAsync(key, dto, System.TimeSpan.FromMinutes(5));
            return dto;
        }
    }
}

