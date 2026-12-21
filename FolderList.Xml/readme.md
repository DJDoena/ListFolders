# DoenaSoft.FolderList.Xml

A .NET library with the XML data model, the reader and the writer for the folder list files that [ListFolders](https://github.com/DJDoena/ListFolders) and [DoenaSoft.FolderList](https://www.nuget.org/packages/DoenaSoft.FolderList) create.

A folder list file is a tree of folders. Each folder has a name, optionally a last write time and, for folders without sub-folders in the list, a full path. The file also contains an XSLT stylesheet, so it renders as a nested list when it is opened in a browser.

## Installation

```
dotnet add package DoenaSoft.FolderList.Xml
```

Targets: .NET Standard 2.0 and .NET 10. The only dependency is [DoenaSoft.ToolBox](https://www.nuget.org/packages/DoenaSoft.ToolBox).

## Reading a file

`MetaReader.Read` returns the top-level items of a file.

```csharp
using DoenaSoft.FolderList.Xml;

SubItem[] items = MetaReader.Read(@"C:\Videos\video-list.xml");

Print(items, 0);

static void Print(SubItem[] items, int level)
{
	foreach (var item in items ?? [])
	{
		Console.WriteLine($"{new string(' ', level * 2)}{item.Name}");

		Print(item.Item, level + 1);
	}
}
```

## Writing a file

`MetaWriter.Write` writes a `RootItem` including the XSLT stylesheet.

```csharp
using DoenaSoft.FolderList.Xml;

var rootItem = new RootItem()
{
	Item = new[]
	{
		new SubItem()
		{
			Name = "Movies",
			Item = new[]
			{
				new SubItem()
				{
					Name = "Action",
					FullPath = @"C:\Videos\Movies\Action",
					LastWriteTime = DateTime.UtcNow,
					LastWriteTimeSpecified = true,
				},
			},
		},
	},
};

MetaWriter.Write(rootItem, @"C:\Videos\video-list.xml");
```

## Data model

The classes are generated from `RootItem.xsd` and use public fields.

### RootItem

| Member | Type | Description |
|---|---|---|
| `Item` | `SubItem[]` | The top-level folders |

### SubItem

| Member | Type | XML | Description |
|---|---|---|---|
| `Name` | `string` | attribute, required | The name of the folder, not the full path |
| `LastWriteTime` | `DateTime` | attribute, optional | Last write time of the newest file in the folder |
| `LastWriteTimeSpecified` | `bool` | - | Must be `true` for `LastWriteTime` to be written |
| `FullPath` | `string` | element, optional | The full path, only for folders without sub-folders |
| `Item` | `SubItem[]` | elements | The sub-folders |

`RootItem` and `SubItem` are partial classes. They also carry `AnyElements` and `AnyAttributes`, which keep XML content that is not part of the schema.

### Other types

| Type | Description |
|---|---|
| `MetaReader` | Static class, `Read(string fileName)` returns the top-level `SubItem[]` |
| `MetaWriter` | Static class, `Write(RootItem rootItem, string fileName)` |
| `RootItemXsltSerializerDataProvider` | Supplies the XSLT prefix and suffix for the `XsltSerializer` of ToolBox, for code that serializes the data itself |

## File format

```xml
<?xml version="1.0" encoding="utf-8"?>
<?xml-stylesheet type="text/xml" href="#stylesheet"?>
<!DOCTYPE doc [ ... ]>
<doc>
  <RootItem>
	<Item Name="Movies">
	  <Item Name="Action" LastWriteTime="2024-01-15T10:30:00Z">
		<FullPath>C:\Videos\Movies\Action</FullPath>
	  </Item>
	</Item>
  </RootItem>
  <xsl:stylesheet id="stylesheet" ...> ... </xsl:stylesheet>
</doc>
```

The stylesheet is embedded in the file, so the file can be opened in a browser without any other file.

## Related

- [DoenaSoft.FolderList](https://www.nuget.org/packages/DoenaSoft.FolderList): scans folders and creates these files
- [ListFolders](https://github.com/DJDoena/ListFolders): command line tool

## License

MIT License. Copyright (c) Doena Soft.
