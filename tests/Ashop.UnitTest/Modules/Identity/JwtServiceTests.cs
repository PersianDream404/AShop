using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Identity.Application.Contract.DTOs.Authentications;
using Identity.Application.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedKernel.Constants;
using System.Text;

namespace Ashop.UnitTest.Modules.Identity;

public sealed class JwtServiceTests
{
    [Fact]
    public void CreateToken_IncludesActualRoleClaims()
    {
        const string secretKey = "unit-test-secret-key-that-is-at-least-32-chars";
        var service = new JwtService(Options.Create(new JwtSetting
        {
            SecretKey = secretKey
        }));

        var token = service.CreateToken(10, [AppRoles.Admin]);
        var principal = new JwtSecurityTokenHandler().ValidateToken(
            token.Token,
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = false,
                ValidateAudience = false
            },
            out _);

        principal.IsInRole(AppRoles.Admin).Should().BeTrue();
    }
}
