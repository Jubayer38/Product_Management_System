using MediatR;
using ProductManagement.Application.DTOs.Product;

namespace ProductManagement.Application.Features.Products.Queries
{
    public record GetProductByIdQuery(string Id) : IRequest<ProductDto>;
}
