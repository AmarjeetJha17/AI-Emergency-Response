extern alias showcaseweb;

using EmergencyResponse.Infrastructure.Persistence;
using EmergencyResponse.Web.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using WebProgram = showcaseweb::Program;

namespace EmergencyResponse.UnitTests.Web;

public sealed class PortfolioShowcaseHostTests
{
    [Fact]
    public async Task StartsWithoutExternalServicesServesShowcaseAndBlocksApplicationRoutes()
    {
        await using var factory = new WebApplicationFactory<WebProgram>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("PortfolioShowcase"));
        using var client = factory.CreateClient();

        Assert.Null(factory.Services.GetService<ApplicationDbContext>());
        Assert.Null(factory.Services.GetService<IDataProtectionProvider>());
        Assert.Null(factory.Services.GetService<IAuthApiClient>());
        Assert.DoesNotContain(
            factory.Services.GetServices<IHostedService>(),
            service => service.GetType().Namespace?.StartsWith(
                "EmergencyResponse.", StringComparison.Ordinal) == true);

        var home = await client.GetAsync("/");
        var html = await home.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, home.StatusCode);
        Assert.Contains("AI Emergency Response", html);
        Assert.Contains("Hosted portfolio showcase", html);
        Assert.Contains("https://github.com/AmarjeetJha17/AI-Emergency-Response", html);
        Assert.Contains("https://www.youtube.com/results?search_query=AI+Emergency+Response+Amarjeet+Jha", html);

        var screenshot = await client.GetAsync("/portfolio/dashboard.png");
        Assert.Equal(HttpStatusCode.OK, screenshot.StatusCode);
        Assert.Equal("image/png", screenshot.Content.Headers.ContentType?.MediaType);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);

        foreach (var path in new[]
        {
            "/Account/Login", "/Account/Register", "/Dashboard", "/Incidents",
            "/Resources", "/Admin", "/Account/Admin", "/api/incidents",
            "/swagger", "/PortfolioShowcase", "/Home/Index"
        })
        {
            var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
