namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class ProjetEndpointPolicies
    {
        public const string GetAll = $"{nameof(ProjetEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(ProjetEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(ProjetEndpointPolicies)}_{nameof(Post)}";
        public const string Update = $"{nameof(ProjetEndpointPolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(ProjetEndpointPolicies)}_{nameof(Delete)}";
    }
}