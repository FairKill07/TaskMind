using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Features.User.Commands.ChangePassword;
using TaskMind.Application.Features.User.Commands.DeleteAccount;
using TaskMind.Application.Features.User.Commands.UpdateAppearance;
using TaskMind.Application.Features.User.Commands.UpdateProfile;
using TaskMind.Application.Features.User.DTOs;
using TaskMind.Application.Features.User.Queries.GetAppearance;
using TaskMind.Application.Features.User.Queries.GetProfile;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/user")]
[Authorize]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get user profile
    /// </summary>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(ProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _mediator.Send(new GetProfileQuery());

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Update user profile
    /// </summary>
    [HttpPatch("profile")]
    [ProducesResponseType(typeof(ProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var command = new UpdateProfileCommand(
            request.FullName,
            request.WorkingHoursStart,
            request.WorkingHoursEnd
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Change user password
    /// </summary>
    [HttpPost("change-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand(
            request.OldPassword,
            request.NewPassword,
            request.NewPasswordConfirmation
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Password changed successfully" });
    }

    /// <summary>
    /// Delete user account (physical deletion)
    /// </summary>
    [HttpDelete("account")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountRequest request)
    {
        var command = new DeleteAccountCommand(request.Password);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Account deleted successfully" });
    }

    /// <summary>
    /// Get appearance settings
    /// </summary>
    [HttpGet("appearance")]
    [ProducesResponseType(typeof(AppearanceSettingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAppearance()
    {
        var result = await _mediator.Send(new GetAppearanceQuery());

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Update appearance settings
    /// </summary>
    [HttpPatch("appearance")]
    [ProducesResponseType(typeof(AppearanceSettingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateAppearance([FromBody] UpdateAppearanceRequest request)
    {
        var command = new UpdateAppearanceCommand(
            request.Theme,
            request.AccentColor
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(result.Value);
    }
}