using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Tawzeef.Api.Common;
using Tawzeef.Api.Middleware;
using Tawzeef.Domain.Enums;

namespace Tawzeef.Tests.Api;

/// <summary>Confirmed 2026-12-03 (the audit's "yellow" section): strict enum binding and the
/// narrowed DbUpdateException → 409 mapping with the frontend-readable error envelope.</summary>
public class ApiHardeningTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new StrictStringEnumConverterFactory() },
    };

    private sealed record Body(Gender? Gender);

    [Theory]
    [InlineData("""{"gender":7}""")]
    [InlineData("""{"gender":1}""")]
    [InlineData("""{"gender":"Male, Female"}""")]
    [InlineData("""{"gender":"Robot"}""")]
    public void Enum_RejectsNumbersCombinationsAndUnknownNames(string json)
    {
        Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize<Body>(json, Options));
    }

    [Fact]
    public void Enum_AcceptsDefinedNameAndNull_AndWritesNames()
    {
        Assert.Equal(Gender.Female, JsonSerializer.Deserialize<Body>("""{"gender":"Female"}""", Options)!.Gender);
        Assert.Null(JsonSerializer.Deserialize<Body>("""{"gender":null}""", Options)!.Gender);
        Assert.Contains("\"Male\"", JsonSerializer.Serialize(new Body(Gender.Male), Options));
    }

    private static async Task<(int Status, JsonElement Body)> RunMiddlewareAsync(Exception toThrow)
    {
        var middleware = new GlobalErrorHandlingMiddleware(_ => throw toThrow, NullLogger<GlobalErrorHandlingMiddleware>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        await middleware.InvokeAsync(context);
        context.Response.Body.Position = 0;
        var body = await JsonDocument.ParseAsync(context.Response.Body);
        return (context.Response.StatusCode, body.RootElement);
    }

    [Fact]
    public async Task ConcurrencyConflict_Is409_WithFrontendEnvelope()
    {
        var (status, body) = await RunMiddlewareAsync(new DbUpdateConcurrencyException("race"));

        Assert.Equal(StatusCodes.Status409Conflict, status);
        Assert.False(body.GetProperty("isSuccess").GetBoolean());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("errorMessages")[0].GetString()));
    }

    [Fact]
    public async Task OtherDbFailure_IsNotDisguisedAsConflict()
    {
        var (status, body) = await RunMiddlewareAsync(new DbUpdateException("FK violation", new InvalidOperationException()));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.False(body.GetProperty("isSuccess").GetBoolean());
    }
}
