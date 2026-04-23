using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Contracts.Constants;
using Contracts;


namespace UsersService.Infrastructure.Filters;

public class ValidationFilter : IActionFilter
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