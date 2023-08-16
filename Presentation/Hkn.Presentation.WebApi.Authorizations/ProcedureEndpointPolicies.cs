using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class ProcedureEndpointPolicies
    {
        public const string GetAll = $"{nameof(ProcedureEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(ProcedureEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(ProcedureEndpointPolicies)}_{nameof(Post)}";
        public const string Put = $"{nameof(ProcedureEndpointPolicies)}_{nameof(Put)}";
        public const string Delete = $"{nameof(ProcedureEndpointPolicies)}_{nameof(Delete)}";
    }
}
