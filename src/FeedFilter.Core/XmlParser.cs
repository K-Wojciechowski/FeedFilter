using System.Xml;
using System.Xml.Linq;
using FeedFilter.Core.Models;

namespace FeedFilter.Core;

internal class XmlParser : IXmlParser {
  public ParsedXml Parse(string xml) {
    var sanitizedXml = string.Create(xml.Length, xml, SanitizeXml);

    var reader = new XmlTextReader(sanitizedXml, XmlNodeType.Document, null);
    var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);

    var manager = new XmlNamespaceManager(reader.NameTable);
    manager.AddNamespace("atom", "http://www.w3.org/2005/Atom");
    manager.AddNamespace("content", "http://purl.org/rss/1.0/modules/content/");
    manager.AddNamespace("dc", "http://purl.org/dc/elements/1.1/");

    return new ParsedXml(document, manager);
  }

  private static void SanitizeXml(Span<char> destination, string source) {
    var sourceSpan = source.AsSpan();
    for (var i = 0; i < sourceSpan.Length; i++) {
      var character = sourceSpan[i];
      destination[i] = character < 0x20 && character is not '\t' and not '\n' and not '\r'
          ? ' '
          : character;
    }
  }
}
