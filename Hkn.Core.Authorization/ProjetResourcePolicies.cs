namespace Hkn.Core.Authorization
{
    public static class ProjetResourcePolicies
    {
        public const string Read = $"{nameof(ProjetResourcePolicies)}_{nameof(Read)}";
        public const string Create = $"{nameof(ProjetResourcePolicies)}_{nameof(Create)}";
        public const string Update = $"{nameof(ProjetResourcePolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(ProjetResourcePolicies)}_{nameof(Delete)}";
    }
}