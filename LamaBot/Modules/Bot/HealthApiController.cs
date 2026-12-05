using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection;

namespace LamaBot.Modules.Bot
{
    [ApiController]
    [Route("api/v1/version")]
    public partial class HealthApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetVersion()
        {
            return new JsonResult(GetVersionFromAssembly());
        }

        private static string GetVersionFromAssembly()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
            return fileVersionInfo.ProductVersion ?? "Unknown";
        }
    }
}
