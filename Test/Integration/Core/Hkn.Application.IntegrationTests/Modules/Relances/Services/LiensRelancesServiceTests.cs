using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Mappings;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Application.Modules.Relances.Services;
using Hkn.Domain.Application.LienRelances.Entities;
using Hkn.Domain.Application.LienRelances.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hkn.Application.IntegrationTests.Modules.Relances.Services;

[TestFixture]
public class LiensRelancesServiceTests
{
    private RelancesModuleTestDbContext _efContext = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IRelancesService> _relancesServiceMock = null!;
    private IMapper _mapper = null!;
    private LiensRelancesService _service = null!;
    private SqliteConnection _connection = null!;

    [SetUp]
    public void SetUp()
    {
        // SQLite in-memory : la DB existe tant que la connexion reste ouverte
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<RelancesModuleTestDbContext>()
            .UseSqlite(_connection)
            .Options;

        _efContext = new RelancesModuleTestDbContext(options);

        // Crée le schéma SQLite basé sur le modèle EF
        _efContext.Database.EnsureCreated();

        // Active les FK (bonne pratique standard)
        _efContext.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        _contextMock = new Mock<IHokenDbContext>(MockBehavior.Strict);
        _contextMock
            .Setup(x => x.LiensRelances)
            .Returns(_efContext.LiensRelances);

        // Par sécurité si un jour le service appelle SaveChangesAsync
        _contextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => _efContext.SaveChangesAsync(ct));

        var loggerFactory = LoggerFactory.Create(builder => { });

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<LienRelanceProfile>();
            cfg.AddProfile<RelanceProfile>(); // pour les maps Relance <-> CreerRelanceCommand
        }, loggerFactory);

        mapperConfig.AssertConfigurationIsValid();
        _mapper = mapperConfig.CreateMapper();

        _relancesServiceMock = new Mock<IRelancesService>(MockBehavior.Strict);

        _service = new LiensRelancesService(
            Mock.Of<ILogger<LiensRelancesService>>(),
            _contextMock.Object,
            _mapper,
            _relancesServiceMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _efContext.Dispose();
        _connection.Dispose();
    }

    // Helper pour créer une entité complète (tous les required initialisés)
    private static LienRelanceEntity CreateLienRelanceEntity(
        Guid? id = null,
        Guid? moduleId = null,
        LienRelanceCoucheMetierEnum coucheMetier = LienRelanceCoucheMetierEnum.Dossier,
        Guid? coucheMetierId = null,
        bool estSupprime = false,
        Guid? suppressionToken = null,
        DateTimeOffset? creation = null,
        DateTimeOffset? modification = null,
        DateTimeOffset? suppressionDate = null)
    {
        var now = DateTimeOffset.UtcNow;

        return new LienRelanceEntity
        {
            Id = id ?? Guid.NewGuid(),
            ModuleId = moduleId ?? Guid.NewGuid(),
            Module = LienRelanceModuleEnum.ModuleRelances,
            CoucheMetier = coucheMetier,
            CoucheMetierId = coucheMetierId ?? Guid.NewGuid(),
            CreationDate = creation ?? now,
            ModificationDate = modification ?? now,
            SuppressionDate = suppressionDate,
            EstSupprime = estSupprime,
            SuppressionToken = suppressionToken,
            CreationUserId = Guid.NewGuid(),
            ModificationUserId = Guid.NewGuid(),
            SuppressionUserId = null
        };
    }

    // --------------------------------------------------------------------
    // CreateLienRelanceAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task CreateLienRelance_Should_Insert_And_Return_Mapped_Lien()
    {
        var lien = new LienRelance
        {
            ModuleId = Guid.NewGuid(),
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        var result = await _service.CreateLienRelanceAsync(lien);

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.ModuleId.Should().Be(lien.ModuleId);
        result.CoucheMetier.Should().Be(lien.CoucheMetier);
        result.CoucheMetierId.Should().Be(lien.CoucheMetierId);

        var entity = await _efContext.LiensRelances.FindAsync(result.Id);
        entity.Should().NotBeNull();
        entity!.ModuleId.Should().Be(lien.ModuleId);
        entity.CoucheMetier.Should().Be((LienRelanceCoucheMetierEnum)lien.CoucheMetier);
        entity.CoucheMetierId.Should().Be(lien.CoucheMetierId);
    }

    // --------------------------------------------------------------------
    // UpdateLienRelanceAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task UpdateLienRelance_Should_Update_Existing_Entity()
    {
        var id = Guid.NewGuid();

        var entity = CreateLienRelanceEntity(
            id: id,
            coucheMetierId: Guid.NewGuid(),
            estSupprime: false
        );

        _efContext.LiensRelances.Add(entity);
        await _efContext.SaveChangesAsync();

        var updated = new LienRelance
        {
            Id = id,
            ModuleId = entity.ModuleId,
            Module = LienRelanceModule.ModuleRelances,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid()
        };

        var result = await _service.UpdateLienRelanceAsync(updated);

        result.Id.Should().Be(id);
        result.CoucheMetier.Should().Be(LienRelanceCoucheMetier.Dossier);
        result.CoucheMetierId.Should().Be(updated.CoucheMetierId);

        var reloaded = await _efContext.LiensRelances.FindAsync(id);
        reloaded.Should().NotBeNull();
        reloaded!.CoucheMetier.Should().Be(LienRelanceCoucheMetierEnum.Dossier);
        reloaded.CoucheMetierId.Should().Be(updated.CoucheMetierId);
    }

    [Test]
    public async Task UpdateLienRelance_When_Not_Found_Should_Wrap_ArgumentException()
    {
        var lien = new LienRelance
        {
            Id = Guid.NewGuid()
        };

        Func<Task> act = async () => await _service.UpdateLienRelanceAsync(lien);

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la mise à jour du lien de relance.");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // GetLienRelanceByIdAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLienRelanceById_Should_Return_Mapped_Lien()
    {
        var id = Guid.NewGuid();
        var entity = CreateLienRelanceEntity(id: id);

        _efContext.LiensRelances.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.GetLienRelanceByIdAsync(id);

        result.Id.Should().Be(id);
        result.ModuleId.Should().Be(entity.ModuleId);
        result.CoucheMetier.Should().Be((LienRelanceCoucheMetier)entity.CoucheMetier);
        result.CoucheMetierId.Should().Be(entity.CoucheMetierId);
    }

    [Test]
    public async Task GetLienRelanceById_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () => await _service.GetLienRelanceByIdAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la récupération du lien de relance.");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // GetLienRelanceByExterneIdAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task GetLienRelanceByExterneId_Should_Find_By_ModuleId_And_Map()
    {
        var moduleId = Guid.NewGuid();
        var entity = CreateLienRelanceEntity(moduleId: moduleId);

        _efContext.LiensRelances.Add(entity);
        await _efContext.SaveChangesAsync();

        var result = await _service.GetLienRelanceByExterneIdAsync(moduleId);

        result.Id.Should().Be(entity.Id);
        result.ModuleId.Should().Be(moduleId);
        result.CoucheMetier.Should().Be((LienRelanceCoucheMetier)entity.CoucheMetier);
        result.CoucheMetierId.Should().Be(entity.CoucheMetierId);
    }

    [Test]
    public async Task GetLienRelanceByExterneId_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () => await _service.GetLienRelanceByExterneIdAsync(Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la récupération du lien de relance.");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    // --------------------------------------------------------------------
    // DeleteLienRelanceAsync
    // --------------------------------------------------------------------

    [Test]
    public async Task DeleteLienRelance_Should_Set_SuppressionToken_And_Mark_Deleted()
    {
        var id = Guid.NewGuid();
        var entity = CreateLienRelanceEntity(id: id, estSupprime: false);

        _efContext.LiensRelances.Add(entity);
        await _efContext.SaveChangesAsync();

        var token = Guid.NewGuid();

        var result = await _service.DeleteLienRelanceAsync(id, token);

        result.Id.Should().Be(id);
        result.SuppressionToken.Should().Be(token);

        var tracked = _efContext.ChangeTracker.Entries<LienRelanceEntity>().Single();
        tracked.State.Should().Be(EntityState.Deleted);
        tracked.Entity.SuppressionToken.Should().Be(token);
    }

    [Test]
    public async Task DeleteLienRelance_When_Not_Found_Should_Wrap_ArgumentException()
    {
        Func<Task> act = async () =>
            await _service.DeleteLienRelanceAsync(Guid.NewGuid(), Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la suppression du lien de la relance.");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("n'existe pas");
    }

    [Test]
    public async Task DeleteLienRelance_When_Already_Deleted_Should_Wrap_ArgumentException()
    {
        var id = Guid.NewGuid();
        var entity = CreateLienRelanceEntity(id: id, estSupprime: true);

        _efContext.LiensRelances.Add(entity);
        await _efContext.SaveChangesAsync();

        Func<Task> act = async () =>
            await _service.DeleteLienRelanceAsync(id, Guid.NewGuid());

        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("Erreur lors de la suppression du lien de la relance.");
        ex.Which.InnerException.Should().BeOfType<ArgumentException>();
        ex.Which.InnerException!.Message.Should().Contain("déjà été supprimée");
    }

    // --------------------------------------------------------------------
    // FilterLiensRelancesAsync : filtres sur Lien + jointure avec Relances
    // --------------------------------------------------------------------

    [Test]
    public async Task FilterLiensRelances_Should_Filter_On_Lien_Fields_And_Attach_Relances()
    {
        var cmId = Guid.NewGuid();
        var token = Guid.NewGuid();

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(
            id: id1,
            coucheMetierId: cmId,
            estSupprime: false,
            suppressionToken: token);
        var e2 = CreateLienRelanceEntity(
            id: id2,
            coucheMetierId: Guid.NewGuid(),
            estSupprime: false,
            suppressionToken: Guid.NewGuid());

        _efContext.LiensRelances.AddRange(e1, e2);
        await _efContext.SaveChangesAsync();

        var relances = _efContext.LiensRelances
            .Select(l => new Relance
            {
                Id = l.Id,
                ModuleId = Guid.NewGuid(),
                Statut = RelanceStatut.Prevu,
                Type = RelanceType.Paiement,
                Frequence = RelanceFrequence.Quotidien,
                Methode = RelanceMethode.Mail
            })
            .ToList();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .Returns((IEnumerable<Guid> ids, CancellationToken _) =>
                Task.FromResult(
                    relances.Where(r => ids.Contains(r.Id)).ToList()
                ));

        var filtre = new LienRelanceFiltre
        {
            SuppressionToken = token,
            CoucheMetierId = cmId,
            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            RelanceFiltre = null
        };

        var result = await _service.FilterLiensRelancesAsync(filtre);

        result.Should().HaveCount(1);
        var lien = result.Single();
        lien.Id.Should().Be(id1);
        lien.CoucheMetier.Should().Be(LienRelanceCoucheMetier.Dossier);
        lien.CoucheMetierId.Should().Be(cmId);
        lien.SuppressionToken.Should().Be(token);
        lien.Relance.Should().NotBeNull();
        lien.Relance!.Id.Should().Be(id1);
    }

    [Test]
    public async Task FilterLiensRelances_When_Filtre_Null_Should_Return_All_Liens_With_Relances()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(id: id1, estSupprime: false);
        var e2 = CreateLienRelanceEntity(id: id2, estSupprime: true);

        _efContext.LiensRelances.AddRange(e1, e2);
        await _efContext.SaveChangesAsync();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .Returns((IEnumerable<Guid> ids, CancellationToken _) =>
                Task.FromResult(
                    ids.Select(id => new Relance
                    {
                        Id = id,
                        Statut = RelanceStatut.Prevu
                    }).ToList()
                ));

        var result = await _service.FilterLiensRelancesAsync(null);

        result.Should().HaveCount(2);
        result.Any(x => x.Id == id1 && x.Relance != null).Should().BeTrue();
        result.Any(x => x.Id == id2 && x.Relance != null).Should().BeTrue();
    }

    [Test]
    public async Task FilterLiensRelances_Should_Apply_RelanceFiltre_And_Exclude_SoftDeleted_When_InclureSupprime_False()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(id: id1, estSupprime: false);
        var e2 = CreateLienRelanceEntity(id: id2, estSupprime: true);

        _efContext.LiensRelances.AddRange(e1, e2);
        await _efContext.SaveChangesAsync();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Relance>
            {
                new()
                {
                    Id = id1,
                    Statut = RelanceStatut.Prevu,
                    Type = RelanceType.Paiement,
                    Frequence = RelanceFrequence.Quotidien,
                    Methode = RelanceMethode.Mail
                },
                new()
                {
                    Id = id2,
                    Statut = RelanceStatut.EnCours,
                    Type = RelanceType.Personnalisee,
                    Frequence = RelanceFrequence.Mensuel,
                    Methode = RelanceMethode.SMS
                }
            });

        var filtre = new LienRelanceFiltre
        {
            RelanceFiltre = new RelanceFiltre
            {
                InclureSupprime = false,
                Statut = RelanceStatut.Prevu,
                Type = RelanceType.Paiement,
                Frequence = RelanceFrequence.Quotidien,
                Methode = RelanceMethode.Mail
            }
        };

        var result = await _service.FilterLiensRelancesAsync(filtre);

        result.Should().HaveCount(1);
        var lien = result[0];
        lien.Id.Should().Be(id1);
        lien.Relance.Should().NotBeNull();
        lien.Relance!.Statut.Should().Be(RelanceStatut.Prevu);
        lien.Relance.Type.Should().Be(RelanceType.Paiement);
        lien.Relance.Frequence.Should().Be(RelanceFrequence.Quotidien);
        lien.Relance.Methode.Should().Be(RelanceMethode.Mail);
    }

    [Test]
    public async Task FilterLiensRelances_With_RelanceFiltre_When_No_Relance_Matches_Should_Return_Empty()
    {
        var id = Guid.NewGuid();

        var e = CreateLienRelanceEntity(id: id, estSupprime: false);
        _efContext.LiensRelances.Add(e);
        await _efContext.SaveChangesAsync();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Relance>
            {
                new()
                {
                    Id = id,
                    Statut = RelanceStatut.EnCours,
                    Type = RelanceType.Personnalisee
                }
            });

        var filtre = new LienRelanceFiltre
        {
            RelanceFiltre = new RelanceFiltre
            {
                InclureSupprime = false,
                Statut = RelanceStatut.Prevu
            }
        };

        var result = await _service.FilterLiensRelancesAsync(filtre);

        result.Should().BeEmpty();
    }

    [Test]
    public async Task FilterLiensRelances_When_RelancesService_Returns_Subset_Should_Keep_Liens_With_Null_Relance_If_No_RelanceFiltre()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(id: id1);
        var e2 = CreateLienRelanceEntity(id: id2);

        _efContext.LiensRelances.AddRange(e1, e2);
        await _efContext.SaveChangesAsync();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Relance>
            {
                new()
                {
                    Id = id1,
                    Statut = RelanceStatut.Prevu
                }
                // aucune relance pour id2
            });

        var result = await _service.FilterLiensRelancesAsync(new LienRelanceFiltre());

        result.Should().HaveCount(2);

        var lien1 = result.Single(x => x.Id == id1);
        var lien2 = result.Single(x => x.Id == id2);

        lien1.Relance.Should().NotBeNull();
        lien1.Relance!.Id.Should().Be(id1);

        lien2.Relance.Should().BeNull();
    }

    [Test]
    public async Task FilterLiensRelances_With_DateFilters_On_Lien_Should_Filter_On_Creation_Modification_Suppression()
    {
        var creationDate = new DateTimeOffset(2024, 1, 10, 0, 0, 0, TimeSpan.Zero);
        var modificationDate = creationDate;
        var suppressionDate = new DateTimeOffset(2024, 1, 15, 0, 0, 0, TimeSpan.Zero);

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(
            id: id1,
            creation: creationDate,
            modification: modificationDate,
            suppressionDate: null);
        var e2 = CreateLienRelanceEntity(
            id: id2,
            creation: creationDate.AddDays(1),
            modification: modificationDate,
            suppressionDate: null);
        var e3 = CreateLienRelanceEntity(
            id: id3,
            creation: creationDate,
            modification: modificationDate,
            suppressionDate: suppressionDate);

        _efContext.LiensRelances.AddRange(e1, e2, e3);
        await _efContext.SaveChangesAsync();

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .Returns((IEnumerable<Guid> ids, CancellationToken _) =>
                Task.FromResult(
                    ids.Select(id => new Relance
                    {
                        Id = id,
                        Statut = RelanceStatut.Prevu
                    }).ToList()
                ));

        var filtre = new LienRelanceFiltre
        {
            RelanceFiltre = new RelanceFiltre
            {
                InclureSupprime = true,
                CreationDate = creationDate,
                ModificationDate = modificationDate,
                SuppressionDate = suppressionDate
            }
        };

        var result = await _service.FilterLiensRelancesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id3);
    }

    [Test]
    public async Task FilterLiensRelances_With_DebutDate_And_FinDate_Should_Filter_On_Relance_Dates()
    {
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var id3 = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(id: id1);
        var e2 = CreateLienRelanceEntity(id: id2);
        var e3 = CreateLienRelanceEntity(id: id3);

        _efContext.LiensRelances.AddRange(e1, e2, e3);
        await _efContext.SaveChangesAsync();

        var debut1 = new DateTimeOffset(2024, 2, 10, 0, 0, 0, TimeSpan.Zero);
        var debut2 = new DateTimeOffset(2024, 2, 15, 0, 0, 0, TimeSpan.Zero);
        var debut3 = new DateTimeOffset(2024, 2, 20, 0, 0, 0, TimeSpan.Zero);

        var fin1 = new DateTimeOffset(2024, 3, 10, 0, 0, 0, TimeSpan.Zero);
        var fin2 = new DateTimeOffset(2024, 3, 15, 0, 0, 0, TimeSpan.Zero);
        var fin3 = new DateTimeOffset(2024, 3, 20, 0, 0, 0, TimeSpan.Zero);

        _relancesServiceMock
            .Setup(s => s.ListRelancesIdAsync(
                It.IsAny<IEnumerable<Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Relance>
            {
                new() { Id = id1, DebutDate = debut1, FinDate = fin1, Statut = RelanceStatut.Prevu },
                new() { Id = id2, DebutDate = debut2, FinDate = fin2, Statut = RelanceStatut.Prevu },
                new() { Id = id3, DebutDate = debut3, FinDate = fin3, Statut = RelanceStatut.Prevu }
            });

        var filtre = new LienRelanceFiltre
        {
            RelanceFiltre = new RelanceFiltre
            {
                InclureSupprime = true,
                DebutDate = debut2,
                FinDate = fin2
            }
        };

        var result = await _service.FilterLiensRelancesAsync(filtre);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(id2);
        result[0].Relance.Should().NotBeNull();
        result[0].Relance!.DebutDate.Date.Should().Be(debut2.Date);
        result[0].Relance.FinDate.Date.Should().Be(fin2.Date);
    }

    // --------------------------------------------------------------------
    // GetLiensRelancesByCoucheMetier
    // --------------------------------------------------------------------

    [Test]
    public void GetLiensRelancesByCoucheMetier_Should_Return_Filtered_Liens()
    {
        var cmId = Guid.NewGuid();
        var otherId = Guid.NewGuid();

        var e1 = CreateLienRelanceEntity(coucheMetierId: cmId, coucheMetier: LienRelanceCoucheMetierEnum.Dossier);
        var e2 = CreateLienRelanceEntity(coucheMetierId: otherId, coucheMetier: LienRelanceCoucheMetierEnum.Dossier);

        _efContext.LiensRelances.AddRange(e1, e2);
        _efContext.SaveChanges();

        var result = _service.GetLiensRelancesByCoucheMetier(
            cmId,
            LienRelanceCoucheMetier.Dossier,
            CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(e1.Id);
        result[0].CoucheMetier.Should().Be(LienRelanceCoucheMetier.Dossier);
    }

    [Test]
    public void GetLiensRelancesByCoucheMetier_When_No_Lien_Should_Return_Empty()
    {
        var cmId = Guid.NewGuid();

        var result = _service.GetLiensRelancesByCoucheMetier(
            cmId,
            LienRelanceCoucheMetier.Dossier,
            CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // --------------------------------------------------------------------
    // FiltrerLiensAvecRelances : test unitaire ciblé
    // --------------------------------------------------------------------

    [Test]
    public void FiltrerLiensAvecRelances_Should_Apply_InclureSupprime_And_CreationDate_Filters()
    {
        var dateCible = new DateTimeOffset(2024, 01, 01, 0, 0, 0, TimeSpan.Zero);

        var liens = new List<LienRelance>
        {
            new()
            {
                Id = Guid.NewGuid(),
                EstSupprime = false,
                CreationDate = dateCible,
                ModificationDate = dateCible
            },
            new()
            {
                Id = Guid.NewGuid(),
                EstSupprime = true,
                CreationDate = dateCible,
                ModificationDate = dateCible
            },
            new()
            {
                Id = Guid.NewGuid(),
                EstSupprime = false,
                CreationDate = dateCible.AddDays(1),
                ModificationDate = dateCible.AddDays(1)
            }
        };

        var filtreRelance = new RelanceFiltre
        {
            InclureSupprime = false,
            CreationDate = dateCible
        };

        var result = _service.FiltrerLiensAvecRelances(liens, filtreRelance, CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].EstSupprime.Should().BeFalse();
        result[0].CreationDate.Date.Should().Be(dateCible.Date);
    }
}

/// <summary>
/// DbContext EF Core SQLite in-memory minimal pour les tests de LiensRelancesService.
/// Il ne connaît QUE LienRelanceEntity.
/// </summary>
internal class RelancesModuleTestDbContext : DbContext
{
    public RelancesModuleTestDbContext(DbContextOptions<RelancesModuleTestDbContext> options)
        : base(options)
    {
    }

    public DbSet<LienRelanceEntity> LiensRelances => Set<LienRelanceEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LienRelanceEntity>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();
        });
    }
}