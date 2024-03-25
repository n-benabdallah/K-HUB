using Elsa.Workflows.Activities;
using Elsa.Workflows.Contracts;
using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Drawing;

namespace Hkn.Infrastructure.Elsa.Services;
public class ElsaService : IElsaService
{
    private readonly ILogger<ElsaService> _logger;
    private readonly IWorkflowRunner _runner;

    public ElsaService(
        ILogger<ElsaService> logger, IWorkflowRunner runner)
    {
        _logger = logger;
        _runner = runner;
    }

    public async Task CreateWorkflow()
    {
        //WriteLine workflow = new WriteLine("Hello world!");
        Sequence workflow = new Sequence
        {
            Activities =
            {
                new WriteLine("Hello World!"),
                new WriteLine("Goodbye cruel world...")
            }
        };

        // Resolve a workflow runner to execute the workflow.

        // Execute the workflow.
        _ = await _runner.RunAsync(workflow);
    }
}
