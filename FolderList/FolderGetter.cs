namespace DoenaSoft.FolderList;

/// <summary>
/// Provides functionality for gathering folder information based on file search patterns.
/// </summary>
internal sealed class FolderGetter
{
    private readonly IFolderConsolidator _folderConsolidator;

    /// <summary>
    /// Initializes a new instance of the <see cref="FolderGetter"/> class.
    /// </summary>
    /// <param name="folderConsolidator">Optional folder consolidator to determine which folders should be grouped with their parent. If null, no consolidation is applied.</param>
    internal FolderGetter(IFolderConsolidator folderConsolidator = null)
    {
        _folderConsolidator = folderConsolidator;
    }

    /// <summary>
    /// Scans a directory for files matching specified patterns and collects folder information.
    /// </summary>
    /// <param name="folder">The root directory to scan.</param>
    /// <param name="searchPatterns">Comma-separated list of file patterns to search for (e.g., "*.mp4,*.avi").</param>
    /// <returns>A list of folder data containing all folders with matching files.</returns>
    internal List<FolderData> Get(DirectoryInfo folder
        , string searchPatterns)
    {
        var searchPatternList = searchPatterns.Split(',');

        var files = searchPatternList
            .SelectMany(p => folder.GetFiles(p, SearchOption.AllDirectories))
            .ToList();

        var folderInfos = this.Get(folder, files);

        return folderInfos;
    }

    private List<FolderData> Get(DirectoryInfo folder
        , IEnumerable<FileInfo> files)
    {

        var folders = files
            .Select(f => f.Directory)
            .Where(f => f.FullName != folder.FullName)
            .Distinct(new DirectoryInfoEqualityComparer());

        // Consolidated folders (e.g. "Disc 1", "Disc 2") share their parent, so their files must be combined
        var folderInfos = folders
            .Select(f => new
            {
                Target = this.GetTargetFolder(f),
                Files = GetFolderFiles(f, files),
            })
            .GroupBy(x => x.Target.FullName)
            .Select(g => new FolderData(g.First().Target, g.SelectMany(x => x.Files)))
            .OrderBy(f => f.Folder.FullName)
            .ToList();

        return folderInfos;
    }

    private DirectoryInfo GetTargetFolder(DirectoryInfo folder)
    {
        var target = _folderConsolidator?.ShouldConsolidate(folder) == true
            ? folder.Parent
            : folder;

        return target;
    }

    private static IEnumerable<FileInfo> GetFolderFiles(DirectoryInfo folder
        , IEnumerable<FileInfo> files)
        => files.Where(f => f.Directory.FullName == folder.FullName);
}