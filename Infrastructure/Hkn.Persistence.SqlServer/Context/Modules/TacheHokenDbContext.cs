using Hkn.Domain.Taches;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Context
{
    public partial class HokenDbContext
    {
        internal const string _schemaModuleTaches = nameof(Taches);

        public DbSet<TacheEntity> Taches => Set<TacheEntity>();

        public DbSet<ProcedureEntity> Procedures => Set<ProcedureEntity>();
    }
}
