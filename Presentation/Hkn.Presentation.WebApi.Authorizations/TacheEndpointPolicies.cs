using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class TacheEndpointPolicies
    {
        public const string GetAll = $"{nameof(TacheEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(TacheEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(TacheEndpointPolicies)}_{nameof(Post)}";
        public const string Update = $"{nameof(TacheEndpointPolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(TacheEndpointPolicies)}_{nameof(Delete)}";
    }
}
