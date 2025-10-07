using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

public class IpRestrictionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<IpRestrictionMiddleware> _logger;

    public IpRestrictionMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<IpRestrictionMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower(); // Normalize path
        _logger.LogInformation($"Incoming request: {path}");

        //Check if the user is logged in
        var userId = context.Session.GetInt32("userid");
        _logger.LogInformation($"Logged User: {userId}");
        if (userId == null)
        {
            _logger.LogInformation("User not logged in, skipping IP validation.");
            await _next(context);
            return;
        }

        //Fetch AllowedPaths dynamically from appsettings.json
        var allowedPaths = _configuration.GetSection("AllowedPaths").Get<string[]>() ?? new string[0];

        //Allow static resources and predefined paths
        if (allowedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogInformation($"Allowed path accessed: {path}");
            await _next(context);
            return;
        }

        //Check if IP validation is required
        var requireIPValidation = context.Session.GetInt32("RequireIPValidation") ?? 0;
        _logger.LogInformation($"RequireIPValidation : {requireIPValidation}");
        if (requireIPValidation == 0)
        {
            await _next(context);
            return;
        }

        //Validate user's IP
        var userIp = context.Connection.RemoteIpAddress?.ToString();
        var allowedIps = _configuration.GetSection("AllowedIPs").Get<string[]>() ?? new string[0];

        if (!allowedIps.Contains(userIp))
        {
            _logger.LogWarning($"Unauthorized access attempt from {userIp}");
            context.Session.Clear();
            context.Response.Cookies.Append("ErrorMessage", "Access Denied: Your IP is not authorized.");

            // Redirect to login page
            //context.Response.Redirect("/Login");
            //context.Response.Redirect("/skydecor/Login");
            context.Response.Redirect($"{context.Request.PathBase}/Login/Login");
            return;
        }

        await _next(context);
    }
}
