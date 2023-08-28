using Bogus;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Modules.Notes.Enums;
using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Modules.Taches.Enums;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Core.UnitTests.Common.Fixtures;

public class DatabaseFixture : IDisposable
{
    public HokenDbContext Context { get; private init; }

    public DatabaseFixture()
    {
        Context = CreateDatabase();
    }

    private HokenDbContext CreateDatabase()
    {
        DbContextOptions<HokenDbContext> options = new DbContextOptionsBuilder<HokenDbContext>()
        .UseInMemoryDatabase("tests")
        .Options;

        HokenDbContext context = new HokenDbContext(options);

        if (context.Database.EnsureCreated())
        {
            CreateNotes(context);
            CreateTaches(context);
            CreateProcedures(context);

            return context;
        }

        throw new NotImplementedException();
    }

    void CreateNotes(HokenDbContext context)
    {
        // Prepare
        List<NoteEntity> notes = new Faker<NoteEntity>()
            .RuleFor(x => x.Id, f => Guid.NewGuid())
            .RuleFor(x => x.Statut, f => f.PickRandom<NoteStatutEnum>())
            .RuleFor(x => x.Visibilite, f => f.PickRandom<NoteVisibiliteEnum>())
            .RuleFor(x => x.Related, f => Guid.NewGuid())
            .RuleFor(x => x.Commentaire, f => f.Lorem.Paragraphs(f.Random.Number(4)))
            .RuleFor(x => x.CreationDate, f => f.Date.PastOffset())
            .GenerateBetween(150, 500);

        context.AddRange(notes);
        context.SaveChanges();
    }

    void CreateTaches(HokenDbContext context)
    {
        // Prepare
        List<TacheEntity> taches = new Faker<TacheEntity>()
            .RuleFor(x => x.Id, f => Guid.NewGuid())
            .RuleFor(x => x.Statut, f => f.PickRandom<TacheStatutEnum>())
            .RuleFor(x => x.Related, f => Guid.NewGuid())
            .RuleFor(x => x.Titre, f => f.Lorem.Lines(1))
            .RuleFor(x => x.Description, f => f.Lorem.Paragraphs(f.Random.Number(4)))
            .RuleFor(x => x.CreationDate, f => f.Date.PastOffset())
            .GenerateBetween(150, 500);

        context.AddRange(taches);
        context.SaveChanges();
    }

    void CreateProcedures(HokenDbContext context)
    {
        // Prepare
        List<ProcedureEntity> procedures = new Faker<ProcedureEntity>()
            .RuleFor(x => x.Id, f => Guid.NewGuid())
            .RuleFor(x => x.RelatedTacheType, f => f.PickRandom<TacheTypeEnum>())
            .RuleFor(x => x.Titre, f => f.Lorem.Lines(1))
            .RuleFor(x => x.Synopsis, f => f.Lorem.Lines(f.Random.Number(12)))
            .RuleFor(x => x.Corpus, f => f.Lorem.Paragraphs(f.Random.Number(12)))
            .RuleFor(x => x.CreationDate, f => f.Date.PastOffset())
            .GenerateBetween(150, 500);

        context.AddRange(procedures);
        _ = context.SaveChanges();
    }

    public void Dispose() => Context.Dispose();
}
