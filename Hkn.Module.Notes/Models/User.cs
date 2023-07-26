using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public required string Email { get; set; }

        public required string Prenom { get; set; }

        public required string Nom { get; set; }

        public IEnumerable<Note>? Notes { get; set; }
    }
}
