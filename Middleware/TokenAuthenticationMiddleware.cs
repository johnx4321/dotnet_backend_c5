namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly string _validToken;

    public TokenAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _validToken = configuration["Authentication:ApiToken"]
            ?? throw new InvalidOperationException("Authentication:ApiToken is not configured.");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!TryGetBearerToken(context, out var token) || token != _validToken)
        {
            _logger.LogWarning(
                "Unauthorized access attempt: {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized. Valid token required."
            });
            return;
        }

        await _next(context);
    }

    private static bool IsPublicPath(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/health");
    }

    private static bool TryGetBearerToken(HttpContext context, out string token)
    {
        token = string.Empty;

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            return false;

        var headerValue = authHeader.ToString();
        if (!headerValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return false;

        token = headerValue["Bearer ".Length..].Trim();
        return !string.IsNullOrEmpty(token);
    }
}
