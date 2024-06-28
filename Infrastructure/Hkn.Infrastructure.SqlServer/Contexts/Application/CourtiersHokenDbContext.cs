using Hkn.Domain.Application.CoucheCourtiers.Agences.Entities;
using Hkn.Domain.Application.CoucheCourtiers.Groupements;
using Hkn.Domain.Application.CoucheCourtiers.Interlocuteurs.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext
{
    internal const string _schemaCoucheCourtiers = "Courtiers";

    public DbSet<AgenceEntity> Agences => Set<AgenceEntity>();
    public DbSet<AgenceCompagnieEntity> AgenceCompagnies => Set<AgenceCompagnieEntity>();
    public DbSet<AgenceCoordonneesBancairesEntity> AgenceCoordonneesBancaires=> Set<AgenceCoordonneesBancairesEntity>();
    public DbSet<AgenceCoordonneesPostalesEntity> AgenceCoordonneesPostales => Set<AgenceCoordonneesPostalesEntity>();
    public DbSet<AgenceEmailEntity> AgenceEmails => Set<AgenceEmailEntity>();
    public DbSet<AgenceMomentCleEntity> AgenceMomentsCles => Set<AgenceMomentCleEntity>();
    public DbSet<AgenceTelephoneEntity> AgenceTelephones => Set<AgenceTelephoneEntity>();

    public DbSet<InterlocuteurEntity> Interlocuteurs => Set<InterlocuteurEntity>();
    public DbSet<InterlocuteurEmailEntity> InterlocuteurEmails => Set<InterlocuteurEmailEntity>();
    public DbSet<InterlocuteurTelephoneEntity> InterlocuteurTelephones => Set<InterlocuteurTelephoneEntity>();

    public DbSet<GroupementEntity> Groupements => Set<GroupementEntity>();
    public DbSet<GroupementEntity_AgenceEntity> Groupements_Agences => Set<GroupementEntity_AgenceEntity>();
}
