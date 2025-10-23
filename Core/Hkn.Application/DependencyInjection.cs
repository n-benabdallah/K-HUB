using FluentValidation;
using Hkn.Application.Common.Behaviors;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Services;
using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Services;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Services;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Services;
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
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly()); //services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        _ = services.AddMediatR(cfg => {
            _ = cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            //_ = cfg.AddBehavior(typeof(IRequestPreProcessor<>), typeof(LoggingBehavior<>));
            _ = cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
            _ = cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            _ = cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        _ = services.AddScoped<ILiensNotesService, LiensNotesService>();
        _ = services.AddScoped<ILiensTachesService, LiensTachesService>();
        _ = services.AddScoped<ILiensRelancesService, LiensRelancesService>();
        //_ = services.AddScoped<ILiensHangfireRelancesService, LiensHangfireRelancesService>();

        _ = services.AddScoped<ICourtierService, CourtierService>();
        _ = services.AddScoped<IComptaService, ComptaService>();

        return services;
    }
}