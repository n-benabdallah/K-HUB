using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Word.Models;

public class HokenDocumentList
{
    public required string Key { get; set; }

    public required IEnumerable<string> Values { get; set; }

    public bool IsExclusive { get; set; } = false;
}
