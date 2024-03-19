using FluentValidation;
using Hkn.Application.Common.Behaviors;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Services;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        _ = services.AddMediatR(cfg => {
            _ = cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            _ = cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        _ = services.AddScoped<ILiaisonsNotesService, LiaisonsNotesService>();
        _ = services.AddScoped<ILiaisonsTachesService, LiaisonsTachesService>();

        return services;
    }
}
