using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Hkn.Infrastructure.Word.Models;

public class HokenOpenXmlDocumentKeyValue : IHokenOpenXmlDocumentElement
{
    public static readonly string ExpressionMatcher = """{{(?<key>\w+)}}""";

    public required string Key { get; set; }

    public required string Tag { get; set; }

    public required string Value { get; set; }

    public required OpenXmlElement Container { get; set; }

    public void Write()
    {
        var runs = Container.Descendants<Run>()
            .Where(x => x.InnerText == Tag)
            .ToList();

        foreach (var run in runs)
        {
            run.RemoveAllChildren<Text>();
            run.AppendChild(new Text(Value));
        }
    }
}
