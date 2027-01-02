using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class ServiceController : ControllerBase
  {
    // This only shows that the service responds, it is not a health check.
    // For health checks see https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks
    [HttpGet("ping", Name = "Ping")]
    public ActionResult Ping()
    {
      return Ok("Service is up");
    }
  }
}
