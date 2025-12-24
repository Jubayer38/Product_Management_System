using MediatR;
using ProductManagement.Application.DTOs.Category;

namespace ProductManagement.Application.Features.Categories.Commands
{
    public record UpdateCategoryCommand(string Id, UpdateCategoryDto Category) : IRequest<Unit>;
}
