using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace backend.Middleware;

public class TokenExpirationMiddleware : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (string.IsNullOrEmpty(token))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        try
        {
            // Ici, vous pouvez ajouter la logique de validation du token
            // Par exemple, vérifier sa date d'expiration

            await next();
        }
        catch (Exception)
        {
            context.Result = new ObjectResult(new
            {
                Message = "Session expirée. Veuillez vous reconnecter."
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            };
        }
    }
}
