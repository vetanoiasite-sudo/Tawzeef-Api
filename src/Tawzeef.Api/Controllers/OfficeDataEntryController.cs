using Microsoft.AspNetCore.Mvc;
using Tawzeef.Api.Authorization;
using Tawzeef.Api.Common;
using Tawzeef.Application.Common;
using Tawzeef.Application.Features.DataEntry;
using Tawzeef.Application.Features.JobSeekers;
using Tawzeef.Domain.Contracts;

namespace Tawzeef.Api.Controllers;

/// <summary>Office data entry (confirmed 2026-12-08) — staff register and manage job seekers who
/// can't do it themselves. The worker-scoped endpoints mirror JobSeekersController's "me" ones and
/// call the very same services with the worker's own account id, so validation, saving and the
/// approved-profile-goes-back-to-review rule are identical; each change is logged
/// (DataEntryActivity) with the staff member who made it.</summary>
[Route("api/office/data-entry")]
public class OfficeDataEntryController(
    IDataEntryService dataEntryService,
    IJobSeekerProfileService profileService,
    IJobSeekerCourseService courseService,
    IJobSeekerLanguageService languageService,
    IJobSeekerExperienceService experienceService,
    ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet("workers")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> ListWorkers([FromQuery] DataEntryWorkerQueryDto query, CancellationToken ct)
        => RespondPaged(await dataEntryService.ListWorkersAsync(RequireOfficeId(), query, ct));

    [HttpPost("workers")]
    [RequiresPermission("dataentry.create")]
    public async Task<IActionResult> CreateWorker([FromBody] CreateDataEntryWorkerDto dto, CancellationToken ct)
        => Respond(await dataEntryService.CreateWorkerAsync(RequireOfficeId(), RequireUserId(), dto, ct));

    [HttpGet("workers/{id:guid}")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> GetWorker(Guid id, CancellationToken ct)
        => Respond(await dataEntryService.GetWorkerAsync(RequireOfficeId(), id, ct));

    [HttpGet("workers/{id:guid}/recommended-jobs")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> RecommendedJobs(Guid id, [FromQuery] int pageIndex, [FromQuery] int pageSize, CancellationToken ct)
        => RespondPaged(await dataEntryService.RecommendedJobsAsync(RequireOfficeId(), id, pageIndex, pageSize, ct));

    [HttpPost("applications")]
    [RequiresPermission("dataentry.apply")]
    public async Task<IActionResult> Apply([FromBody] ApplyForWorkersDto dto, CancellationToken ct)
        => Respond(await dataEntryService.ApplyAsync(RequireOfficeId(), RequireUserId(), dto, ct));

    // ---- The worker's profile, exactly like JobSeekersController's "me" endpoints ----

    [HttpGet("workers/{id:guid}/profile")]
    [RequiresPermission("dataentry.view")]
    public Task<IActionResult> GetProfile(Guid id, CancellationToken ct)
        => ForWorker(id, null, userId => profileService.GetMyProfileAsync(userId, ct), ct);

    [HttpPut("workers/{id:guid}/profile")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateJobSeekerProfileDto dto, CancellationToken ct)
        => ForWorker(id, "عدّل البيانات الشخصية والوظيفية", userId => profileService.UpdateMyProfileAsync(userId, dto, ct), ct);

    [HttpPut("workers/{id:guid}/desired-category")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> UpdateDesiredCategory(Guid id, [FromBody] UpdateDesiredCategoryDto dto, CancellationToken ct)
        => ForWorker(id, "عدّل القطاع المرغوب", userId => profileService.UpdateDesiredCategoryAsync(userId, dto, ct), ct);

    [HttpPost("workers/{id:guid}/documents")]
    [RequiresPermission("dataentry.edit")]
    public async Task<IActionResult> UploadDocument(Guid id, [FromForm] UploadJobSeekerDocumentRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0) return Respond(ServiceResult.Invalid("الملف مطلوب."));
        await using var stream = request.File.OpenReadStream();
        return await ForWorker(id, "رفع مستند", userId => profileService.UploadDocumentAsync(
            userId, request.DocumentType, stream, request.File.FileName, request.File.ContentType, request.File.Length, ct), ct);
    }

    [HttpGet("workers/{id:guid}/documents/{documentId:guid}")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> GetDocument(Guid id, Guid documentId, CancellationToken ct)
    {
        var worker = await dataEntryService.ResolveWorkerUserIdAsync(RequireOfficeId(), id, ct);
        if (!worker.IsSuccess) return Respond(worker);
        var result = await profileService.GetDocumentFileAsync(worker.Data, documentId, ct);
        if (!result.IsSuccess) return Respond(result);
        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    /// <summary>The worker's review status at the office (the job seeker's own "me/offices").</summary>
    [HttpGet("workers/{id:guid}/offices")]
    [RequiresPermission("dataentry.view")]
    public Task<IActionResult> GetOffices(Guid id, CancellationToken ct)
        => ForWorker(id, null, userId => profileService.GetMyOfficeApplicationsAsync(userId, ct), ct);

    [HttpPost("workers/{id:guid}/submit")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> Submit(Guid id, CancellationToken ct)
        => ForWorker(id, "أرسل الملف للمراجعة", userId => profileService.SubmitForReviewAsync(userId, ct), ct);

    [HttpPost("workers/{id:guid}/photo")]
    [RequiresPermission("dataentry.edit")]
    public async Task<IActionResult> UploadPhoto(Guid id, [FromForm] UploadJobSeekerPhotoRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0) return Respond(ServiceResult.Invalid("الملف مطلوب."));
        await using var stream = request.File.OpenReadStream();
        return await ForWorker(id, "رفع الصورة الشخصية", userId => profileService.UploadPhotoAsync(
            userId, stream, request.File.FileName, request.File.ContentType, request.File.Length, ct), ct);
    }

    [HttpGet("workers/{id:guid}/photo")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> GetPhoto(Guid id, CancellationToken ct)
    {
        var worker = await dataEntryService.ResolveWorkerUserIdAsync(RequireOfficeId(), id, ct);
        if (!worker.IsSuccess) return Respond(worker);
        var result = await profileService.GetPhotoAsync(worker.Data, ct);
        if (!result.IsSuccess) return Respond(result);
        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    [HttpGet("workers/{id:guid}/courses")]
    [RequiresPermission("dataentry.view")]
    public Task<IActionResult> GetCourses(Guid id, CancellationToken ct)
        => ForWorker(id, null, userId => courseService.GetMyCoursesAsync(userId, ct), ct);

    [HttpPost("workers/{id:guid}/courses")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> CreateCourse(Guid id, [FromBody] CreateJobSeekerCourseDto dto, CancellationToken ct)
        => ForWorker(id, "أضاف كورس", userId => courseService.CreateAsync(userId, dto, ct), ct);

    [HttpPut("workers/{id:guid}/courses/{courseId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> UpdateCourse(Guid id, Guid courseId, [FromBody] UpdateJobSeekerCourseDto dto, CancellationToken ct)
        => ForWorker(id, "عدّل كورس", userId => courseService.UpdateAsync(userId, courseId, dto, ct), ct);

    [HttpDelete("workers/{id:guid}/courses/{courseId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> DeleteCourse(Guid id, Guid courseId, CancellationToken ct)
        => ForWorker(id, "حذف كورس", userId => courseService.DeleteAsync(userId, courseId, ct), ct);

    [HttpPost("workers/{id:guid}/courses/{courseId:guid}/certificate")]
    [RequiresPermission("dataentry.edit")]
    public async Task<IActionResult> UploadCourseCertificate(Guid id, Guid courseId, [FromForm] UploadJobSeekerCourseCertificateRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0) return Respond(ServiceResult.Invalid("الملف مطلوب."));
        await using var stream = request.File.OpenReadStream();
        return await ForWorker(id, "رفع شهادة كورس", userId => courseService.UploadCertificateAsync(
            userId, courseId, stream, request.File.FileName, request.File.ContentType, request.File.Length, ct), ct);
    }

    [HttpGet("workers/{id:guid}/courses/{courseId:guid}/certificate")]
    [RequiresPermission("dataentry.view")]
    public async Task<IActionResult> GetCourseCertificate(Guid id, Guid courseId, CancellationToken ct)
    {
        var worker = await dataEntryService.ResolveWorkerUserIdAsync(RequireOfficeId(), id, ct);
        if (!worker.IsSuccess) return Respond(worker);
        var result = await courseService.GetCertificateAsync(worker.Data, courseId, ct);
        if (!result.IsSuccess) return Respond(result);
        var file = result.Data!;
        return File(file.Content, string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType, file.FileName);
    }

    [HttpGet("workers/{id:guid}/languages")]
    [RequiresPermission("dataentry.view")]
    public Task<IActionResult> GetLanguages(Guid id, CancellationToken ct)
        => ForWorker(id, null, userId => languageService.GetMyLanguagesAsync(userId, ct), ct);

    [HttpPost("workers/{id:guid}/languages")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> CreateLanguage(Guid id, [FromBody] CreateJobSeekerLanguageDto dto, CancellationToken ct)
        => ForWorker(id, "أضاف لغة", userId => languageService.CreateAsync(userId, dto, ct), ct);

    [HttpPut("workers/{id:guid}/languages/{languageId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> UpdateLanguage(Guid id, Guid languageId, [FromBody] UpdateJobSeekerLanguageDto dto, CancellationToken ct)
        => ForWorker(id, "عدّل لغة", userId => languageService.UpdateAsync(userId, languageId, dto, ct), ct);

    [HttpDelete("workers/{id:guid}/languages/{languageId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> DeleteLanguage(Guid id, Guid languageId, CancellationToken ct)
        => ForWorker(id, "حذف لغة", userId => languageService.DeleteAsync(userId, languageId, ct), ct);

    [HttpGet("workers/{id:guid}/experiences")]
    [RequiresPermission("dataentry.view")]
    public Task<IActionResult> GetExperiences(Guid id, CancellationToken ct)
        => ForWorker(id, null, userId => experienceService.GetMyExperiencesAsync(userId, ct), ct);

    [HttpPost("workers/{id:guid}/experiences")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> CreateExperience(Guid id, [FromBody] CreateJobSeekerExperienceDto dto, CancellationToken ct)
        => ForWorker(id, "أضاف خبرة", userId => experienceService.CreateAsync(userId, dto, ct), ct);

    [HttpPut("workers/{id:guid}/experiences/{experienceId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> UpdateExperience(Guid id, Guid experienceId, [FromBody] UpdateJobSeekerExperienceDto dto, CancellationToken ct)
        => ForWorker(id, "عدّل خبرة", userId => experienceService.UpdateAsync(userId, experienceId, dto, ct), ct);

    [HttpDelete("workers/{id:guid}/experiences/{experienceId:guid}")]
    [RequiresPermission("dataentry.edit")]
    public Task<IActionResult> DeleteExperience(Guid id, Guid experienceId, CancellationToken ct)
        => ForWorker(id, "حذف خبرة", userId => experienceService.DeleteAsync(userId, experienceId, ct), ct);

    /// <summary>Resolves the worker (must be registered by the caller's office), runs the job
    /// seeker's own service call with the worker's account id, and logs a successful change.</summary>
    private async Task<IActionResult> ForWorker<T>(Guid profileId, string? activity, Func<Guid, Task<T>> call, CancellationToken ct)
        where T : ServiceResult
    {
        var officeId = RequireOfficeId();
        var worker = await dataEntryService.ResolveWorkerUserIdAsync(officeId, profileId, ct);
        if (!worker.IsSuccess) return Respond(worker);

        var result = await call(worker.Data);
        if (result.IsSuccess && activity is not null)
            await dataEntryService.LogActivityAsync(officeId, profileId, RequireUserId(), activity, ct);
        return Respond(result);
    }

    private Guid RequireUserId() => currentUser.Id ?? throw new UnauthorizedAccessException();
    private Guid RequireOfficeId() => currentUser.OfficeId ?? throw new UnauthorizedAccessException();
}
