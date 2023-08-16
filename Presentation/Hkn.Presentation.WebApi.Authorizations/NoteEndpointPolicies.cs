namespace Hkn.Presentation.WebApi.Authorizations;

public static class NoteEndpointPolicies
{
    public const string GetAll = $"{nameof(NoteEndpointPolicies)}_{nameof(GetAll)}";
    public const string Get = $"{nameof(NoteEndpointPolicies)}_{nameof(Get)}";
    public const string Post = $"{nameof(NoteEndpointPolicies)}_{nameof(Post)}";
    public const string Put = $"{nameof(NoteEndpointPolicies)}_{nameof(Put)}";
    public const string Delete = $"{nameof(NoteEndpointPolicies)}_{nameof(Delete)}";
}