namespace AdminApi;

/// <summary>Names of the rate-limit policies registered in Program.cs, for [EnableRateLimiting(...)].</summary>
public static class RateLimitPolicies
{
    public const string Login = "login";
    public const string ErrorLog = "error-log";
}
