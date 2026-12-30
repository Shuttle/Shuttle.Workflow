using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shuttle.Workflow.RestClient;

namespace Shuttle.Workflow.Tests;

[TestFixture]
public class WorkflowClientFixture
{
    private class RecordingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent) { RequestMessage = request });
        }
    }

    [Test]
    public async Task Should_be_able_to_configure_the_request_async()
    {
        var handler = new RecordingHandler();
        var services = new ServiceCollection();

        services.AddWorkflowClient(options =>
        {
            options.BaseAddress = new("http://localhost");
            options.ConfigureHttpRequestAsync = (request, _) =>
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "token");

                return Task.CompletedTask;
            };
        });

        services.AddHttpClient("WorkflowClient").ConfigurePrimaryHttpMessageHandler(() => handler);

        await using var serviceProvider = services.BuildServiceProvider();

        var client = serviceProvider.GetRequiredService<IWorkflowClient>();

        await client.Processes.GetAsync(Guid.NewGuid());

        Assert.That(handler.Request!.Headers.Authorization!.ToString(), Is.EqualTo("Bearer token"));
        Assert.That(handler.Request.Headers.UserAgent.ToString(), Does.StartWith("Shuttle.Workflow"));
    }
}
