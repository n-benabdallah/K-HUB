using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Abstractions
{
    public interface IPrincipal
    {
        public ClaimsPrincipal Principal { get; set; }
    }
}
