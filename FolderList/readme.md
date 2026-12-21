# DoenaSoft.FolderList

A .NET library that scans a directory tree for files matching search patterns and writes the folders that contain them to a hierarchical XML file.

The library does the scanning, builds the folder tree and writes the file. Behavior that depends on your environment is injected through three small interfaces: folder consolidation, path transformation and backups. All three are optional.

## Installation

```
dotnet add package DoenaSoft.FolderList
```

Targets: .NET Standard 2.0 and .NET 10. The package depends on [DoenaSoft.FolderList.Xml](https://www.nuget.org/packages/DoenaSoft.FolderList.Xml).

The scanner works with backslash paths, so it is meant for Windows.

## Quick start

```csharp
using DoenaSoft.FolderList;

var creator = new Creator();

var root = new DirectoryInfo(@"C:\Videos");

var (oldFileName, outFileName) = creator.Scan(root, "*.mp4,*.mkv", "video-list.xml");

Console.WriteLine($"Written to {outFileName}");
```

`Scan` does the following:

1. Finds all files below the root folder that match any of the comma-separated patterns.
2. Collects the distinct folders that contain them. Files directly in the root folder are ignored.
3. Builds a tree of folders. Each folder that contains matches gets the UTC last write time of its newest matching file.
4. Cleans the tree: empty entries are removed, and the full path is kept only for folders that have no sub-folders in the list.
5. Creates the backups (if a backup strategy was given) and writes the XML file.

The output file name is combined with the root folder. A relative name ends up inside the root folder, a full path is used as it is. The file gets the `Archive` attribute.

## The Creator class

```csharp
public sealed class Creator
{
	public Creator(IFolderConsolidator folderConsolidator = null
		, IPathTransformer pathTransformer = null
		, IBackupStrategy backupStrategy = null);

	public (string oldFileName, string outFileName) Scan(DirectoryInfo folder
		, string searchPatterns
		, string outputFileName);
}
```

| Parameter | Description |
|---|---|
| `folder` | The root folder to scan |
| `searchPatterns` | Comma-separated patterns such as `"*.mp4,*.avi"`. Patterns are used as given, so do not put spaces around the commas |
| `outputFileName` | The XML file to create |

Return value:

- `outFileName`: the full path of the file that was written.
- `oldFileName`: the path returned by the backup strategy for the previous version of the file, or `null` without a backup strategy.

## Extension points

### IFolderConsolidator

Decides whether a folder is merged into its parent, for example `Disc 1` and `Disc 2` of a multi-disc release. The files of all merged folders are combined, and the newest one determines the last write time.

```csharp
public interface IFolderConsolidator
{
	bool ShouldConsolidate(DirectoryInfo folder);
}
```

```csharp
internal sealed class DiscFolderConsolidator : IFolderConsolidator
{
	public bool ShouldConsolidate(DirectoryInfo folder)
		=> folder.Name.StartsWith("disc ", StringComparison.OrdinalIgnoreCase);
}
```

Without a consolidator every folder is listed on its own.

### IPathTransformer

Changes the `FullPath` that is written for folders without sub-folders in the list, for example to turn a drive letter into a relative web path.

```csharp
public interface IPathTransformer
{
	string Transform(string fullPath);
}
```

```csharp
internal sealed class WebPathTransformer : IPathTransformer
{
	public string Transform(string fullPath)
		=> fullPath.StartsWith(@"N:\", StringComparison.OrdinalIgnoreCase)
			? fullPath.Substring(2).Replace('\\', '/')
			: fullPath;
}
```

Without a transformer the full paths are written unchanged.

### IBackupStrategy

Is called just before the new file is written, so an existing file can be moved out of the way. It returns the path of the most recent backup, or `null` if there is none.

```csharp
public interface IBackupStrategy
{
	string CreateBackups(string outputFilePath);
}
```

```csharp
internal sealed class SingleBackupStrategy : IBackupStrategy
{
	public string CreateBackups(string outputFilePath)
	{
		var backupPath = outputFilePath + ".old";

		if (File.Exists(outputFilePath))
		{
			File.Move(outputFilePath, backupPath, overwrite: true);
		}

		return File.Exists(backupPath) ? backupPath : null;
	}
}
```

Without a backup strategy an existing file is overwritten.

## Using all three

```csharp
var creator = new Creator(new DiscFolderConsolidator()
	, new WebPathTransformer()
	, new SingleBackupStrategy());

var (oldFileName, outFileName) = creator.Scan(new DirectoryInfo(@"C:\Videos")
	, "*.mp4,*.mkv"
	, @"C:\Videos\video-list.xml");

if (oldFileName != null)
{
	Console.WriteLine($"Compare {outFileName} with {oldFileName}");
}
```

## Output format

The file is written by `DoenaSoft.FolderList.Xml.MetaWriter`, see the readme of that package for the data model and for reading the file again.

```xml
<doc>
  <RootItem>
	<Item Name="Movies">
	  <Item Name="Action" LastWriteTime="2024-01-15T10:30:00Z">
		<FullPath>C:\Videos\Movies\Action</FullPath>
	  </Item>
	</Item>
  </RootItem>
  <!-- embedded xsl:stylesheet -->
</doc>
```

## Related

- [DoenaSoft.FolderList.Xml](https://www.nuget.org/packages/DoenaSoft.FolderList.Xml): data model, reader and writer
- [ListFolders](https://github.com/DJDoena/ListFolders): command line tool built on this library

## License

MIT License. Copyright (c) Doena Soft.
