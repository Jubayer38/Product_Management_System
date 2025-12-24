using MediatR;
using ProductManagement.Application.DTOs.Product;

namespace ProductManagement.Application.Features.Products.Commands
{
    public record CreateProductCommand(CreateProductDto Product) : IRequest<string>;
}
