using System.Net;
using Microsoft.EntityFrameworkCore;
using Tawzeef.Domain.Exceptions;

namespace Tawzeef.Api.Middleware;

/// <summary>BACKEND_GUIDELINES.md §13. Registered before auth, so auth failures are shaped too.</summary>
public class GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException ex)
        {
            await WriteProblem(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (BadRequestException ex)
        {
            await WriteProblem(context, HttpStatusCode.BadRequest, ex.Message, ex.Errors);
        }
        catch (ConflictException ex)
        {
            await WriteProblem(context, HttpStatusCode.Conflict, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteProblem(context, HttpStatusCode.Unauthorized, ex.Message);
        }
        // Confirmed 2026-12-02: the DB-level backstop for a few SELECT-then-INSERT races under
        // concurrent requests (e.g. AdvertisementPaymentConfiguration/CommercialAdPaymentConfiguration's
        // unique indexes) — a request that loses the race hits a unique-constraint violation
        // instead of recording a duplicate, so it must land as a clean Conflict, not a raw 500.
        catch (DbUpdateException ex)
        {
            logger.LogWarning(ex, "DbUpdateException on {Path}", context.Request.Path);
            await WriteProblem(context, HttpStatusCode.Conflict, "حصلت عملية متعارضة في نفس الوقت — جرّب تاني.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);
            await WriteProblem(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblem(HttpContext context, HttpStatusCode status, string title, List<string>? errors = null)
    {
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/problem+json";

        var problem = new { title, status = (int)status, errors };
        await context.Response.WriteAsJsonAsync(problem);
    }
}

public static class GlobalErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalErrorHandlingMiddleware>();
}
