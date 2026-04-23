using Contracts;
using Contracts.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CommunicationService.Infrastructure.Filters;

public class Validate : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = new BadRequestObjectResult(
                new OutputDTO(false, ErrorCodes.VALIDATION_ERROR)
            );
        }
    }
    public void OnActionExecuted(ActionExecutedContext context) { }
}