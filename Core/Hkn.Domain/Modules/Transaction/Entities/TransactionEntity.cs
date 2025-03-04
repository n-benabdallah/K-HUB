using Hkn.Domain.Common.Interfaces;
using Hkn.Domain.Modules.Relances.Enums;

namespace Hkn.Domain.Modules.Transaction.Entities
{
    class TransactionEntity : IAuditableEntity
    {
        public Guid Id { get; set; }
        public Guid ApplicationId { get; set; }
        public TransactionStatutEnum Statut { get; set; }
        public RelanceTypeEnum Type { get; set; }

        // IAuditableEntity
        public required DateTimeOffset CreationDate { get; set; }
        public required DateTimeOffset ModificationDate { get; set; }
        public DateTimeOffset? SuppressionDate { get; set; }
        public required bool EstSupprime { get; set; } = false;
        public Guid? SuppressionToken { get; set; } = null;
    }
}
