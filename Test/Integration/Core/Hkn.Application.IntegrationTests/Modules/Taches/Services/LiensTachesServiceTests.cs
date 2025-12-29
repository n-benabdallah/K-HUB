using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Mappings;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Modules.Taches.Services;
using Hkn.Domain.Application.LienTaches.Entities;
using Hkn.Domain.Application.LienTaches.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.IntegrationTests.Modules.Taches.Services;

[TestFixture]
public class LiensTachesServiceTests
{
    private TachesModuleTestDbContext _efContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<ITachesService> _tachesServiceMock = null!;
    private IMapper _mapper = null!;
    private LiensTachesService _service = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        // SQLite in-memory : DB vivante tant que la connexion reste ouverte
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TachesModuleTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _efContext = new TachesModuleTestDbContext(options);

        // Crée le schéma SQLite depuis le modèle EF
        _efContext.Database.EnsureCreated();

        // Active les FK (bonne pratique)
        _efContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>(MockBehavior.Strict);
        _contextMock
            .Setup(x => x.LiensTaches)
            .Returns(_efContext.LiensTaches);

        // Par sécurité si un jour le service appelle SaveChangesAsync
        _contextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _efContext.SaveChangesAsync(ct));

        var loggerFactory = LoggerFactory.Create(builder => { });

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<LienTacheProfile>();
            cfg.AddProfile<TacheProfile>();
        }, loggerFactory);

        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _tachesServiceMock = new Mock<ITachesService>(MockBehavior.Strict);

        _service = new LiensTachesService(
            Mock.Of<ILogger<LiensTachesService>>(),
            _contextMock.Object,
            _mapper,
            _tachesServiceMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _efContext.Dispose();
        _connection.Dispose();

        _tachesServiceMock.VerifyNoOtherCalls();
        _contextMock.Verify(x => x.LiensTaches, Times.AtLeastOnce);
    }

    // --------------------------------------------------------------------
    // CreateLienTacheAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task CreateLienTache_Should_Insert_And_Return_Mapped_Lien()
    {
        var lien = new LienTache
        {
            ModuleId = Guid.NewGuid(),
            CoucheMetier = default, // valeur quelconque du LienTacheCoucheMetier
            CoucheMetierId = Guid.NewGuid()
        };

        var result = await _service.CreateLienTacheAsync(lien, CancellationToken.None);

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.ModuleId.Should().Be(lien.ModuleId);
        result.CoucheMetier.Should().Be(lien.CoucheMetier);
        result.CoucheMetierId.Should().Be(lien.CoucheMetierId);

        var entity = await _efContext.LiensTaches.FindAsync(result.Id);
        entity.Should().NotBeNull();
        entity!.ModuleId.Should().Be(lien.ModuleId);
        entity.CoucheMetier.Should().Be((LienTacheCoucheMetierEnum)lien.CoucheMetier);
        entity.CoucheMetierId.Should().Be(lien.CoucheMetierId);
    }

    // --------------------------------------------------------------------
    // UpdateLienTacheAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task UpdateLienTache_Should_Update_Existing_Entity()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            CoucheMetier = default,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        var updated = new LienTache
        {
            Id = id,
            ModuleId = entity.ModuleId,
            CoucheMetier = entity.CoucheMetier switch
            {
                _ => default
            },
            CoucheMetierId = Guid.NewGuid()
        };

        var result = await _service.UpdateLienTacheAsync(updated);

        result.Id.Should().Be(id);
        result.CoucheMetierId.Should().Be(updated.CoucheMetierId);

        var reloaded = await _efContext.LiensTaches.FindAsync(id);
        reloaded.Should().NotBeNull();
        reloaded!.CoucheMetierId.Should().Be(updated.CoucheMetierId);
    }

    [Test]
    public async Task UpdateLienTache_When_Not_Found_Should_Wrap_ArgumentException()
    {
        var lien = new LienTache { Id = Guid.NewGuid() };

        Func<Task> act = async () => await _service.UpdateLienTacheAsync(lien);

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("mise à jour du lien de tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // DeleteLienTacheAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task DeleteLienTache_Should_Set_SuppressionToken_And_Mark_Deleted()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
        {
            Id = id,
            EstSupprime = false,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        var token = Guid.NewGuid();

        var result = await _service.DeleteLienTacheAsync(id, token);

        result.Id.Should().Be(id);
        result.SuppressionToken.Should().Be(token);

        var tracked = _efContext.ChangeTracker.Entries<LienTacheEntity>().Single();
        tracked.State.Should().Be(EntityState.Deleted);
        tracked.Entity.SuppressionToken.Should().Be(token);
    }

    [Test]
    public async Task DeleteLienTache_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.DeleteLienTacheAsync(Guid.NewGuid(), Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("suppression de la tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    [Test]
    public async Task DeleteLienTache_When_Already_Deleted_Should_Wrap_ArgumentException()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
        {
            Id = id,
            EstSupprime = true,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        Func<Task> act = async () =>
            await _service.DeleteLienTacheAsync(id, Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("suppression de la tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("déjà été supprimée");
    }

    // --------------------------------------------------------------------
    // RestoreLienTacheAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task RestoreLienTache_Should_Reset_SoftDelete_Flags()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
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
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.RestoreLienTacheAsync(id);

        result.EstSupprime.Should().BeFalse();
        result.SuppressionDate.Should().BeNull();
        result.SuppressionToken.Should().BeNull();

        var reloaded = await _efContext.LiensTaches.FindAsync(id);
        reloaded.Should().NotBeNull();
        reloaded!.EstSupprime.Should().BeFalse();
        reloaded.SuppressionDate.Should().BeNull();
        reloaded.SuppressionToken.Should().BeNull();
    }

    [Test]
    public async Task RestoreLienTache_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.RestoreLienTacheAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("restitution de la tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    [Test]
    public async Task RestoreLienTache_When_Not_Deleted_Should_Wrap_ArgumentException()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
        {
            Id = id,
            EstSupprime = false,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid()
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        Func<Task> act = async () =>
            await _service.RestoreLienTacheAsync(id);

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("restitution de la tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'a pas été supprimée");
    }

    // --------------------------------------------------------------------
    // GetLienTacheByIdAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLienTacheById_Should_Return_Mapped_Lien()
    {
        var id = Guid.NewGuid();
        var entity = new LienTacheEntity
        {
            Id = id,
            ModuleId = Guid.NewGuid(),
            CoucheMetier = default,
            CoucheMetierId = Guid.NewGuid(),
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.GetLienTacheByIdAsync(id);

        result.Id.Should().Be(id);
        result.ModuleId.Should().Be(entity.ModuleId);
        result.CoucheMetierId.Should().Be(entity.CoucheMetierId);
    }

    [Test]
    public async Task GetLienTacheById_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.GetLienTacheByIdAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("récupération du lien de tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // GetLienTacheSuppressionTokenAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLienTacheSuppressionToken_Should_Return_Token()
    {
        var id = Guid.NewGuid();
        var token = Guid.NewGuid();

        var entity = new LienTacheEntity
        {
            Id = id,
            SuppressionToken = token,
            CreationDate = DateTime.Now,
            ModificationDate = DateTime.Now,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            EstSupprime = false
        };
        _efContext.LiensTaches.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.GetLienTacheSuppressionTokenAsync(id);

        result.Should().Be(token);
    }

    [Test]
    public async Task GetLienTacheSuppressionToken_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.GetLienTacheSuppressionTokenAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Contain("récupération du token de suppression du lien tâche");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // FilterLiensTachesAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task FilterLiensTaches_Should_Filter_On_Lien_Fields_And_Attach_Taches()
    {
        var cmId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var coucheMetier = default(LienTacheCoucheMetier);

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                ModuleId = Guid.NewGuid(),
                CoucheMetierId = cmId,
                CoucheMetier = (LienTacheCoucheMetierEnum)coucheMetier,
                CreationUserId = creatorId,
                ModificationUserId = creatorId,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now
            },
            new LienTacheEntity
            {
                Id = id2,
                ModuleId = Guid.NewGuid(),
                CoucheMetierId = Guid.NewGuid(),
                CoucheMetier = (LienTacheCoucheMetierEnum)coucheMetier,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = creatorId,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now
            }
        );
        await _efContext.SaveChangesAsync();

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                ids.Select(id => new Tache
                {
                    Id = id,
                    Statut = default,
                    Criticite = default,
                    Type = default,
                    Categorie = default,
                    Titre = "test"
                }).ToList());

        var filtre = new LienTacheFiltre
        {
            CoucheMetierId = cmId,
            CoucheMetier = coucheMetier,
            CreateurId = creatorId,
            TacheFiltre = new TacheFiltre
            {
                InclureSupprime = true
            }
        };

        var result = await _service.FilterLiensTachesAsync(filtre);

        result.Should().HaveCount(1);
        var lien = result.Single();
        lien.Id.Should().Be(id1);
        lien.Tache.Should().NotBeNull();
        lien.Tache!.Id.Should().Be(id1);
        lien.Tache.Titre.Should().Be("test");

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Count() == 1 && ids.Contains(id1)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_When_Filtre_Null_Should_Return_All_Liens_With_Taches()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
            {
                Id = id2,
                EstSupprime = true,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                ids.Select(id => new Tache
                {
                    Id = id,
                    Statut = default,
                    Titre = "titre"
                }).ToList());

        var result = await _service.FilterLiensTachesAsync(null);

        result.Should().HaveCount(2);
        result.Any(x => x.Id == id1 && x.Tache != null).Should().BeTrue();
        result.Any(x => x.Id == id2 && x.Tache != null).Should().BeTrue();

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Count() == 2),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_Should_Apply_TacheFiltre_And_Exclude_SoftDeleted_When_InclureSupprime_False()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
            {
                Id = id2,
                EstSupprime = true,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        var statut = default(TacheStatut);
        var criticite = default(TacheCriticite);
        var type = default(TacheType);
        var categorie = default(TacheCategorie);
        var personneAffecteeId = Guid.NewGuid();
        var pubDate = DateTimeOffset.UtcNow.Date;

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tache>
            {
                new()
                {
                    Id = id1,
                    Statut = statut,
                    Criticite = criticite,
                    Type = type,
                    Categorie = categorie,
                    PersonneAffecteeId = personneAffecteeId,
                    PublicationDate = pubDate,
                    Titre = "abc Match"
                },
                new()
                {
                    Id = id2,
                    Statut = statut,
                    Criticite = criticite,
                    Type = type,
                    Categorie = categorie,
                    PersonneAffecteeId = personneAffecteeId,
                    PublicationDate = pubDate,
                    Titre = "nope"
                }
            });

        var filtre = new LienTacheFiltre
        {
            TacheFiltre = new TacheFiltre
            {
                InclureSupprime = false,
                Statut = statut,
                Criticite = criticite,
                Type = type,
                Categorie = categorie,
                PersonneAffecteeId = personneAffecteeId,
                PublicationDate = pubDate,
                Titre = "abc"
            }
        };

        var result = await _service.FilterLiensTachesAsync(filtre);

        result.Should().HaveCount(1);
        var lien = result[0];
        lien.Id.Should().Be(id1);
        lien.Tache.Should().NotBeNull();
        lien.Tache!.Statut.Should().Be(statut);
        lien.Tache.Titre.Should().Contain("abc");

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_With_TacheFiltre_When_No_Tache_Matches_Should_Return_Empty()
    {
        var id = Guid.NewGuid();

        _efContext.LiensTaches.Add(
            new LienTacheEntity
            {
                Id = id,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tache>
            {
                new()
                {
                    Id = id,
                    Statut = default,
                    Titre = "titre"
                }
            });

        var filtre = new LienTacheFiltre
        {
            TacheFiltre = new TacheFiltre
            {
                InclureSupprime = false,
                Statut = (TacheStatut)1 // valeur différente du default
            }
        };

        var result = await _service.FilterLiensTachesAsync(filtre);

        result.Should().BeEmpty();

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Single() == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_When_TachesService_Returns_Subset_Should_Leave_Liens_With_Null_Tache_If_No_TacheFiltre()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
            {
                Id = id2,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tache>
            {
                new()
                {
                    Id = id1,
                    Statut = default,
                    Titre = "titre"
                }
                // pas de tâche pour id2
            });

        var result = await _service.FilterLiensTachesAsync(new LienTacheFiltre());

        result.Should().HaveCount(2);
        var lien1 = result.Single(x => x.Id == id1);
        var lien2 = result.Single(x => x.Id == id2);

        lien1.Tache.Should().NotBeNull();
        lien1.Tache!.Id.Should().Be(id1);

        lien2.Tache.Should().BeNull();

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Count() == 2),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_With_DateFilters_On_Lien_Should_Filter_On_SuppressionDate()
    {
        var suppressionDate = new DateTime(2024, 1, 15);

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                EstSupprime = false,
                SuppressionDate = suppressionDate,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
            {
                Id = id2,
                EstSupprime = false,
                SuppressionDate = suppressionDate.AddDays(1),
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            });
        await _efContext.SaveChangesAsync();

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<Guid> ids, CancellationToken _) =>
                ids.Select(id => new Tache { Id = id, Statut = default, Titre = "titre"
                }).ToList());

        var filtre = new LienTacheFiltre
        {
            TacheFiltre = new TacheFiltre
            {
                InclureSupprime = true,
                SuppressionDate = suppressionDate
            }
        };

        var result = await _service.FilterLiensTachesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id1);

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FilterLiensTaches_With_Publication_And_Affectation_Interval_Should_Filter_On_Tache_Dates()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();

        _efContext.LiensTaches.AddRange(
            new LienTacheEntity
            {
                Id = id1,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
            {
                Id = id2,
                EstSupprime = false,
                CreationDate = DateTime.Now,
                ModificationDate = DateTime.Now,
                CreationUserId = Guid.NewGuid(),
                ModificationUserId = Guid.NewGuid()
            },
            new LienTacheEntity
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

        _tachesServiceMock
            .Setup(s => s.ListTachesByApplicationIdsAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tache>
            {
                new() { Id = id1, PublicationDate = pub1, AffectationDate = pub1, Statut = default, Titre = "titre" },
                new() { Id = id2, PublicationDate = pub2, AffectationDate = pub2, Statut = default, Titre = "titre" },
                new() { Id = id3, PublicationDate = pub3, AffectationDate = pub3, Statut = default, Titre = "titre" }
            });

        var from = new DateTime(2024, 2, 11);
        var to = new DateTime(2024, 2, 18);

        var filtre = new LienTacheFiltre
        {
            TacheFiltre = new TacheFiltre
            {
                InclureSupprime = true,
                IntervalleDateDebut = from,
                IntervalleDateFin = to
            }
        };

        var result = await _service.FilterLiensTachesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id2);
        result[0].Tache.Should().NotBeNull();
        result[0].Tache!.PublicationDate!.Value.Date.Should().Be(pub2.Date);

        _tachesServiceMock.Verify(
            s => s.ListTachesByApplicationIdsAsync(
                It.Is<IEnumerable<Guid>>(ids => ids.Contains(id1) && ids.Contains(id2) && ids.Contains(id3)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

/// <summary>
/// DbContext EF Core SQLite in-memory minimal pour les tests de LiensTachesService.
/// Il ne connaît QUE LienTacheEntity.
/// </summary>
internal class TachesModuleTestDbContext : DbContext
{
    public TachesModuleTestDbContext(DbContextOptions<TachesModuleTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<LienTacheEntity> LiensTaches => Set<LienTacheEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LienTacheEntity>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
        });
    }
}
