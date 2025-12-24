using MediatR;
using ProductManagement.Application.DTOs.Category;

namespace ProductManagement.Application.Features.Categories.Commands
{
    public record CreateCategoryCommand(CreateCategoryDto Category) : IRequest<string>;
}
