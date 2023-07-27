using Hkn.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs
{
    public class NoteDTO
    {
        public Guid Id { get; set; }

        public StatusEnum Statut { get; set; }

        public SeverityEnum Severity { get; set; }

        public required AccessLevelEnum AccessLevel { get; set; }

        public required Guid Related { get; set; }

        public required string Category { get; set; }

        public required string Text { get; set; }

        public required Guid CreatedById { get; set; }

        public UserDTO? CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
