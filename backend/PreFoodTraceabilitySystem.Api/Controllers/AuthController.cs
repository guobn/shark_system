using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Auth;
using PreFoodTraceabilitySystem.Api.Enums;
using PreFoodTraceabilitySystem.Api.Interfaces;
using PreFoodTraceabilitySystem.Api.Models;
using PreFoodTraceabilitySystem.Api.Options;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    TraceabilityDbContext dbContext,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.Role == UserRole.Administrator)
        {
            return BadRequest("管理员账号不能通过公开注册创建。");
        }

        var accountExists = await dbContext.UserAccounts
            .AnyAsync(x => x.Account == request.Account, cancellationToken);

        if (accountExists)
        {
            return Conflict("账号已存在。");
        }

        var user = new UserAccount
        {
            Account = request.Account.Trim(),
            PasswordHash = passwordHasher.HashPassword(request.Password),
            Role = request.Role,
            Profile = new UserProfile
            {
                Role = request.Role,
                Name = request.Name.Trim(),
                Gender = request.Gender?.Trim(),
                Email = request.Email?.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                Address = request.Address?.Trim(),
                CompanyName = request.CompanyName?.Trim(),
                SocialCreditCode = request.SocialCreditCode?.Trim(),
                ContactPerson = request.ContactPerson?.Trim()
            }
        };

        dbContext.UserAccounts.Add(user);

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "UserAccount",
            BusinessId = user.Id.ToString(),
            EventType = "Register",
            EventName = "用户注册",
            OperatorAccount = user.Account,
            EventDataJson = $$"""
            {
              "account": "{{user.Account}}",
              "role": "{{user.Role}}",
              "name": "{{user.Profile.Name}}"
            }
            """
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(BuildAuthResponse(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.UserAccounts
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Account == request.Account && x.Role == request.Role, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized("账号、密码或角色不正确。");
        }

        user.UpdatedAt = DateTime.UtcNow;

        dbContext.TraceEvents.Add(new TraceEvent
        {
            BusinessType = "UserAccount",
            BusinessId = user.Id.ToString(),
            EventType = "Login",
            EventName = "用户登录",
            OperatorAccount = user.Account,
            EventDataJson = $$"""
            {
              "account": "{{user.Account}}",
              "role": "{{user.Role}}"
            }
            """
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(BuildAuthResponse(user));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserResponse>> Me(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await dbContext.UserAccounts
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null || user.Profile is null)
        {
            return NotFound();
        }

        return Ok(new CurrentUserResponse
        {
            UserId = user.Id,
            Account = user.Account,
            DisplayName = user.Profile.Name,
            Role = user.Role,
            Email = user.Profile.Email,
            PhoneNumber = user.Profile.PhoneNumber,
            CompanyName = user.Profile.CompanyName,
            ContactPerson = user.Profile.ContactPerson,
            AvatarUrl = user.Profile.AvatarUrl
        });
    }

    private AuthResponse BuildAuthResponse(UserAccount user)
    {
        if (user.Profile is null)
        {
            throw new InvalidOperationException("用户资料不存在。");
        }

        return new AuthResponse
        {
            UserId = user.Id,
            Account = user.Account,
            DisplayName = user.Profile.Name,
            Role = user.Role,
            Token = tokenService.CreateToken(user),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpireMinutes)
        };
    }
}
