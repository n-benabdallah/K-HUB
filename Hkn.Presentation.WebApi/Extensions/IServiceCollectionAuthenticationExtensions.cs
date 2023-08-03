using Hkn.Presentation.WebApi.AuthHandlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IServiceCollectionAuthenticationExtensions
{
    public static IServiceCollection AddHokenAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer(options =>
        {
            options.Authority = "http://localhost:8080/realms/hoken/";
            options.RequireHttpsMetadata = false;
            options.Audience = "hoken_web_api";

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];

                    // If the request is for our hub...
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) &&
                        (path.StartsWithSegments("/hubs/chat")))
                    {
                        // Read the token out of the query string
                        context.Token = accessToken;
                    }
                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }
}
