using DoenaSoft.ToolBox.Generics;

namespace DoenaSoft.FolderList.Xml;

public static class MetaWriter
{
    internal const string StylesheetResourceName = "DoenaSoft.FolderList.Xml.RootItem.xslt";

    private static readonly XsltSerializer<RootItem> _serializer;

    static MetaWriter()
    {
        _serializer = XsltSerializer<RootItem>.FromStylesheetResource(typeof(MetaWriter).Assembly, StylesheetResourceName);
    }

    public static void Write(RootItem rootItem, string fileName)
    {
        _serializer.Serialize(fileName, rootItem);
    }
}