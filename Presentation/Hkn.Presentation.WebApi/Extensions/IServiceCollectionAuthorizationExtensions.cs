using Hkn.Presentation.WebApi.Extensions.Authorizations;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IServiceCollectionAuthorizationExtensions
{
    public static IServiceCollection AddHokenAuthorization(this IServiceCollection services)
    {
        _ = services.AddAuthorization(configure =>
        {
            configure.AddNoteAuthorizations();
            configure.AddProjetAuthorizations();
            configure.AddUserAuthorizations();
        });

        return services;
    }
}
