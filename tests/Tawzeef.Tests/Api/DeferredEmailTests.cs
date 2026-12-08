using Microsoft.AspNetCore.Http;
using Tawzeef.Api.Email;
using Tawzeef.Tests.TestHelpers;

namespace Tawzeef.Tests.Api;

/// <summary>2026-12-08: emails leave after a successful response, not while the user waits (real
/// SMTP made "إرسال للمراجعة" take ~20 s); a failed request sends nothing; background jobs (no
/// request) still send directly.</summary>
public class DeferredEmailTests
{
    private static async Task<(BackgroundEmailQueue Queue, RecordingEmailSender Real)> RunRequestAsync(int status, bool throws = false)
    {
        var real = new RecordingEmailSender();
        var outbox = new EmailOutbox();
        var sender = new DeferredEmailSender(real, outbox);
        var queue = new BackgroundEmailQueue();
        var middleware = new EmailOutboxMiddleware(async ctx =>
        {
            await sender.SendAsync("a@example.com", "s", "b");
            await sender.SendAsync("b@example.com", "s", "b");
            if (throws) throw new InvalidOperationException("boom");
            ctx.Response.StatusCode = status;
        });
        try { await middleware.InvokeAsync(new DefaultHttpContext(), outbox, queue); }
        catch (InvalidOperationException) { }
        return (queue, real);
    }

    private static List<string> Drain(BackgroundEmailQueue queue)
    {
        var to = new List<string>();
        while (queue.Reader.TryRead(out var email)) to.Add(email.To);
        return to;
    }

    [Fact]
    public async Task SuccessfulRequest_QueuesItsEmails_WithoutSendingDuringTheRequest()
    {
        var (queue, real) = await RunRequestAsync(200);
        Assert.Empty(real.Sent);
        Assert.Equal(["a@example.com", "b@example.com"], Drain(queue));
    }

    [Theory]
    [InlineData(400, false)]
    [InlineData(409, false)]
    [InlineData(200, true)]
    public async Task FailedRequest_SendsNothing(int status, bool throws)
    {
        var (queue, real) = await RunRequestAsync(status, throws);
        Assert.Empty(real.Sent);
        Assert.Empty(Drain(queue));
    }

    [Fact]
    public async Task OutsideARequest_SendsDirectly()
    {
        var real = new RecordingEmailSender();
        await new DeferredEmailSender(real, new EmailOutbox()).SendAsync("job@example.com", "s", "b");
        Assert.Equal("job@example.com", Assert.Single(real.Sent).To);
    }
}
