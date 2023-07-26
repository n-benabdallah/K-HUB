using Hkn.Module.Notes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Models
{
    public class Note
    {
        public Guid Id { get; set; }

        public StatusEnum Statut { get; set; } = StatusEnum.Draft;

        public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

        public required AccessLevelEnum AccessLevel { get; set; }

        public required Guid Related { get; set; }

        public required string Category { get; set; }

        public required string Text { get; set; }

        public required Guid CreatedById { get; set; }

        public User? CreatedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
