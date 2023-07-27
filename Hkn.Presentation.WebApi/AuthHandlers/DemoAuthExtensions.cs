using Microsoft.AspNetCore.Authentication;

namespace Hkn.Presentation.WebApi.AuthHandlers
{
    public static class DemoAuthExtensions
    {
        public static AuthenticationBuilder AddHokenDemoAuth(this AuthenticationBuilder builder, string name)
        {
            builder.AddScheme<DemoAuthOptions, DemoAuthHandler>(DemoAuthDefaults.AuthenticationScheme, options =>
            {

            });

            return builder;
        }
    }
}
