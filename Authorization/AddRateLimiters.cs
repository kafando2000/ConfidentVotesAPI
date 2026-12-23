// RateLimiting/RateLimitingExtensions.cs
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace ConfidentVotesAPI.RateLimiting;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddConfidentVotesAPIRateLimiters(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(RateLimitPolicyNames.AuthRequestPerIpLimiter, httpContext =>
                CreateIpFixedWindowPartition(httpContext, permitLimit: 5, windowMinutes: 5));

            options.AddPolicy(RateLimitPolicyNames.RquestPerIpLimiter, httpContext =>
                CreateIpFixedWindowPartition(httpContext, permitLimit: 60, windowMinutes: 1));
        });

        return services;
    }

    // Helper method to avoid repeating the IP extraction logic
    private static RateLimitPartition<string> CreateIpFixedWindowPartition(
        HttpContext httpContext, int permitLimit, int windowMinutes)
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(windowMinutes),
                QueueLimit = 0
            });
    }
}
