using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.User.DTOs;

namespace TaskMind.Application.Features.User.Queries.GetProfile;

public record GetProfileQuery : IRequest<Result<ProfileResponse>>;