using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LawPavillion.Api.Controllers;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class ErrorController : ControllerBase
{
    [HttpGet("/error")]
    public IActionResult HandleError()
    {
        var exceptionHandler = HttpContext.Features.Get<IExceptionHandlerFeature>();
        var error = exceptionHandler?.Error;

        return Problem(
            title: "An unexpected error occurred.",
            detail: error?.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
}

