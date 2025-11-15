namespace BlobStorage.Api.Middleware;

public class BearerTokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BearerTokenAuthenticationMiddleware> _logger;

    public BearerTokenAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<BearerTokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            _logger.LogWarning("Request missing Authorization header from {RemoteIp}", context.Connection.RemoteIpAddress);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing Authorization header" });
            return;
        }

        var authHeaderValue = authHeader.ToString();

        if (!authHeaderValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid Authorization header format from {RemoteIp}", context.Connection.RemoteIpAddress);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid Authorization header format. Expected: Bearer <token>" });
            return;
        }

        var token = authHeaderValue.Substring("Bearer ".Length).Trim();

        var validTokens = _configuration.GetSection("Authentication:BearerTokens").Get<string[]>() ?? Array.Empty<string>();

        if (validTokens.Length == 0)
        {
            _logger.LogError("No bearer tokens configured in appsettings.json");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "Server configuration error" });
            return;
        }

        if (!validTokens.Contains(token))
        {
            _logger.LogWarning("Invalid token provided from {RemoteIp}", context.Connection.RemoteIpAddress);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid token" });
            return;
        }

        await _next(context);
    }
}

public static class BearerTokenAuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseBearerTokenAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<BearerTokenAuthenticationMiddleware>();
    }
}
