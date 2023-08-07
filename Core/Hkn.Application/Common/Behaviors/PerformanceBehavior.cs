using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
        private readonly Stopwatch _stopwatch;

        public PerformanceBehavior(
            ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
            Stopwatch stopwatch
            )
        {
            _logger = logger;
            _stopwatch = stopwatch;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_stopwatch.IsRunning)
                _stopwatch.Start();

            var response = await next();

            var elapsedMilliseconds = _stopwatch.ElapsedMilliseconds;
            _logger.LogTrace("Treatment for {RequestType} in the mediator pipeline took : {ElapsedMilliseconds}",
                request.GetType().Name, elapsedMilliseconds);

            return response;
        }
    }
}
