using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Infrastructure.SqlServer;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FluentAssertions;

namespace Hkn.FunctionalTests.Core;
[TestFixture]
public class TestSetUp
{
    private static ITestDatabase _database;
    private static CustomWebApplicationFactory _factory = null!;
    private static IServiceScopeFactory _scopeFactory = null!;

    [OneTimeSetUp]
    public static async Task RunBeforeAnyTests()
    {
        _database = await TestDatabaseFactory.CreateAsync();

        _factory = new CustomWebApplicationFactory(_database.GetConnection());

        _scopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
    }

    public static async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        using IServiceScope scope = _scopeFactory.CreateScope();

        ISender mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        return await mediator.Send(request);
    }

    public static async Task SendAsync(IBaseRequest request)
    {
        using IServiceScope scope = _scopeFactory.CreateScope();

        ISender mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        _ = await mediator.Send(request);
    }

    public static async Task ResetState()
    {
        try
        {
            await _database.ResetAsync();
        }
        catch (Exception)
        {
        }
    }

    public static async Task<TEntity?> FindAsync<TEntity>(params object[] keyValues)
        where TEntity : class
    {
        using IServiceScope scope = _scopeFactory.CreateScope();

        HokenDbContext context = scope.ServiceProvider.GetRequiredService<HokenDbContext>();

        return await context.FindAsync<TEntity>(keyValues);
    }

    public static async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        using IServiceScope scope = _scopeFactory.CreateScope();

        HokenDbContext context = scope.ServiceProvider.GetRequiredService<HokenDbContext>();

        _ = context.Add(entity);

        _ = await context.SaveChangesAsync();
    }

    public static async Task<int> CountAsync<TEntity>() where TEntity : class
    {
        using IServiceScope scope = _scopeFactory.CreateScope();

        HokenDbContext context = scope.ServiceProvider.GetRequiredService<HokenDbContext>();

        return await context.Set<TEntity>().CountAsync();
    }

    [OneTimeTearDown]
    public async Task RunAfterAnyTests()
    {
        await _database.DisposeAsync();
        await _factory.DisposeAsync();
    }

    [Test]
    public async Task Should_CreerNote()
    {
        CreerNoteCommand command = new CreerNoteCommand
        {
            Statut = NoteStatut.Brouillon,
            Criticite = NoteCriticite.Normal,
            Visibilite = NoteVisibilite.Interne,
            Commentaire = "Commentaire pour le test",
            CoucheMetier = LienNoteCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienNoteModule.ModuleNotes
        };

        Note note = await SendAsync(command);

        LienNote result = await SendAsync(new RecupererNoteParIdQuery() { Id = note.Id });

        _ = result.Should().NotBeNull();
        _ = result.Id.Should().Be(note.Id);
        _ = result.Note.Should().NotBeNull();
        _ = result.Note!.Statut.Should().Be(command.Statut);
        _ = result.Note.Visibilite.Should().Be(command.Visibilite);
        _ = result.Note.Criticite.Should().Be(command.Criticite);
        _ = result.Note.Commentaire.Should().Be(command.Commentaire);
        _ = result.CoucheMetier.Should().Be(command.CoucheMetier);
        _ = result.CoucheMetierId.Should().Be(command.CoucheMetierId);
        _ = result.Module.Should().Be(command.Module);
        _ = result.CreationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
        _ = result.ModificationDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    }
}
