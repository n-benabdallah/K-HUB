using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Hkn.Application.Common.Interfaces;
public interface IHokenDbContext
{
    #region Module.Notes
    DbSet<NoteEntity> Notes { get; }
    #endregion

    #region Module.Taches
    DbSet<TacheEntity> Taches { get; }
    #endregion

    #region Module.LiaisonsNotes
    DbSet<LiaisonNoteEntity> LiaisonsNotes { get; }
    #endregion

    #region Module.LiaisonsTaches
    DbSet<LiaisonTacheEntity> LiaisonsTaches { get; }
    #endregion

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    DatabaseFacade DatabaseFacade { get; }
}
