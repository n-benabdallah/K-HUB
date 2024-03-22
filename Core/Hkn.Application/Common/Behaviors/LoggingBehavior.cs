using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Common.Behaviors;
public class LoggingBehavior<TRequest> : IRequestPreProcessor<TRequest>
    where TRequest : notnull
{
    private readonly ILogger _logger;

    public LoggingBehavior(ILogger<TRequest> logger)
    {
        _logger = logger;
    }

    public async Task Process(TRequest request,
        CancellationToken cancellationToken)
    {
        await Task.CompletedTask;

        string requestName = typeof(TRequest).Name;

        _logger.LogInformation("Hkn.Application Request: {Name} {@Request}",
            requestName, request);
    }
}
