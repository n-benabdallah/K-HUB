using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Temporaries.Projets;
using Hkn.Domain.Temporaries.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Hkn.Application.Common;

public interface IHokenDbContext
{
    #region Module.Notes
    DbSet<NoteEntity> Notes { get; }
    #endregion

    #region Module.Procedures
    DbSet<ProcedureEntity> Procedures { get; }
    #endregion

    #region Module.Projets
    DbSet<ProjetEntity> Projets { get; }
    #endregion

    #region Module.Taches
    DbSet<TacheEntity> Taches { get; }
    #endregion

    #region Module.Users
    DbSet<UserEntity> Users { get; }
    #endregion

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    DatabaseFacade DatabaseFacade { get; }
}
