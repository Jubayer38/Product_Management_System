using MediatR;

namespace ProductManagement.Application.Features.Products.Commands
{
    public record DeleteProductCommand(string Id) : IRequest<Unit>;
}
