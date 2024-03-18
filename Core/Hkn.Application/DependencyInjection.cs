using FluentValidation;
using Hkn.Application.Common.Behaviors;
using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Services;
using Hkn.Application.Modules.LiaisonsTaches.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Services;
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
