using Hkn.Domain;

namespace Hkn.Presentation.WebApi.Data;

public class HokenDbContextSeed
{
    public async Task SeedAsync(HokenDbContext context, IServiceProvider services,
    ILogger<HokenDbContext> logger, int retry = 0)
    {
        int retryForAvaiability = retry;

        try
        {

        }
        catch (Exception ex)
        {
            if (retryForAvaiability < 10)
            {
                retryForAvaiability++;

                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(HokenDbContext));

                await SeedAsync(context, services, logger, retryForAvaiability);
            }
        }
    }
}
