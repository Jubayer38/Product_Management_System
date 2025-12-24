using MediatR;

namespace ProductManagement.Application.Features.Categories.Commands
{
    public record DeleteCategoryCommand(string Id) : IRequest<Unit>;
}
