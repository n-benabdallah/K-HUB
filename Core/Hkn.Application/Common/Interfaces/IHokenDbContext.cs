using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Hkn.Domain.Modules.LiaisonsNotes.Notes.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Relances.Entities;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienTaches.Entities;

namespace Hkn.Application.Common.Interfaces;
public interface IHokenDbContext
{
    #region Module.Notes
    DbSet<NoteEntity> Notes { get; }
    #endregion

    #region Module.Taches
    DbSet<TacheEntity> Taches { get; }
    #endregion

    #region Module.Relances
    DbSet<RelanceEntity> Relances { get; }
    #endregion

    #region Module.LiaisonsNotes
    DbSet<LiaisonNoteEntity> LiaisonsNotes { get; }
    #endregion

    #region Module.LiaisonsTaches
    DbSet<LiaisonTacheEntity> LiaisonsTaches { get; }
    #endregion

    #region Module.LiaisonsRelances
    DbSet<LiaisonRelanceEntity> LiaisonsRelances { get; }
    #endregion

    #region Module.LiaisonsHangfireRelances
    DbSet<LiaisonHangfireRelanceEntity> LiaisonsHangfireRelances { get; }
    #endregion

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    DatabaseFacade DatabaseFacade { get; }
}
