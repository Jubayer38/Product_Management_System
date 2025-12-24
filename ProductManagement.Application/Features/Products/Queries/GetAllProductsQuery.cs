using MediatR;
using ProductManagement.Application.DTOs.Product;
using System.Collections.Generic;

namespace ProductManagement.Application.Features.Products.Queries
{
    public record GetAllProductsQuery() : IRequest<List<ProductDto>>;
}
