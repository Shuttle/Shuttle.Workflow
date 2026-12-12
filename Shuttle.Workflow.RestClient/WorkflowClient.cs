using Refit;
using Shuttle.Workflow.RestClient.v1;

namespace Shuttle.Workflow.RestClient;

public class WorkflowClient : IWorkflowClient
{
    public WorkflowClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        Processes = RestService.ForGenerated<IProcessApi>(httpClient);
        States = RestService.ForGenerated<IStateApi>(httpClient);
        Semaphores = RestService.ForGenerated<ISemaphoreApi>(httpClient);
    }

    public IProcessApi Processes { get; }
    public IStateApi States { get; }
    public ISemaphoreApi Semaphores { get; }
}