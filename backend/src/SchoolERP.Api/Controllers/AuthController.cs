using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolERP.Application.Features.Auth.Commands.ForgotPassword;
using SchoolERP.Application.Features.Auth.Commands.Login;
using SchoolERP.Application.Features.Auth.Commands.Logout;
using SchoolERP.Application.Features.Auth.Commands.LogoutAll;
using SchoolERP.Application.Features.Auth.Commands.RefreshToken;
using SchoolERP.Application.Features.Auth.Commands.Register;
using SchoolERP.Application.Features.Auth.Commands.ResendVerificationOtp;
using SchoolERP.Application.Features.Auth.Commands.ResetPassword;
using SchoolERP.Application.Features.Auth.Commands.VerifyEmailOtp;
using SchoolERP.Contracts.Features.Auth.Requests;
using SchoolERP.Contracts.Features.Auth.Responses;

namespace SchoolERP.Api.Controllers;

[Route("[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ISender _sender;

    public AuthController(ISender sender, IConfiguration configuration)
    {
        _sender = sender;
        _configuration = configuration;
    }

    private const string RefreshTokenCookieName = "refreshToken";

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RegisterCommand(request.Email, request.Password), cancellationToken);
        return result.Match(
            response => StatusCode(StatusCodes.Status201Created, response),
            Problem);
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new VerifyEmailOtpCommand(request.Email, request.Code), cancellationToken);
        return result.Match(
            _ => Ok(new MessageResponse("Email verified. You can now log in.")),
            Problem);
    }

    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendVerification(ResendVerificationOtpRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ResendVerificationOtpCommand(request.Email), cancellationToken);
        return result.Match(
            _ => Ok(new MessageResponse("A new verification code has been sent.")),
            Problem);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        return result.Match(
            tokens =>
            {
                SetRefreshTokenCookie(tokens.RefreshToken, tokens.RefreshTokenExpiresAtUtc);
                return Ok(new LoginResponse(tokens.AccessToken, tokens.UserId, tokens.Email, tokens.Roles));
            },
            Problem);
    }

    // No request body -- the refresh token comes only from the HttpOnly
    // cookie, never from JSON 
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var rawRefreshToken) || string.IsNullOrEmpty(rawRefreshToken))
        {
            return Unauthorized();
        }

        var result = await _sender.Send(new RefreshTokenCommand(rawRefreshToken), cancellationToken);
        return result.Match(
            tokens =>
            {
                SetRefreshTokenCookie(tokens.RefreshToken, tokens.RefreshTokenExpiresAtUtc);
                return Ok(new LoginResponse(tokens.AccessToken, tokens.UserId, tokens.Email, tokens.Roles));
            },
            errors =>
            {
                // Invalid/reused/expired -- clear the cookie so the client
                // doesn't keep retrying with a token that's now dead.
                ClearRefreshTokenCookie();
                return Problem(errors);
            });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if (Request.Cookies.TryGetValue(RefreshTokenCookieName, out var rawRefreshToken) && !string.IsNullOrEmpty(rawRefreshToken))
        {
            await _sender.Send(new LogoutCommand(rawRefreshToken), cancellationToken);
        }

        ClearRefreshTokenCookie();
        return Ok(new MessageResponse("Logged out."));
    }

    // Needs to know WHO is calling -- requires a valid access token.
    [Authorize]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await _sender.Send(new LogoutAllCommand(userId.Value), cancellationToken);
        ClearRefreshTokenCookie();
        return result.Match(
            _ => Ok(new MessageResponse("Logged out of all devices.")),
            Problem);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ForgotPasswordCommand(request.Email), cancellationToken);
        return result.Match(
            _ => Ok(new MessageResponse("If that email is registered, a reset code has been sent.")),
            Problem);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ResetPasswordCommand(request.Email, request.Code, request.NewPassword), cancellationToken);
        return result.Match(
            _ => Ok(new MessageResponse("Password has been reset. Please log in again.")),
            Problem);
    }

    private Guid? GetCurrentUserId()
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var userId) ? userId : null;
    }

    private void SetRefreshTokenCookie(string rawToken, DateTimeOffset expiresAtUtc)
    {
        Response.Cookies.Append(RefreshTokenCookieName, rawToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = _configuration.GetValue<bool>("Cookies:Secure"),
            SameSite = SameSiteMode.Lax,
            Path = "/auth",
            Expires = expiresAtUtc,
        });
    }

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions { Path = "/auth" });
    }
}
