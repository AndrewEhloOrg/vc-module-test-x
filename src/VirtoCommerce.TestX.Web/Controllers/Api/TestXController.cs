using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = VirtoCommerce.TestX.Core.ModuleConstants.Security.Permissions;

namespace VirtoCommerce.TestX.Web.Controllers.Api;

[Authorize]
[Route("api/test-x")]
public class TestXController : Controller
{
    // GET: api/test-x
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
