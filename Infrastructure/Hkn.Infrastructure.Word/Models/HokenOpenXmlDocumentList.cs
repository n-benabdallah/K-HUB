using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text.RegularExpressions;

namespace Hkn.Infrastructure.Word.Models;

public class HokenOpenXmlDocumentList : IHokenOpenXmlDocumentElement
{
    public static readonly string ExpressionMatcher
        = """{\[(?<key>\w+)](?<type>\((?<typeName>inline(?<separator>\([-|,| ]\))?|column)\))?}""";

    public required OpenXmlElement Container { get; set; }
    public required string Key { get; set; }
    public required string Tag { get; set; }
    public required List<string> Values { get; set; }
        = new();

    private bool _isInline = false;

    private string _separator = ",";

    public void Initialize()
    {
        var match = Regex.Match(Tag, ExpressionMatcher);

        if (match.Groups.GetValueOrDefault("type")?.Success is true)
        {
            if (match.Groups.GetValueOrDefault("typeName")?.Success is true
                && match.Groups.GetValueOrDefault("typeName")?.Value.StartsWith("inline") == true)
            {
                _isInline = true;
                if (match.Groups.GetValueOrDefault("separator")?.Success is true)
                {
                    _separator = match.Groups.GetValueOrDefault("separator")!.Value
                        .TrimStart('(')
                        .TrimEnd(')');
                }
            }
        }
    }

    public void Write()
    {
        Container.RemoveAllChildren();

        Run run = new Run();
        foreach (string value in Values)
        {
            if (_isInline)
            {
                if (value != Values.First())
                {
                    run.AppendChild(new Text(_separator));
                }
            }
            else
            {
                run.AppendChild(new Break());
            }

            run.AppendChild(new Text(value));
        }

        Container.AppendChild(run);
    }
}
