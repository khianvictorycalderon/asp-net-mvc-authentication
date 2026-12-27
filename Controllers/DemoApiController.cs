using asp_net_mvc_authentication.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_net_mvc_authentication.Controllers;

[ApiController]
[Authorize]
[Route("api/demo")]
public sealed class DemoApiController : ControllerBase
{
    private readonly DemoState _demoState;

    public DemoApiController(DemoState demoState)
    {
        _demoState = demoState;
    }

    [HttpPost("profile")]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateProfile(UpdateProfileRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            return BadRequest(new { message = "First and last name are required." });
        }

        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        _demoState.UpdateProfile(firstName, lastName);

        return Ok(new { firstName, lastName });
    }

    [HttpPost("counter/increment")]
    [ValidateAntiForgeryToken]
    public IActionResult IncrementCounter()
    {
        return Ok(new { counter = _demoState.IncrementCounter() });
    }

    [HttpPost("counter/decrement")]
    [ValidateAntiForgeryToken]
    public IActionResult DecrementCounter()
    {
        return Ok(new { counter = _demoState.DecrementCounter() });
    }

    public sealed class UpdateProfileRequest
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
    }
}
