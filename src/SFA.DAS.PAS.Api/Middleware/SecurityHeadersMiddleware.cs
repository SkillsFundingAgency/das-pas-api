namespace SFA.DAS.PAS.Api.Middleware;

public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.Remove("Server");
            headers.Remove("X-Powered-By");
            headers.Remove("X-AspNet-Version");
            headers.Remove("X-AspNetMvc-Version");

            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers.ContentSecurityPolicy = "base-uri 'self'; object-src 'none'; frame-ancestors 'none'";
            headers["Referrer-Policy"] = "no-referrer";

            return Task.CompletedTask;
        });

        return next(context);
    }
}
