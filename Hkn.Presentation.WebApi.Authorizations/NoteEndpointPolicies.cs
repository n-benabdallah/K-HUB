namespace Hkn.Presentation.WebApi.Authorizations
{
    public static class NoteEndpointPolicies
    {
        public const string GetAll = $"{nameof(NoteEndpointPolicies)}_{nameof(GetAll)}";
        public const string Get = $"{nameof(NoteEndpointPolicies)}_{nameof(Get)}";
        public const string Post = $"{nameof(NoteEndpointPolicies)}_{nameof(Post)}";
        public const string Update = $"{nameof(NoteEndpointPolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(NoteEndpointPolicies)}_{nameof(Delete)}";
    }
}