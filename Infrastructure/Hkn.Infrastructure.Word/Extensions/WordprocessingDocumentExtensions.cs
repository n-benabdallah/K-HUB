using Ardalis.GuardClauses;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Hkn.Infrastructure.Word.Models;
using System.Text.RegularExpressions;

namespace Hkn.Infrastructure.Word.Extensions;

internal static class WordprocessingDocumentExtensions
{
    internal static WordprocessingDocument Replace(
        this WordprocessingDocument document,
        HokenDocumentValue documentValue)
    {
        Guard.Against.Null(document);
        Guard.Against.Null(documentValue);
        Guard.Against.NullOrWhiteSpace(documentValue.Key);
        Guard.Against.NullOrWhiteSpace(documentValue.Value);

        foreach (var paragraph in document.MainDocumentPart!.Document.Body!.Descendants<Paragraph>())
        {
            if (paragraph.InnerText.Contains($"{{{{{documentValue.Key}}}}}"))
            {
                foreach (var element in paragraph.ChildElements.ToList())
                {
                    if (element.InnerText == "{{" || element.InnerText == "}}")
                    {
                        paragraph.RemoveChild(element);
                    }

                    if (element.InnerText == documentValue.Key)
                    {
                        element.ReplaceChild(new Text(documentValue.Value),
                            element.Elements<Text>().First());
                    }
                }
            }
        }

        return document;
    }

    internal static WordprocessingDocument Replace(
        this WordprocessingDocument document,
        HokenDocumentList documentlist)
    {
        Guard.Against.Null(document);
        Guard.Against.Null(documentlist);
        Guard.Against.NullOrWhiteSpace(documentlist.Key);
        Guard.Against.NullOrEmpty(documentlist.Values);

        Dictionary<Tuple<int, int>, Tuple<OpenXmlElement, Paragraph>> paragraphs = new();

        paragraphs = Retreive(paragraphs, document.MainDocumentPart!.Document.Body!);

        foreach (var pair in paragraphs)
        {
            OpenXmlElement xmlElement = new Run();

            if (pair.Key.Item1 == 0)
            {
                foreach (var value in documentlist.Values)
                {
                    xmlElement.AppendChild(new Text(value));
                    xmlElement.AppendChild(new Break());
                }
            }
            else
            {
                int count = paragraphs.Where(x => x.Key.Item1 == pair.Key.Item1).Count();
                int step = documentlist.Values.Count() / count;
                bool isPair = documentlist.Values.Count() % 2 == 0;
                bool isLast = pair.Key.Item2 == count;

                foreach (var value in documentlist.Values
                    .Skip(step * (pair.Key.Item2 - 1))
                    .Take(!isPair && isLast ? step + 1 : step))
                {
                    xmlElement.AppendChild(new Text(value));
                    xmlElement.AppendChild(new Break());
                }
            }

            pair.Value.Item1.ReplaceChild(new Paragraph(xmlElement), pair.Value.Item2);
        }

        return document;
    }

    internal static WordprocessingDocument DeleteBlock(
        this WordprocessingDocument document,
        string startTag,
        string endTag)
    {
        var body = document.MainDocumentPart!.Document.Body!;
        var paragraphs = body.Descendants<Paragraph>().ToList();
        var beginIndex = paragraphs.FindIndex(par => par.InnerText.Equals(startTag));
        var endIndex = paragraphs.FindIndex(par => par.InnerText.Equals(endTag));

        for (var i = beginIndex + 1; i < endIndex; i++)
        {
            paragraphs[i].Remove();
        }

        return document;
    }

    private static Dictionary<Tuple<int, int>, Tuple<OpenXmlElement, Paragraph>> Retreive(
        Dictionary<Tuple<int, int>, Tuple<OpenXmlElement, Paragraph>> paragraphs,
        OpenXmlElement openXmlElement)
    {
        foreach (var child in openXmlElement)
        {
            if (child is Paragraph paragraph)
            {
                if (Regex.IsMatch(child.InnerText, "{\\[[\\w]+\\]}"))
                {
                    paragraphs.Add(
                        new Tuple<int, int>(0, 0),
                        new Tuple<OpenXmlElement, Paragraph>(openXmlElement, paragraph));
                }
                else if (Regex.IsMatch(child.InnerText, """{\[[\w]+(\(pareil\)).[1-9]([0-9]*)\]}"""))
                {
                    var key = child.InnerText.Split('.').Last().TrimEnd('}').TrimEnd(']');
                    var paras = paragraphs.Keys.Where(x => x.Item1 == int.Parse(key)).ToList();
                    paragraphs.Add(
                        new Tuple<int, int>(int.Parse(key), paras.Count + 1),
                        new Tuple<OpenXmlElement, Paragraph>(openXmlElement, paragraph));
                }
            }
            else
            {
                Retreive(paragraphs, child);
            }
        }

        return paragraphs;
    }
}