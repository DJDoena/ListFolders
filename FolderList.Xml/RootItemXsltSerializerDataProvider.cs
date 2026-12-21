using DoenaSoft.ToolBox.Generics;

namespace DoenaSoft.FolderList.Xml;

public sealed class RootItemXsltSerializerDataProvider : IXsltSerializerDataProvider
{
    private static readonly XsltStylesheetDataProvider _provider;

    static RootItemXsltSerializerDataProvider()
    {
        _provider = XsltStylesheetDataProvider.FromResource(typeof(RootItemXsltSerializerDataProvider).Assembly, MetaWriter.StylesheetResourceName);
    }

    public string GetPrefix()
        => _provider.GetPrefix();

    public string GetSuffix()
        => _provider.GetSuffix();
}