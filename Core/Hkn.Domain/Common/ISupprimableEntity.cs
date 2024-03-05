using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain.Common;
public interface ISupprimableEntity
{
    public bool EstSupprime { get; set; }
    public DateTimeOffset? SuppressionDate { get; set; }
}
