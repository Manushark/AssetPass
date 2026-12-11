using System.Net;
using System.Text.Json;
using AssetPass.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AssetPass.Api.Tests.Security;

public class ApiSecurityAuditTests
{
    [Fact]
    public async Task GlobalExceptionHandler_UnhandledException_NeverExposesStackTrace()
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var handled = await handler.TryHandleAsync(context, new Exception("Sensitive internal DB connection string error"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.DoesNotContain("Sensitive internal DB", body);
        Assert.Contains("An unexpected error occurred", body);
    }

    [Fact]
    public async Task GlobalExceptionHandler_UnauthorizedAccess_Returns401()
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await handler.TryHandleAsync(context, new UnauthorizedAccessException("denied"), CancellationToken.None);

        Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
    }
}
