using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using DoenaSoft.FolderList.Xml;
using DoenaSoft.ToolBox.Generics;

namespace DoenaSoft.FolderList.Tests;

[TestClass]
public sealed class MetaWriterTests
{
    private const string XslNamespace = "http://www.w3.org/1999/XSL/Transform";

    private string _fileName = null!;

    [TestInitialize]
    public void Initialize()
    {
        _fileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");
    }

    [TestCleanup]
    public void Cleanup()
    {
        File.Delete(_fileName);
    }

    [TestMethod]
    public void WrittenFileCanBeReadBack()
    {
        MetaWriter.Write(GetRootItem(), _fileName);

        var items = MetaReader.Read(_fileName);

        Assert.HasCount(2, items);
        Assert.AreEqual("A", items[0].Name);
        Assert.AreEqual(@"C:\a", items[0].FullPath);
        Assert.AreEqual("B & <C>", items[0].Item[0].Name);
    }

    [TestMethod]
    public void WrittenFileLinksTheEmbeddedStylesheet()
    {
        MetaWriter.Write(GetRootItem(), _fileName);

        var document = Load(_fileName);

        var instruction = document.Nodes().OfType<XProcessingInstruction>().Single(pi => pi.Target == "xml-stylesheet");
        var stylesheet = document.Root!.Elements().Single(element => element.Name.Namespace == XslNamespace);

        StringAssert.Contains(instruction.Data, "href=\"#stylesheet\"");
        Assert.AreEqual("stylesheet", stylesheet.Attribute("id")!.Value);
    }

    [TestMethod]
    public void EmbeddedStylesheetRendersTheItemTree()
    {
        MetaWriter.Write(GetRootItem(), _fileName);

        var html = Transform(Load(_fileName));

        var names = html.Descendants("span").Where(span => (string?)span.Attribute("style") == "color: navy;").Select(span => span.Value).ToList();
        var paths = html.Descendants("span").Where(span => (string?)span.Attribute("style") == "font-family: monospace;").Select(span => span.Value).ToList();

        CollectionAssert.AreEqual(new[] { "A", "B & <C>" }, names);
        CollectionAssert.AreEqual(new[] { @"C:\a", @"C:\a\b" }, paths);
        Assert.AreEqual(2, html.Descendants("ul").Count());
        Assert.IsTrue(html.Descendants("li").Any(li => li.FirstNode is XText text && text.Value == "D"));
    }

    [TestMethod]
    public void NamePathSeparatorIsFiveNonBreakingSpaces()
    {
        MetaWriter.Write(GetRootItem(), _fileName);

        var html = Transform(Load(_fileName));

        var first = html.Descendants("li").First();

        var separator = ((XText)first.Nodes().ElementAt(1)).Value;

        Assert.AreEqual(new string('\u00A0', 5), separator);
    }

    [TestMethod]
    public void LegacyDataProviderProducesTheSameFile()
    {
        MetaWriter.Write(GetRootItem(), _fileName);

        var legacyFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");

        try
        {
            new XsltSerializer<RootItem>(new RootItemXsltSerializerDataProvider()).Serialize(legacyFile, GetRootItem());

            Assert.AreEqual(File.ReadAllText(_fileName), File.ReadAllText(legacyFile));
        }
        finally
        {
            File.Delete(legacyFile);
        }
    }

    [TestMethod]
    public void WriteHandlesConcurrentCalls()
    {
        var files = Enumerable.Range(0, 20).Select(_ => Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml")).ToList();

        try
        {
            Parallel.ForEach(files, file => MetaWriter.Write(GetRootItem(), file));

            Assert.IsTrue(files.All(file => MetaReader.Read(file).Length == 2));
        }
        finally
        {
            files.ForEach(File.Delete);
        }
    }

    private static RootItem GetRootItem()
        => new()
        {
            Item =
            [
                new SubItem()
                {
                    Name = "A",
                    FullPath = @"C:\a",
                    Item =
                    [
                        new SubItem()
                        {
                            Name = "B & <C>",
                            FullPath = @"C:\a\b",
                        },
                    ],
                },
                new SubItem()
                {
                    Name = "D",
                },
            ],
        };

    private static XDocument Load(string fileName)
    {
        var settings = new XmlReaderSettings()
        {
            DtdProcessing = DtdProcessing.Ignore,
        };

        using var reader = XmlReader.Create(fileName, settings);

        var result = XDocument.Load(reader);

        return result;
    }

    // Does what a browser does: applies the embedded stylesheet to the whole document.
    private static XElement Transform(XDocument document)
    {
        var stylesheet = document.Root!.Elements().Single(element => element.Name.Namespace == XslNamespace);

        var transform = new XslCompiledTransform();

        transform.Load(stylesheet.CreateReader());

        using var sw = new StringWriter();

        transform.Transform(document.CreateReader(), null, sw);

        var result = XDocument.Parse(sw.ToString()).Root!;

        return result;
    }
}
