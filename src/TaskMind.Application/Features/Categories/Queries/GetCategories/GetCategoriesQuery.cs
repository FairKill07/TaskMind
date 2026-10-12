using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Categories.DTOs;

namespace TaskMind.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<Result<List<CategoryResponse>>>;