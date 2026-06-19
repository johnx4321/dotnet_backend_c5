using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public DebugController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>
    /// GET: api/debug/exception
    /// Triggers an unhandled exception for middleware testing (Development only)
    /// </summary>
    [HttpGet("exception")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ThrowException()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        throw new InvalidOperationException("Test exception for middleware validation");
    }
}
