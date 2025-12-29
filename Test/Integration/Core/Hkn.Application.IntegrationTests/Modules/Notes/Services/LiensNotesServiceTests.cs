using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Mappings;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Notes.Services;
using Hkn.Domain.Application.LienNotes.Entities;
using Hkn.Domain.Application.LienNotes.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.IntegrationTests.Modules.Notes.Services;

[TestFixture]
public class LiensNotesServiceTests
{
    private NotesModuleTestDbContext _efContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<INotesService> _notesServiceMock = null!;
    private IMapper _mapper = null!;
    private LiensNotesService _service = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        // SQLite in-memory (la DB vit tant que la connexion reste ouverte)
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<NotesModuleTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _efContext = new NotesModuleTestDbContext(options);

        // Crée le schéma SQLite basé sur le modèle du TestDbContext
        _efContext.Database.EnsureCreated();

        // FK ON (même si ici tu n’as pas de FK, on garde la règle standard)
        _efContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        // Mock IHokenDbContext => ne fournit QUE LiensNotes (+ SaveChangesAsync par sécurité si un jour le service l'appelle)
        _contextMock = new Mock<IHokenDbContext>(MockBehavior.Strict);
        _contextMock
            .Setup(x => x.LiensNotes)
            .Returns(_efContext.LiensNotes);

        _contextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _efContext.SaveChangesAsync(ct));

        // AutoMapper réel avec les profils existants
        var loggerFactory = LoggerFactory.Create(builder => { });
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<LienNoteProfile>();
            cfg.AddProfile<NoteProfile>();
        }, loggerFactory);

        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _notesServiceMock = new Mock<INotesService>(MockBehavior.Strict);

        _service = new LiensNotesService(
            Mock.Of<ILogger<LiensNotesService>>(),
            _contextMock.Object,
            _mapper,
            _notesServiceMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _efContext.Dispose();
        _connection.Dispose();

        _notesServiceMock.VerifyNoOtherCalls();
        _contextMock.Verify(x => x.LiensNotes, Times.AtLeastOnce);
    }

    // --------------------------------------------------------------------
    // CreateLienNoteAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task CreateLienNote_Should_Insert_And_Return_Mapped_Lien()
    {
        // Arrange : on ne met PAS d’Id, il sera géré par l’infra / EF
        var lien = new LienNote
        {
            // Id = Guid.Empty par défaut
            ModuleId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        // Act
        var result = await _service.CreateLienNoteAsync(lien);

        // Assert : l’Id doit être généré (non vide)
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);

        // les autres champs doivent être mappés correctement
        result.ModuleId.Should().Be(lien.ModuleId);
        result.Module.Should().Be(lien.Module);
        result.CoucheMetier.Should().Be(lien.CoucheMetier);
        result.CoucheMetierId.Should().Be(lien.CoucheMetierId);

        // vérifier que l’entité existe bien en base avec le même Id que le résultat
        var entity = await _efContext.LiensNotes.FindAsync(result.Id);
        entity.Should().NotBeNull();
        entity!.ModuleId.Should().Be(lien.ModuleId);
        entity.CoucheMetier.Should().Be((LienNoteCoucheMetierEnum)lien.CoucheMetier);
        entity.CoucheMetierId.Should().Be(lien.CoucheMetierId);
    }

    // --------------------------------------------------------------------
    // UpdateLienNoteAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task UpdateLienNote_Should_Update_Existing_Entity()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        var updated = new LienNote
        {
            Id = id,
            ModuleId = entity.ModuleId,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        var result = await _service.UpdateLienNoteAsync(updated);

        result.Id.Should().Be(id);
        result.CoucheMetier.Should().Be(LienNoteCoucheMetier.Dossier);
        result.CoucheMetierId.Should().Be(updated.CoucheMetierId);

        var entityReloaded = await _efContext.LiensNotes.FindAsync(id);
        entityReloaded.Should().NotBeNull();
        entityReloaded!.CoucheMetier.Should().Be(LienNoteCoucheMetierEnum.Dossier);
        entityReloaded.CoucheMetierId.Should().Be(updated.CoucheMetierId);
    }

    [Test]
    public async Task UpdateLienNote_When_Not_Found_Should_Wrap_ArgumentException()
    {
        var updated = new LienNote
        {
            Id = Guid.NewGuid()
        };

        Func<Task> act = async () => await _service.UpdateLienNoteAsync(updated);

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("mise à jour du lien de note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // DeleteLienNoteAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task DeleteLienNote_Should_Set_SuppressionToken_And_Mark_Deleted()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            EstSupprime = false,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        var token = Guid.NewGuid();

        var result = await _service.DeleteLienNoteAsync(id, token);

        result.Id.Should().Be(id);
        result.SuppressionToken.Should().Be(token);

        var tracked = _efContext.ChangeTracker.Entries<LienNoteEntity>().Single();
        tracked.State.Should().Be(EntityState.Deleted);
        tracked.Entity.SuppressionToken.Should().Be(token);
    }

    [Test]
    public async Task DeleteLienNote_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.DeleteLienNoteAsync(Guid.NewGuid(), Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("suppression du lien de la note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    [Test]
    public async Task DeleteLienNote_When_Already_Deleted_Should_Wrap_ArgumentException()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            EstSupprime = true,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        Func<Task> act = async () =>
            await _service.DeleteLienNoteAsync(id, Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("suppression du lien de la note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("déjà été supprimée");
    }

    // --------------------------------------------------------------------
    // RestoreLienNoteAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task RestoreLienNote_Should_Reset_SoftDelete_Flags()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            EstSupprime = true,
            SuppressionDate = DateTimeOffset.UtcNow,
            SuppressionToken = Guid.NewGuid(),
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.RestoreLienNoteAsync(id);

        result.EstSupprime.Should().BeFalse();
        result.SuppressionDate.Should().BeNull();
        result.SuppressionToken.Should().BeNull();

        var entityReloaded = await _efContext.LiensNotes.FindAsync(id);
        entityReloaded.Should().NotBeNull();
        entityReloaded!.EstSupprime.Should().BeFalse();
        entityReloaded.SuppressionDate.Should().BeNull();
        entityReloaded.SuppressionToken.Should().BeNull();
    }

    [Test]
    public async Task RestoreLienNote_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.RestoreLienNoteAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("restitution de la note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    [Test]
    public async Task RestoreLienNote_When_Not_Deleted_Should_Wrap_ArgumentException()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            EstSupprime = false,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        Func<Task> act = async () =>
            await _service.RestoreLienNoteAsync(id);

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("restitution de la note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'a pas été supprimée");
    }

    // --------------------------------------------------------------------
    // GetLienNoteByIdAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLienNoteById_Should_Return_Mapped_Lien()
    {
        var id = Guid.NewGuid();
        var entity = new LienNoteEntity
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.GetLienNoteByIdAsync(id);

        result.Id.Should().Be(id);
        result.ModuleId.Should().Be(entity.ModuleId);
        result.CoucheMetier.Should().Be(LienNoteCoucheMetier.Dossier);
        result.CoucheMetierId.Should().Be(entity.CoucheMetierId);
    }

    [Test]
    public async Task GetLienNoteById_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.GetLienNoteByIdAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("récupération du lien de note");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // FilterLiensNotesAsync : filtres lien + jointure notes + NoteFiltre
    // --------------------------------------------------------------------

    [Test]
    public async Task FilterLiensNotes_Should_Filter_On_Lien_Fields_And_Attach_Notes()
    {
        // Arrange
        var cmId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var token = Guid.NewGuid();

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensNotes.AddRange(
            new LienNoteEntity
            {
                Id = id1,
                ModuleId = Guid.NewGuid(),
                CoucheMetierId = cmId,
                CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
                CreationUserId = creatorId,
                ModificationUserId = creatorId,
                SuppressionToken = token,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now
            },
            new LienNoteEntity
            {
                Id = id2,
                ModuleId = Guid.NewGuid(),
                CoucheMetierId = Guid.NewGuid(),
                CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = creatorId,
                SuppressionToken = Guid.NewGuid(),
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now
            }
        );
        await _efContext.SaveChangesAsync();

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
            {
                // On renvoie une note pour chaque id demandé
                return ids.Select(id => new Note
                {
                    Id = id,
                    ModuleId = Guid.NewGuid(),
                    Statut = NoteStatut.Brouillon,
                    Criticite = NoteCriticite.Normal,
                    Visibilite = NoteVisibilite.General,
                    Commentaire = "test"
                }).ToList();
            });

        var filtre = new LienNoteFiltre
        {
            SuppressionToken = token,
            CoucheMetierId = cmId,
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CreateurId = creatorId,
            NoteFiltre = new NoteFiltre
            {
                InclureSupprime = true
            }
        };

        // Act
        var result = await _service.FilterLiensNotesAsync(filtre);

        // Assert : on a bien filtré sur les champs de LienNote
        result.Should().HaveCount(1);
        var lien = result.Single();
        lien.Id.Should().Be(id1);
        lien.ModuleId.Should().NotBeEmpty();
        lien.Note.Should().NotBeNull();
        lien.Note!.Id.Should().Be(id1);
        lien.Note.Commentaire.Should().Be("test");

        // Et le service de notes a bien été appelé UNE FOIS
        // avec UNIQUEMENT l’id du lien qui passe les filtres
        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids =>
                    ids.Count() == 1 && ids.Contains(id1)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensNotes_Should_Apply_NoteFiltre_And_Exclude_SoftDeleted_When_InclureSupprime_False()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensNotes.AddRange(
            new LienNoteEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienNoteEntity
            {
                Id = id2,
                EstSupprime = true,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            }
        );
        await _efContext.SaveChangesAsync();

        var date = DateTimeOffset.UtcNow.Date;

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                new List<Note>
                {
                    new()
                    {
                        Id = id1,
                        Statut = NoteStatut.Brouillon,
                        Criticite = NoteCriticite.Normal,
                        Visibilite = NoteVisibilite.General,
                        PublicationDate = date,
                        Commentaire = "abc-match"
                    },
                    new()
                    {
                        Id = id2,
                        Statut = NoteStatut.Publie,
                        Criticite = NoteCriticite.Critique,
                        Visibilite = NoteVisibilite.General,
                        PublicationDate = date,
                        Commentaire = "nope"
                    }
                });

        var filtre = new LienNoteFiltre
        {
            NoteFiltre = new NoteFiltre
            {
                InclureSupprime = false,
                Statut = NoteStatut.Brouillon,
                Criticite = NoteCriticite.Normal,
                Visibilite = NoteVisibilite.General,
                PublicationDate = date,
                Commentaire = "abc"
            }
        };

        var result = await _service.FilterLiensNotesAsync(filtre);

        result.Should().HaveCount(1);
        var lien = result[0];
        lien.Id.Should().Be(id1);
        lien.Note.Should().NotBeNull();
        lien.Note!.Statut.Should().Be(NoteStatut.Brouillon);
        lien.Note.Commentaire.Should().Contain("abc");

        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ------ nouveaux tests autour de NoteFiltre et cas bord -------------

    [Test]
    public async Task FilterLiensNotes_With_NoteFiltre_When_No_Note_Matches_Should_Return_Empty()
    {
        var id = Guid.NewGuid();

        _efContext.LiensNotes.Add(
            new LienNoteEntity
            {
                Id = id,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Note>
            {
                new()
                {
                    Id = id,
                    Statut = NoteStatut.Publie, // ne matche pas le filtre
                    Criticite = NoteCriticite.Critique,
                    Visibilite = NoteVisibilite.General,
                    Commentaire = "no-match"
                }
            });

        var filtre = new LienNoteFiltre
        {
            NoteFiltre = new NoteFiltre
            {
                InclureSupprime = false,
                Statut = NoteStatut.Brouillon
            }
        };

        var result = await _service.FilterLiensNotesAsync(filtre);

        result.Should().BeEmpty();

        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Single() == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensNotes_When_NotesService_Returns_Subset_Should_Leave_Liens_With_Null_Notes_If_No_NoteFiltre()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensNotes.AddRange(
            new LienNoteEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienNoteEntity
            {
                Id = id2,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                new List<Note>
                {
                    new()
                    {
                        Id = id1,
                        Statut = NoteStatut.Brouillon,
                        Criticite = NoteCriticite.Normal,
                        Visibilite = NoteVisibilite.General,
                        Commentaire = "only-one"
                    }
                    // pas de note pour id2
                });

        var filtre = new LienNoteFiltre
        {
            NoteFiltre = null // => FiltrerLiensAvecNotes ne filtre pas
        };

        var result = await _service.FilterLiensNotesAsync(filtre);

        result.Should().HaveCount(2);
        var lien1 = result.Single(x => x.Id == id1);
        var lien2 = result.Single(x => x.Id == id2);

        lien1.Note.Should().NotBeNull();
        lien1.Note!.Id.Should().Be(id1);

        lien2.Note.Should().BeNull();

        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Count() == 2),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensNotes_With_DateFilters_On_Lien_Should_Combine_Creation_Modification_And_SuppressionDates()
    {
        var creationDate = new DateTime(2024, 1, 10);
        var modificationDate = new DateTime(2024, 1, 10);
        var suppressionDate = new DateTime(2024, 1, 15);

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();

        _efContext.LiensNotes.AddRange(
            // match Creation + Modification mais pas Suppression
            new LienNoteEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = creationDate,
                ModificationDate = modificationDate,
                SuppressionDate = null,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            // autre CreationDate
            new LienNoteEntity
            {
                Id = id2,
                EstSupprime = false,
                CreationDate = creationDate.AddDays(1),
                ModificationDate = modificationDate,
                SuppressionDate = null,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            // match les 3 dates
            new LienNoteEntity
            {
                Id = id3,
                EstSupprime = false,
                CreationDate = creationDate,
                ModificationDate = modificationDate,
                SuppressionDate = suppressionDate,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                ids.Select(id => new Note
                {
                    Id = id,
                    Statut = NoteStatut.Brouillon,
                    Criticite = NoteCriticite.Normal,
                    Visibilite = NoteVisibilite.General
                }).ToList());

        var filtre = new LienNoteFiltre
        {
            NoteFiltre = new NoteFiltre
            {
                InclureSupprime = true,
                CreationDate = creationDate,
                ModificationDate = modificationDate,
                SuppressionDate = suppressionDate
            }
        };

        var result = await _service.FilterLiensNotesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id3);

        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Contains(id3)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensNotes_With_PublicationDate_Interval_Should_Filter_On_Note_PublicationDate()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();

        _efContext.LiensNotes.AddRange(
            new LienNoteEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienNoteEntity
            {
                Id = id2,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienNoteEntity
            {
                Id = id3,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        var pub1 = new DateTime(2024, 2, 10);
        var pub2 = new DateTime(2024, 2, 15);
        var pub3 = new DateTime(2024, 2, 20);

        _notesServiceMock
            .Setup(s => s.ListNotesByIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                new List<Note>
                {
                    new() { Id = id1, PublicationDate = pub1, Statut = NoteStatut.Brouillon },
                    new() { Id = id2, PublicationDate = pub2, Statut = NoteStatut.Brouillon },
                    new() { Id = id3, PublicationDate = pub3, Statut = NoteStatut.Brouillon }
                });

        var from = new DateTime(2024, 2, 11);
        var to = new DateTime(2024, 2, 18);

        var filtre = new LienNoteFiltre
        {
            NoteFiltre = new NoteFiltre
            {
                InclureSupprime = true,
                IntervalleDateDebut = from,
                IntervalleDateFin = to
            }
        };

        var result = await _service.FilterLiensNotesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id2);
        result[0].Note.Should().NotBeNull();
        result[0].Note!.PublicationDate!.Value.Date.Should().Be(pub2.Date);

        _notesServiceMock.Verify(
            s => s.ListNotesByIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Contains(id3)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // --------------------------------------------------------------------
    // GetLiensNotesByCoucheMetierAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLiensNotesByCoucheMetier_Should_Return_Liens_With_Notes()
    {
        var cmId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var lienId = Guid.NewGuid();

        var entity = new LienNoteEntity
        {
            Id = lienId,
            ModuleId = moduleId,
            CoucheMetierId = cmId,
            CoucheMetier = LienNoteCoucheMetierEnum.Dossier,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensNotes.Add(entity);
        await _efContext.SaveChangesAsync();

        _notesServiceMock
            .Setup(s => s.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note
            {
                Id = lienId,
                ModuleId = moduleId,
                Statut = NoteStatut.Brouillon
            });

        var result = await _service.GetLiensNotesByCoucheMetierAsync(
            cmId,
            LienNoteCoucheMetier.Dossier,
            CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(lienId);
        result[0].Note.Should().NotBeNull();
        result[0].Note!.Id.Should().Be(lienId);

        _notesServiceMock.Verify(
            s => s.GetNoteByIdAsync(moduleId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetLiensNotesByCoucheMetier_When_No_Liens_Should_Return_Empty_And_Not_Call_NotesService()
    {
        var cmId = Guid.NewGuid();

        var result = await _service.GetLiensNotesByCoucheMetierAsync(
            cmId,
            LienNoteCoucheMetier.Dossier,
            CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEmpty();

        _notesServiceMock.Verify(
            s => s.GetNoteByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}

/// <summary>
/// DbContext EF Core SQLite in-memory minimal pour les tests de LiensNotesService.
/// Il ne connaît QUE LienNoteEntity.
/// </summary>
internal class NotesModuleTestDbContext : DbContext
{
    public NotesModuleTestDbContext(DbContextOptions<NotesModuleTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<LienNoteEntity> LiensNotes => Set<LienNoteEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LienNoteEntity>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
        });
    }
}