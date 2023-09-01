using Ardalis.GuardClauses;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Hkn.Infrastructure.Word.Models;

public class HokenOpenXmlDocumentWriter
{
    private readonly bool _shouldOrphanTagThrow;

    private readonly MemoryStream _stream = new MemoryStream();
    private readonly WordprocessingDocument _document;
    private readonly List<IHokenOpenXmlDocumentElement> _elements
        = new();

    public HokenOpenXmlDocumentWriter(
        string path,
        bool shouldOrphanTagThrow = true
        )
    {
        Guard.Against.NullOrEmpty(path);

        using FileStream stream = new(
            path,
            FileMode.Open,
            FileAccess.Read);

        stream.CopyTo(_stream);

        _document = WordprocessingDocument.Open(
            _stream,
            true);

        _shouldOrphanTagThrow = shouldOrphanTagThrow;
    }

    public void Identify(object viewModel)
    {
        IEnumerable<Paragraph> paragraphs = _document.MainDocumentPart!
            .Document
            .Body!
            .Descendants<Paragraph>();

        foreach (Paragraph paragraph in paragraphs)
        {
            IdentifyKeyValueReplacement(paragraph, viewModel);
            IdentifyListValuesReplacement(paragraph, viewModel);
            IdentifyObjectPropertyValueReplacement(paragraph, viewModel);
        }
    }

    protected void IdentifyKeyValueReplacement(Paragraph paragraph, object viewModel)
    {
        MatchCollection? matches = Regex.Matches(
                paragraph.InnerText,
                HokenOpenXmlDocumentKeyValue.ExpressionMatcher);

        foreach (Match match in matches.Cast<Match>())
        {
            string key = match.Groups.GetValueOrDefault("key")!.Value;
            PropertyInfo? property = viewModel.GetType().GetProperty(key);

            if (property is not null
                && property.GetValue(viewModel) is string value)
            {
                _elements.Add(new HokenOpenXmlDocumentKeyValue
                {
                    Key = key,
                    Tag = match.Value,
                    Value = value,
                    Container = paragraph
                });
            }
            else
            {
                if (_shouldOrphanTagThrow)
                {
                    throw new Exception($"le tag: {match.Value} n'a pas de model associé");
                }
            }
        }
    }

    protected void IdentifyListValuesReplacement(Paragraph paragraph, object viewModel)
    {
        MatchCollection? matches = Regex.Matches(
                paragraph.InnerText,
                HokenOpenXmlDocumentList.ExpressionMatcher);

        foreach (Match match in matches.Cast<Match>())
        {
            string key = match.Groups.GetValueOrDefault("key")!.Value;
            PropertyInfo? property = viewModel.GetType().GetProperty(key);

            if (property is not null
                && property.GetValue(viewModel) is IEnumerable<string> values)
            {
                var newList = new HokenOpenXmlDocumentList
                {
                    Key = key,
                    Container = paragraph,
                    Tag = match.Value,
                    Values = values.ToList()
                };
                newList.Initialize();
                _elements.Add(newList);
            }
            else
            {
                if (_shouldOrphanTagThrow)
                {
                    throw new Exception($"le tag: {match.Value} n'a pas de model associé");
                }
            }
        }
    }

    protected void IdentifyObjectPropertyValueReplacement(Paragraph paragraph, object viewModel)
    {
        MatchCollection? matches = Regex.Matches(
                paragraph.InnerText,
                HokenOpenXmlDocumentObjectPropertyValue.ExpressionMatcher);

        foreach (Match match in matches.Cast<Match>())
        {
            string key = match.Groups.GetValueOrDefault("key")!.Value;
            PropertyInfo? property = viewModel.GetType().GetProperty(key);

            if (property is not null
                && property.GetValue(viewModel) is object value)
            {
                _elements.Add(new HokenOpenXmlDocumentObjectPropertyValue
                {
                    Key = key,
                    Tag = match.Value,
                    Value = value,
                    Container = paragraph
                });
            }
            else
            {
                if (_shouldOrphanTagThrow)
                {
                    throw new Exception($"le tag: {match.Value} n'a pas de model associé");
                }
            }
        }
    }

    public void Write()
    {
        foreach (IHokenOpenXmlDocumentElement element in _elements)
        {
            element.Write();
        }
    }

    public void Save(string path)
    {
        _document.Clone(path);
    }

    public void Save(Stream stream)
    {
        _document.Clone(stream);
    }
}
