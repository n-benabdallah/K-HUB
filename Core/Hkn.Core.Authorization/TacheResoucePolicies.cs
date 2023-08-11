using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Core.Authorization
{
    internal class TacheResoucePolicies
    {
        public const string Read = $"{nameof(TacheResoucePolicies)}_{nameof(Read)}";
        public const string Create = $"{nameof(TacheResoucePolicies)}_{nameof(Create)}";
        public const string Update = $"{nameof(TacheResoucePolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(TacheResoucePolicies)}_{nameof(Delete)}";
    }
}
