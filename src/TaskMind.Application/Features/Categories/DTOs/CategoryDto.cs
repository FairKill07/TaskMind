namespace TaskMind.Application.Features.Categories.DTOs;

public record CategoryResponse(
    Guid Id,
    string Name,
    string Color
);