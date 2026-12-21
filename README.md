# ListFolders

ListFolders scans a directory tree for files that match one or more search patterns and writes the folders that contain them to a hierarchical XML file. The XML file can be opened in a browser, because it carries an embedded XSLT stylesheet that renders it as a nested list.

The repository contains the command line tool and the two NuGet packages it is built on.

## Projects

| Project | Type | Target | Description |
|---|---|---|---|
| `ListFolders` | Console app | net10.0 | Command line tool |
| `FolderList` | NuGet package [DoenaSoft.FolderList](https://www.nuget.org/packages/DoenaSoft.FolderList) | netstandard2.0, net10.0 | Scanning and XML generation logic |
| `FolderList.Xml` | NuGet package [DoenaSoft.FolderList.Xml](https://www.nuget.org/packages/DoenaSoft.FolderList.Xml) | netstandard2.0, net10.0 | XML data model, reader and writer |
| `FolderList.Tests` | MSTest project | net10.0 | Unit tests |

Dependencies between the projects:

```
ListFolders --> FolderList --> FolderList.Xml --> DoenaSoft.ToolBox (NuGet)
FolderList.Tests --> FolderList
```

See the readme in the `FolderList` and `FolderList.Xml` folders for the API of each package.

## Command line tool

```
ListFolders <root-folder> <search-patterns> <output-file>
```

| Argument | Description |
|---|---|
| `<root-folder>` | The folder that is scanned recursively |
| `<search-patterns>` | Comma-separated file patterns, e.g. `"*.mp4,*.mkv"` |
| `<output-file>` | The XML file to create |

Put arguments that contain spaces in double quotes. Example:

```
ListFolders "C:\Videos" "*.mp4,*.mkv" "C:\Videos\video-list.xml"
```

What the tool does:

- Every folder below the root folder that contains at least one matching file is listed. Files directly in the root folder are ignored.
- Folders whose name starts with `cd `, `disc ` or `part ` (for example `Disc 1`, `Disc 2`) are merged into their parent folder.
- Each listed folder gets the last write time (UTC) of its newest matching file.
- Paths on drive `N:\` are written as `/Folder/Sub/` instead of `N:\Folder\Sub`.
- An existing output file is kept as `<output-file>.old`, and a previous `.old` file becomes `.old.old`.
- If a previous file exists and Beyond Compare 5 is installed at `C:\Program Files\Beyond Compare 5\BCompare.exe`, the new and the old file are opened side by side.

Invalid or missing arguments are reported together with the usage text, and the exit code is 1.

These behaviors belong to the tool. The `FolderList` package leaves them to the caller through three interfaces, which the tool implements in `MultiDiscFolderConsolidator`, `NetworkPathTransformer` and `TwoLevelBackupStrategy`.

## Output format

```xml
<?xml version="1.0" encoding="utf-8"?>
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

The actual file also contains an `xml-stylesheet` instruction and the stylesheet itself. Only folders without sub-folders in the list carry a `FullPath`.

## Build and test

Requires the .NET 10 SDK and Windows (the scanner works with backslash paths).

```
dotnet build
dotnet test
```

The version of the `ListFolders` executable is the build time in the format `yyyy.MM.dd.HHmm`.

## NuGet packages

The two packages are published to nuget.org by the GitHub Actions workflows in `.github\workflows`. The `RepositoryUrl` must be set in the `.csproj` of each package for that to work.

## License

MIT License. Copyright (c) Doena Soft.

## Links

- [GitHub repository](https://github.com/DJDoena/ListFolders)
