using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;

/// <summary>
/// Factory utilitaire pour créer des instances de NoteEntity avec des valeurs par défaut.
/// </summary>
public static class NoteEntityFactory
{
    public static NoteEntity Create(
        Guid? id = null,
        Guid? applicationId = null,
        string commentaire = "test")
    {
        return new NoteEntity
        {
            Id = id ?? Guid.NewGuid(),
            ApplicationId = applicationId ?? Guid.NewGuid(),
            Statut = NoteStatutEnum.Brouillon,
            Criticite = NoteCriticiteEnum.Normal,
            Visibilite = NoteVisibiliteEnum.General,
            Commentaire = commentaire,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };
    }
}