using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Hkn.Presentation.WebApi.ContractTests;

public class ApiFactory : WebApplicationFactory<global::Program>
{
    public Mock<IMediator> MediatorMock { get; } = new(MockBehavior.Strict);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // On enlève tous les enregistrements existants d'IMediator
            var mediatorDescriptors = services
                .Where(d => d.ServiceType == typeof(IMediator))
                .ToList();

            foreach (var descriptor in mediatorDescriptors)
            {
                services.Remove(descriptor);
            }

            // Et on injecte notre mock
            services.AddSingleton(MediatorMock.Object);
        });
    }
}
