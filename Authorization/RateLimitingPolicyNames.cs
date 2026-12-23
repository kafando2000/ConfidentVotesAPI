// RateLimiting/RateLimitPolicies.cs
namespace  ConfidentVotesAPI.RateLimiting;

public static class RateLimitPolicyNames
{
    public const string AuthRequestPerIpLimiter = "auth-request-limiter";
    public const string RquestPerIpLimiter = "single-ip-limiter";

}
