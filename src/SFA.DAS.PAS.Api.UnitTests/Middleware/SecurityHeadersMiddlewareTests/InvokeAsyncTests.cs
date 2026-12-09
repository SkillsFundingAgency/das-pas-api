using System.Net;
using AutoFixture.NUnit4;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SFA.DAS.PAS.Api.Middleware;
using SFA.DAS.Testing.AutoFixture;

namespace SFA.DAS.PAS.Api.UnitTests.Middleware.SecurityHeadersMiddlewareTests;

public class InvokeAsyncTests
{
    [Test]
    [InlineAutoData(HttpStatusCode.OK, false)]
    [InlineAutoData(HttpStatusCode.OK, true)]
    [InlineAutoData(HttpStatusCode.NoContent, true)]
    [InlineAutoData(HttpStatusCode.TemporaryRedirect, true)]
    [InlineAutoData(HttpStatusCode.BadRequest, true)]
    [InlineAutoData(HttpStatusCode.Unauthorized, true)]
    [InlineAutoData(HttpStatusCode.Forbidden, true)]
    [InlineAutoData(HttpStatusCode.NotFound, true)]
    [InlineAutoData(HttpStatusCode.InternalServerError, true)]
    public async Task WhenResponseStarts_AndDownstreamCompletes_ThenAppliesSecurityHeadersAndPreservesResponse(
        HttpStatusCode statusCode,
        bool setExistingHeaders,
        string body,
        string version)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
        await using var app = builder.Build();
        app.Urls.Add("http://127.0.0.1:0");
        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.Run(async context =>
        {
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "text/plain";
            context.Response.Headers["X-Version"] = version;
            context.Response.Headers.Location = "/redirect";
            if (setExistingHeaders)
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["Server"] = "Kestrel";
                    context.Response.Headers["X-Powered-By"] = "ASP.NET";
                    context.Response.Headers["X-AspNet-Version"] = "10.0";
                    context.Response.Headers["X-AspNetMvc-Version"] = "10.0";
                    context.Response.Headers["X-Content-Type-Options"] = "unsafe";
                    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
                    context.Response.Headers["Referrer-Policy"] = "unsafe-url";
                    context.Response.Headers["Content-Security-Policy"] = "frame-ancestors *";
                    return Task.CompletedTask;
                });
            }

            if (statusCode != HttpStatusCode.NoContent)
            {
                await context.Response.WriteAsync(body);
            }
        });
        await app.StartAsync();

        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var client = new HttpClient(handler) { BaseAddress = new Uri(app.Urls.Single()) };
        using var response = await client.GetAsync("/");
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(statusCode));
            Assert.That(responseBody, Is.EqualTo(statusCode == HttpStatusCode.NoContent ? string.Empty : body));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/plain"));
            Assert.That(response.Headers.GetValues("X-Version"), Is.EqualTo(new[] { version }));
            Assert.That(response.Headers.Location?.OriginalString, Is.EqualTo("/redirect"));
            Assert.That(response.Headers.Contains("Server"), Is.False);
            Assert.That(response.Headers.Contains("X-Powered-By"), Is.False);
            Assert.That(response.Headers.Contains("X-AspNet-Version"), Is.False);
            Assert.That(response.Headers.Contains("X-AspNetMvc-Version"), Is.False);
            Assert.That(response.Headers.GetValues("X-Content-Type-Options"), Is.EqualTo(new[] { "nosniff" }));
            Assert.That(response.Headers.GetValues("X-Frame-Options"), Is.EqualTo(new[] { "DENY" }));
            Assert.That(response.Headers.GetValues("Referrer-Policy"), Is.EqualTo(new[] { "no-referrer" }));
            Assert.That(response.Headers.GetValues("Content-Security-Policy"),
                Is.EqualTo(new[] { "base-uri 'self'; object-src 'none'; frame-ancestors 'none'" }));
        });
    }
}
