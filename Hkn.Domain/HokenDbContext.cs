using Hkn.Domain.Notes;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain
{
    public class HokenDbContext : DbContext
    {
        public DbSet<NoteEntity> Notes { get; set; }

        public DbSet<UserEntity> Users { get; set; }
    }
}
