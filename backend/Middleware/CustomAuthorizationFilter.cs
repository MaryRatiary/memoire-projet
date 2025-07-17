using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace backend.Middleware;

public class CustomAuthorizationFilter : IAuthorizationFilter
{
    private readonly ILogger<CustomAuthorizationFilter> _logger;

    public CustomAuthorizationFilter(ILogger<CustomAuthorizationFilter> logger)
    {
        _logger = logger;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        try
        {
            // Vérifier si l'action nécessite une autorisation
            var allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

            if (allowAnonymous)
                return;

            // Vérifier le token d'authentification
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // Vérifier les rôles si nécessaire
            var requiredRoles = context.ActionDescriptor.EndpointMetadata
                .OfType<AuthorizeAttribute>()
                .SelectMany(attr => attr.Roles?.Split(',') ?? Array.Empty<string>())
                .ToArray();

            if (requiredRoles.Length > 0)
            {
                var userRole = context.HttpContext.User.Claims
                    .FirstOrDefault(c => c.Type == "role")?.Value;

                if (string.IsNullOrEmpty(userRole) || !requiredRoles.Contains(userRole))
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'autorisation");
            context.Result = new UnauthorizedResult();
        }
    }
}
