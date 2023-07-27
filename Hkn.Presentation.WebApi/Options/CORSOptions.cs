namespace Hkn.Presentation.WebApi.Options
{
    public class CORSOptions
    {
        public IDictionary<string, string> Allowed { get; set; } = new Dictionary<string, string>();
    }
}
