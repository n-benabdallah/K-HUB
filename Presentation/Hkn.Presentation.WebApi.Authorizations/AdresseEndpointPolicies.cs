namespace Hkn.Presentation.WebApi.Authorizations;

public static class AdresseEndpointPolicies
{
    public const string GetAll = $"{nameof(AdresseEndpointPolicies)}_{nameof(GetAll)}";
    public const string Get = $"{nameof(AdresseEndpointPolicies)}_{nameof(Get)}";
    public const string Post = $"{nameof(AdresseEndpointPolicies)}_{nameof(Post)}";
    public const string Put = $"{nameof(AdresseEndpointPolicies)}_{nameof(Put)}";
    public const string Delete = $"{nameof(AdresseEndpointPolicies)}_{nameof(Delete)}";
}