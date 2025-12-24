using MediatR;
using ProductManagement.Application.DTOs.Category;
using System.Collections.Generic;

namespace ProductManagement.Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery() : IRequest<List<CategoryDto>>;
}
