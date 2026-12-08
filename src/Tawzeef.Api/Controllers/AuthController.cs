using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Tawzeef.Api.Common;
using Tawzeef.Application.Features.Auth;
using Tawzeef.Application.Features.EmployerStaff;

namespace Tawzeef.Api.Controllers;

[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IAuthService service, IEmployerStaffService employerStaffService) : ApiControllerBase
{
    [HttpPost("otp/request")]
    [EnableRateLimiting(RateLimitPolicies.OtpSend)]
    public async Task<IActionResult> RequestOtp([FromBody] RequestOtpDto dto, CancellationToken ct)
        => Respond(await service.RequestOtpAsync(dto, ct));

    [HttpPost("otp/verify")]
    [EnableRateLimiting(RateLimitPolicies.AuthAttempts)]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto, CancellationToken ct)
        => Respond(await service.VerifyOtpAsync(dto, ct));

    [HttpPost("otp/email/request")]
    [EnableRateLimiting(RateLimitPolicies.OtpSend)]
    public async Task<IActionResult> RequestEmailOtp([FromBody] RequestEmailOtpDto dto, CancellationToken ct)
        => Respond(await service.RequestEmailOtpAsync(dto, ct));

    [HttpPost("otp/email/verify")]
    [EnableRateLimiting(RateLimitPolicies.AuthAttempts)]
    public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyEmailOtpDto dto, CancellationToken ct)
        => Respond(await service.VerifyEmailOtpAsync(dto, ct));

    [HttpPost("check-availability")]
    [EnableRateLimiting(RateLimitPolicies.RegistrationAvailability)]
    public async Task<IActionResult> CheckRegistrationAvailability([FromBody] CheckRegistrationAvailabilityDto dto, CancellationToken ct)
        => Respond(await service.CheckRegistrationAvailabilityAsync(dto, ct));

    /// <summary>Forgot-password: the frontend calls otp/email/request and otp/email/verify above
    /// (with Purpose: "PasswordReset") to get a VerifiedToken, then this to actually change the
    /// password — any account with an email on file, any role (ResetPasswordDto's doc comment).</summary>
    [HttpPost("password/reset")]
    [EnableRateLimiting(RateLimitPolicies.AuthAttempts)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto, CancellationToken ct)
        => Respond(await service.ResetPasswordAsync(dto, ct));

    [HttpPost("register/job-seeker")]
    public async Task<IActionResult> RegisterJobSeeker([FromBody] RegisterJobSeekerDto dto, CancellationToken ct)
        => Respond(await service.RegisterJobSeekerAsync(dto, ct));

    [HttpPost("register/employer")]
    public async Task<IActionResult> RegisterEmployer([FromBody] RegisterEmployerDto dto, CancellationToken ct)
        => Respond(await service.RegisterEmployerAsync(dto, ct));

    [HttpPost("register/advertiser")]
    public async Task<IActionResult> RegisterAdvertiser([FromBody] RegisterAdvertiserDto dto, CancellationToken ct)
        => Respond(await service.RegisterAdvertiserAsync(dto, ct));

    /// <summary>Only reachable after an OfficeAdmin/SuperAdmin invite — see
    /// OfficeUsersController.Invite. The invitee lands here from the one-time link their invite
    /// email carried and sets their own password — email + password only, no phone number
    /// (AcceptOfficeInviteDto's doc comment).</summary>
    [HttpPost("accept-staff-invite")]
    public async Task<IActionResult> AcceptStaffInvite([FromBody] AcceptOfficeInviteDto dto, CancellationToken ct)
        => Respond(await service.AcceptStaffInviteAsync(dto, ct));

    /// <summary>A company staff member sets their password from the employer's invite link (2026-12-08).</summary>
    [HttpPost("accept-employer-invite")]
    public async Task<IActionResult> AcceptEmployerInvite([FromBody] AcceptEmployerInviteDto dto, CancellationToken ct)
        => Respond(await employerStaffService.AcceptInviteAsync(dto, ct));

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitPolicies.AuthAttempts)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
        => Respond(await service.LoginAsync(dto, ct));
}
