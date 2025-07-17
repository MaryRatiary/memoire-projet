using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace backend.Middleware;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Une erreur s'est produite");

        var result = new ObjectResult(new
        {
            Message = "Une erreur s'est produite",
            ExceptionMessage = context.Exception.Message
        })
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };

        context.Result = result;
    }
}
