using Hkn.Domain.Abstractions;
using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Configurations.Extensions
{
    public static class RelationEntityExtensions
    {
        public static EntityTypeBuilder<T> ConfigureRelation<T, U, V>(
        this EntityTypeBuilder<T> entityTypeBuilder)
            where U : class
            where V : class
            where T :  RelationEntity<U, V>
        {
            entityTypeBuilder.HasKey(x => new { x.ParentId, x.RelationId });

            entityTypeBuilder.Property(x => x.ParentId)
                .IsRequired();

            entityTypeBuilder.Property(x => x.RelationId)
                .IsRequired();

            entityTypeBuilder.Property(x => x.AuteurId)
                .IsRequired();

            entityTypeBuilder.HasOne(x => x.Auteur)
                .WithMany()
                .HasForeignKey(x => x.AuteurId);

            _ = entityTypeBuilder.HasQueryFilter(x => !x.EstSupprime);

            return entityTypeBuilder;
        }
    }
}
