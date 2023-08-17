using Hkn.Domain.Common;
using Hkn.Domain.Enums;
using Hkn.Domain.Enums.Taches;
using Hkn.Domain.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain.Taches
{
    public class ProcedureEntity : ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public StatusEnum Statut { get; set; } = StatusEnum.Draft;

        public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

        [Required]
        public required AccessLevelEnum AccessLevel { get; set; }

        [DataType(DataType.MultilineText)]
        public string? PointClefs { get; set; }

        [Required]
        [MaxLength(512)]
        [MinLength(2)]
        public required string Titre { get; set; }

        [Required]
        [MaxLength(4096)]
        [MinLength(2)]
        public required string Synopsis { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        [MinLength(2)]
        public required string Corpus { get; set; }

        [Required]
        public TacheTypeEnum RelatedTacheType { get; set; }

        public required Guid CreatedById { get; set; }

        public UserEntity? CreatedBy { get; set; }

        public required DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public bool IsDeleted { get; set; } = false;

        public DateTimeOffset? DeletedAt { get; set; }
    }
}
