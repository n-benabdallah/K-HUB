using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Mappings;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;


namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class CreerNoteCommandHandlerTests
{
    private Mock<INotesService> _notesServiceMock;
    private Mock<ILiensNotesService> _liensNotesServiceMock;
    private Mock<ILiensTachesService> _liensTachesServiceMock;
    private Mock<IHokenDbContext> _dbContextMock;
    private IMapper _mapper;
    private IMediator _mediator;

    [SetUp]
    public void Setup()
    {
        // === Mocks des services ===
        _notesServiceMock = new Mock<INotesService>();
        _liensNotesServiceMock = new Mock<ILiensNotesService>();
        _liensTachesServiceMock = new Mock<ILiensTachesService>();
        _dbContextMock = new Mock<IHokenDbContext>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // === LoggerFactory requis pour Mediator et AutoMapper 15 ===
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        // === AutoMapper configuration (nouveau constructeur avec ILoggerFactory) ===
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(CreerNoteCommand).Assembly);
            cfg.AddMaps(typeof(NoteProfile).Assembly);
        }, loggerFactory);

        _mapper = config.CreateMapper();

        // === Configuration DI ===
        var services = new ServiceCollection();

        services.AddSingleton(_mapper);
        services.AddSingleton(loggerFactory);

        services.AddSingleton(_notesServiceMock.Object);
        services.AddSingleton(_liensNotesServiceMock.Object);
        services.AddSingleton(_liensTachesServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);

        // Ajouter tous les handlers de l'assembly
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreerNoteCommand).Assembly));

        var provider = services.BuildServiceProvider();

        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task CreerNoteCommand_Should_Create_Note()
    {
        // ARRANGE
        var command = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.General,
            Commentaire = "Test note",
            CoucheMetier = LienNoteCoucheMetier.Tache,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes
        };

        Guid fakeLienId = Guid.NewGuid();
        Guid fakeNoteModuleId = Guid.NewGuid();

        _liensTachesServiceMock
            .Setup(x => x.GetLienTacheByIdAsync(command.CoucheMetierId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienTache { EstSupprime = false });

        _liensNotesServiceMock
            .Setup(x => x.CreateLienNoteAsync(It.IsAny<LienNote>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienNote { Id = fakeLienId });

        _notesServiceMock
            .Setup(x => x.CreateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Note { Id = fakeLienId, ModuleId = fakeNoteModuleId });

        // ACT
        var result = await _mediator.Send(command);

        // ASSERT
        result.Should().NotBeNull();
        result.Id.Should().Be(fakeLienId);
        result.ModuleId.Should().Be(fakeNoteModuleId);

        _notesServiceMock.Verify(
            x => x.CreateNoteAsync(It.IsAny<Note>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _liensNotesServiceMock.Verify(
            x => x.UpdateLienNoteAsync(It.Is<LienNote>(l => l.Id == fakeLienId), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}