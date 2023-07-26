namespace Hkn.Core.Authorization
{
    public static class NoteResourcePolicies
    {
        public const string Read = $"{nameof(NoteResourcePolicies)}_{nameof(Read)}";
        public const string Create = $"{nameof(NoteResourcePolicies)}_{nameof(Create)}";
        public const string Update = $"{nameof(NoteResourcePolicies)}_{nameof(Update)}";
        public const string Delete = $"{nameof(NoteResourcePolicies)}_{nameof(Delete)}";
    }
}