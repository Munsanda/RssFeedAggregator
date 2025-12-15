
using System.Security.Claims;
using FastEndpoints;
using FastEndpoints.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using RssAggregator.Database;

namespace RssAggregator.Features.UserManagement;

public class LoginEndpoint (Context context):Endpoint<LoginRequest, LoginResponse>
{
    public override void Configure()
    {
        Post("/auth/login");
        AllowAnonymous();
    }

    public override async Task<LoginResponse> ExecuteAsync(LoginRequest req, CancellationToken ct)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Email.ToUpper() == req.Email.ToUpper() && x.Password == req.Password, cancellationToken: ct);
        if (user == null)
        {
            ThrowError("Email or password is incorrect", StatusCodes.Status404NotFound);
        }

        var jwt = JwtBearer.CreateToken(options =>
            {
                options.SigningKey = Config["JwtSecret"];
                options.User.Claims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()));
                options.User.Claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
                options.User.Roles.Add(user.Role);
                options.ExpireAt = DateTime.UtcNow.AddDays(7);
            }
        );
        
        return new LoginResponse(jwt, user.Email);
    }
}

public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Email);
