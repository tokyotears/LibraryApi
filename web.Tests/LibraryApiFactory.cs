using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace web.Tests;

public class LibraryApiFactory : WebApplicationFactory<Program>
{
    private const string TestJwtKey = "test-only-key-with-at-least-32-characters";

    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"library-api-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    $"Data Source={_databasePath};Foreign Keys=True",
                ["Jwt:Key"] = TestJwtKey,
                ["Jwt:Issuer"] = "library-api-tests",
                ["Jwt:Audience"] = "library-api-tests",
                ["Jwt:ExpiresMinutes"] = "15"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtKey));

                options.TokenValidationParameters.IssuerSigningKey = signingKey;
            });
        });
    }
}