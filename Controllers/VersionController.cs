using Microsoft.AspNetCore.Mvc;
using PasswordManager.Api.Common;
using PasswordManager.Api.Models;

namespace PasswordManager.Api.Controllers;

[ApiController]
[Route("api/version")]
public class VersionController(IConfiguration configuration) : BaseApiController
{
    [HttpGet("")]
    public ActionResult<ApiResponse<string>> CurrentVersion()
    {
        var appVersion = configuration["FRONTEND_APP_VERSION"];
        if (appVersion is not null)
            return Success(appVersion);
        return Failure<string>(500, "INTERNAL_SERVER_ERROR", "Could not get the app version.");
    }
}