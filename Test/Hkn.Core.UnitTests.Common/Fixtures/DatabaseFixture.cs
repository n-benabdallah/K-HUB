using Bogus;
using Hkn.Domain.Enums;
using Hkn.Domain.Enums.Taches;
using Hkn.Domain.Notes;
using Hkn.Domain.Taches;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Core.UnitTests.Common.Fixtures
{
    public class DatabaseFixture : IDisposable
    {
        public HokenDbContext Context { get; private init; }

        public DatabaseFixture()
        {
            Context = CreateDatabase();
        }

        private HokenDbContext CreateDatabase()
        {
            var options = new DbContextOptionsBuilder<HokenDbContext>()
            .UseInMemoryDatabase("tests")
            .Options;

            var context = new HokenDbContext(options);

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
            var notes = new Faker<NoteEntity>()
                .RuleFor(x => x.Id, f => Guid.NewGuid())
                .RuleFor(x => x.Statut, f => f.PickRandom<StatusEnum>())
                .RuleFor(x => x.AccessLevel, f => f.PickRandom<AccessLevelEnum>())
                .RuleFor(x => x.Related, f => Guid.NewGuid())
                .RuleFor(x => x.Category, f => "Test category")
                .RuleFor(x => x.Text, f => f.Lorem.Paragraphs(f.Random.Number(4)))
                .RuleFor(x => x.CreatedById, f => Guid.NewGuid())
                .RuleFor(x => x.CreatedBy, f => new Domain.Users.UserEntity
                {
                    Email = f.Person.Email,
                    Prenom = f.Person.FirstName,
                    Nom = f.Person.LastName,
                })
                .RuleFor(x => x.CreatedAt, f => f.Date.PastOffset())
                .GenerateBetween(150, 500);

            context.AddRange(notes);
            context.SaveChanges();
        }

        void CreateTaches(HokenDbContext context)
        {
            // Prepare
            var taches = new Faker<TacheEntity>()
                .RuleFor(x => x.Id, f => Guid.NewGuid())
                .RuleFor(x => x.Statut, f => f.PickRandom<StatusEnum>())
                .RuleFor(x => x.Related, f => Guid.NewGuid())
                .RuleFor(x => x.Titre, f => f.Lorem.Lines(1))
                .RuleFor(x => x.Description, f => f.Lorem.Paragraphs(f.Random.Number(4)))
                .RuleFor(x => x.CreatedById, f => Guid.NewGuid())
                .RuleFor(x => x.CreatedBy, f => new Domain.Users.UserEntity
                {
                    Email = f.Person.Email,
                    Prenom = f.Person.FirstName,
                    Nom = f.Person.LastName,
                })
                .RuleFor(x => x.CreatedAt, f => f.Date.PastOffset())
                .GenerateBetween(150, 500);

            context.AddRange(taches);
            context.SaveChanges();
        }

        void CreateProcedures(HokenDbContext context)
        {
            // Prepare
            var procedures = new Faker<ProcedureEntity>()
                .RuleFor(x => x.Id, f => Guid.NewGuid())
                .RuleFor(x => x.Statut, f => f.PickRandom<StatusEnum>())
                .RuleFor(x => x.RelatedTacheType, f => f.PickRandom<TacheTypeEnum>())
                .RuleFor(x => x.Titre, f => f.Lorem.Lines(1))
                .RuleFor(x => x.Synopsis, f => f.Lorem.Lines(f.Random.Number(12)))
                .RuleFor(x => x.Corpus, f => f.Lorem.Paragraphs(f.Random.Number(12)))
                .RuleFor(x => x.CreatedById, f => Guid.NewGuid())
                .RuleFor(x => x.CreatedBy, f => new Domain.Users.UserEntity
                {
                    Email = f.Person.Email,
                    Prenom = f.Person.FirstName,
                    Nom = f.Person.LastName,
                })
                .RuleFor(x => x.CreatedAt, f => f.Date.PastOffset())
                .GenerateBetween(150, 500);

            context.AddRange(procedures);
            context.SaveChanges();
        }

        public void Dispose() => Context.Dispose();
    }
}
