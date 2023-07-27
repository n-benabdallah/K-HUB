using FluentValidation;
using Hkn.Module.Notes.Models;
using Hkn.Module.Notes.Services;
using Hkn.Module.Notes.Validators;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionValidatorsExtensions
    {
        public static IServiceCollection AddHokenValidators(this IServiceCollection services)
        {
            services.AddScoped<IValidator<Note>, NoteValidator>();
            services.AddScoped<IValidator<Projet>, ProjetValidator>();
            services.AddScoped<IValidator<User>, UserValidator>();

            return services;
        }
    }
}
