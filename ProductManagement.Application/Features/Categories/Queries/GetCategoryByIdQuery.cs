using MediatR;
using ProductManagement.Application.DTOs.Category;

namespace ProductManagement.Application.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(string Id) : IRequest<CategoryDto>;
}
