using MediatR;
using ProductManagement.Application.DTOs.Product;

namespace ProductManagement.Application.Features.Products.Commands
{
    public record UpdateProductCommand(string Id, UpdateProductDto Product) : IRequest<Unit>;
}
