using Microsoft.AspNetCore.Http;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Infrastructure.Services;

/// <summary>
/// Correlation context extracted from HTTP headers.
/// </summary>
public sealed class RequestContext : IRequestContext
{
    public string RequestId { get; }

    public RequestContext(IHttpContextAccessor httpContextAccessor)
    {
        var context = httpContextAccessor.HttpContext;
        RequestId = context?.TraceIdentifier ?? Guid.NewGuid().ToString();
    }
}
