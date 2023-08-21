using Hkn.Application.Common;
using Hkn.Domain.Projet;
using Hkn.Domain.Users;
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
        internal const string _schemaApplication = "Application";

        public DbSet<UserEntity> Users => Set<UserEntity>();

        public DbSet<ProjetEntity> Projets => Set<ProjetEntity>();
    }
}
