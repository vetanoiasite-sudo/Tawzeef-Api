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
        // Confirmed 2026-12-03: controllers throw this from RequireOfficeId()/RequireUserId() when an
        // AUTHENTICATED caller lacks the needed context (e.g. SuperAdmin, who has no office, opening
        // an office-scoped page). Real "not logged in" 401s come from the auth middleware, never from
        // here — answering 401 made the frontend clear the session and log the SuperAdmin out.
        catch (UnauthorizedAccessException)
        {
            await WriteProblem(context, HttpStatusCode.Forbidden, "الصفحة دي خاصة بموظفي مكتب توظيف.");
        }
        // Confirmed 2026-12-02: the DB-level backstop for a few SELECT-then-INSERT races under
        // concurrent requests (e.g. AdvertisementPaymentConfiguration/CommercialAdPaymentConfiguration's
        // unique indexes) — a request that loses the race hits a unique-constraint violation
        // instead of recording a duplicate, so it must land as a clean Conflict, not a raw 500.
        // Narrowed 2026-12-03: only a real race (unique-index violation 2601/2627, or an optimistic
        // concurrency conflict) is a 409. Any other DB failure (FK violation, truncation, a broken
        // query…) is a genuine server bug — answering it with "try again" hid it from both the user
        // and the logs, so it now falls through to the 500 handler below and is logged as an error.
        catch (DbUpdateException ex) when (IsConcurrencyConflict(ex))
        {
            logger.LogWarning(ex, "Concurrent-write conflict on {Path}", context.Request.Path);
            await WriteProblem(context, HttpStatusCode.Conflict, "حصلت عملية متعارضة في نفس الوقت — جرّب تاني.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);
            await WriteProblem(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    private static bool IsConcurrencyConflict(DbUpdateException ex) =>
        ex is DbUpdateConcurrencyException
        || ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 };

    private static async Task WriteProblem(HttpContext context, HttpStatusCode status, string title, List<string>? errors = null)
    {
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/problem+json";

        // Same envelope as ServiceResult (isSuccess/errorMessages), which is what the frontend's
        // httpClient reads — the old { title, errors } shape made every middleware-level error
        // (e.g. the 409 race message) surface as the generic "حدث خطأ غير متوقع" (fixed 2026-12-03).
        // title/status/errors are kept for any existing consumer of the problem shape.
        var errorMessages = new List<string> { title };
        if (errors is not null) errorMessages.AddRange(errors);
        var problem = new { isSuccess = false, errorMessages, title, status = (int)status, errors };
        await context.Response.WriteAsJsonAsync(problem);
    }
}

public static class GlobalErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalErrorHandlingMiddleware>();
}
