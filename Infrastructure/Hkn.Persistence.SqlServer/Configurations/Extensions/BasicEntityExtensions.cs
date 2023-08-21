using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Configurations.Extensions
{
    public static class BasicEntityExtensions
    {
        public static EntityTypeBuilder<T> ConfigureSoftDelete<T>(
            this EntityTypeBuilder<T> entityTypeBuilder)
            where T : class, ISoftDeletableEntity
        {
            _ = entityTypeBuilder.Property(x => x.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            _ = entityTypeBuilder.HasQueryFilter(x => !x.IsDeleted);

            return entityTypeBuilder;
        }
    }
}
