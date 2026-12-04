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

    public readonly string ConnectionString;
    private readonly string _dbFilePath;

    public LibraryApiFactory()
    {
        var dbFileName = $"library-api-tests-{Guid.NewGuid():N}.db";
        ConnectionString = $"Data Source={dbFileName};Foreign Keys=True";
        _dbFilePath = Path.GetFullPath(dbFileName);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = ConnectionString,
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

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing || !File.Exists(_dbFilePath))
        {
            return;
        }

        File.Delete(_dbFilePath);
    }
}