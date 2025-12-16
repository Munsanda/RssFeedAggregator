using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RssAggregator;

public static class Extentions
{
    public static User ToTokenUser(this ClaimsPrincipal user)
    {
        var userId = Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? string.Empty);
        var email = user.FindFirstValue(JwtRegisteredClaimNames.Email);

        return new User()
        {
            Id = userId,
            Email = email,
        };
    }
}

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; }
}