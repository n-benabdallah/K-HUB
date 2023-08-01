using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain;
using Hkn.Domain.Projet;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Presentation.WebApi.Data;

public class HokenDbContextSeed
{
    public async Task SeedAsync(IHokenDbContext context, IServiceProvider services,
    ILogger<IHokenDbContext> logger, int retry = 0)
    {
        int retryForAvaiability = retry;

        IMapper mapper = services.GetRequiredService<IMapper>();

        try
        {
            foreach (Projet projet in GetInitialProjets())
            {
                if(!await context.Set<ProjetEntity>().AnyAsync(x => x.Nom == projet.Nom))
                {
                    _ = await context.Set<ProjetEntity>().AddAsync(mapper.Map<ProjetEntity>(projet));
                    _ = await context.SaveChangesAsync();
                }
            }

            foreach (User user in GetInitialUsers())
            {
                if (!await context.Set<UserEntity>().AnyAsync(x => x.Email == user.Email))
                {
                    _ = await context.Set<UserEntity>().AddAsync(mapper.Map<UserEntity>(user));
                    _ = await context.SaveChangesAsync();
                }
            }
        }
        catch (Exception ex)
        {
            if (retryForAvaiability < 10)
            {
                retryForAvaiability++;

                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(IHokenDbContext));

                await SeedAsync(context, services, logger, retryForAvaiability);
            }
        }
    }

    private IEnumerable<User> GetInitialUsers()
    {
        return new List<User>
        {
            new User
            {
                Email = "p.derycker@hoken.fr",
                Prenom = "Pedro",
                Nom = "De Rycker"
            },
            new User
            {
                Email = "r.sen@hoken.fr",
                Prenom = "Rasit",
                Nom = "Sen"
            }
        };
    }

    private IEnumerable<Projet> GetInitialProjets()
    {
        return new List<Projet>
        {
            new Projet
            {
                Nom = "Pedro Construction",
            },
            new Projet
            {
                Nom = "Rasit Construction",
            },
            new Projet
            {
                Nom = "Leila Construction",
            },
            new Projet
            {
                Nom = "Manon Construction",
            },
            new Projet
            {
                Nom = "Lisa Construction",
            },
            new Projet
            {
                Nom = "Stéphane Construction",
            }
        };
    }
}
