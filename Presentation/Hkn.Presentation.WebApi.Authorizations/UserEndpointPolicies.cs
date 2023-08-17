using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class UserEndpointPolicies
    {
        public const string GetAll = $"{nameof(UserEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(UserEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(UserEndpointPolicies)}_{nameof(Post)}";
        public const string Put = $"{nameof(UserEndpointPolicies)}_{nameof(Put)}";
        public const string Delete = $"{nameof(UserEndpointPolicies)}_{nameof(Delete)}";
    }
}
