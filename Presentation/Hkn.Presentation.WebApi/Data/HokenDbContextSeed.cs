using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Temporaries.Projets;
using Hkn.Domain.Temporaries.Users;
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
                if(!await context.Projets.AnyAsync(x => x.Nom == projet.Nom))
                {
                    _ = await context.Projets.AddAsync(mapper.Map<ProjetEntity>(projet));
                    _ = await context.SaveChangesAsync();
                }
            }

            List<UserEntity> users = new List<UserEntity>();
            foreach (User user in GetInitialUsers())
            {
                var existingUser = await context.Users
                    .Where(x => x.Email == user.Email)
                    .SingleOrDefaultAsync();
                if (existingUser is null)
                {
                    var result = await context.Users
                        .AddAsync(mapper.Map<UserEntity>(user));
                    _ = await context.SaveChangesAsync();
                    users.Add(result.Entity);
                }
                else
                {
                    users.Add(existingUser);
                }
            }

            foreach (Equipe equipe in GetInitialEquipes())
            {
                var exisitingEquipe = await context.Equipes
                    .Include(x => x.Membres)
                    .Where(x => x.Nom == equipe.Nom)
                    .SingleOrDefaultAsync();

                if (exisitingEquipe is null)
                {
                    var result = await context.Equipes.AddAsync(mapper.Map<EquipeEntity>(equipe));
                    _ = await context.SaveChangesAsync();
                    exisitingEquipe = result.Entity;
                }

                List<MembreEntity> membres = new List<MembreEntity>();
                foreach (UserEntity user in users)
                {
                    if (exisitingEquipe.Membres?.Any(x => x.UserId == user.Id) == false)
                    {
                        membres.Add(new MembreEntity
                        {
                            UserId = user.Id
                        });
                    }
                }

                if (exisitingEquipe.Membres is null)
                {
                    exisitingEquipe.Membres = new List<MembreEntity>(membres);
                }
                else
                {
                    var membres_temp = new List<MembreEntity>(exisitingEquipe.Membres);
                    membres_temp.AddRange(membres);
                    exisitingEquipe.Membres = membres_temp;
                }
                _ = await context.SaveChangesAsync();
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

    private IEnumerable<Equipe> GetInitialEquipes()
    {
        return new List<Equipe>
        {
            new Equipe
            {
                Nom = "Team Blue"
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
