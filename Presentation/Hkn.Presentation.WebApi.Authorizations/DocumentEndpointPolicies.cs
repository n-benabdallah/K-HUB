using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class DocumentEndpointPolicies
    {
        public const string GetAll = $"{nameof(DocumentEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(DocumentEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(DocumentEndpointPolicies)}_{nameof(Post)}";
        public const string Put = $"{nameof(DocumentEndpointPolicies)}_{nameof(Put)}";
        public const string Delete = $"{nameof(DocumentEndpointPolicies)}_{nameof(Delete)}";
    }
}
