using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text.RegularExpressions;

namespace Hkn.Infrastructure.Word.Models;

public class HokenOpenXmlDocumentObjectPropertyValue : IHokenOpenXmlDocumentElement
{
    public static readonly string ExpressionMatcher = """{\((?<key>\w+)(?<properties>(\.\w+)+)\)}""";

    public required string Key { get; set; }

    public required string Tag { get; set; }

    public required object Value { get; set; }

    public required OpenXmlElement Container { get; set; }

    public void Write()
    {
        Container.RemoveAllChildren();
        var match = Regex.Match(Tag, ExpressionMatcher);

        if (match.Groups.GetValueOrDefault("properties")?.Success is true)
        {
            string properties = match.Groups
                .GetValueOrDefault("properties")!
                .Value
                .TrimStart('.');
            var value = GetPropertyValue(Value, properties)!
                .ToString();
            if (value is not null)
            {
                Container.AppendChild(new Run(new Text(value)));
            }
            else
            {
                throw new Exception("La propriété spécifié est introuvable");
            }
        }
    }

    private object GetPropertyValue(object obj, string propertyName)
    {
        var _propertyNames = propertyName.Split('.');

        for (var i = 0; i < _propertyNames.Length; i++)
        {
            if (obj != null)
            {
                var _propertyInfo = obj.GetType().GetProperty(_propertyNames[i]);
                if (_propertyInfo != null)
                    obj = _propertyInfo.GetValue(obj);
                else
                    obj = null;
            }
        }

        return obj;
    }
}
