using System.Diagnostics;
using System.Reflection;
using DoenaSoft.FolderList;
using DoenaSoft.ListFolders;

Console.WriteLine($"ListFolders v{Assembly.GetExecutingAssembly().GetName().Version}");

try
{
    //var test = DoenaSoft.FolderList.Xml.Reader.Read(@"N:\Drive3\AudioBooks\AudioBooks.xml");

    if (args?.Length == 3)
    {
        var rootFolderName = args[0];
        var searchPatterns = args[1];
        var outputFileName = args[2];

        var errors = ValidateArguments(rootFolderName
            , searchPatterns
            , outputFileName);

        if (errors.Count == 0)
        {
            var rootFolder = new DirectoryInfo(rootFolderName);

            Scan(rootFolder
                , searchPatterns
                , outputFileName);
        }
        else
        {
            ShowErrors(errors);
        }
    }
    else
    {
        ShowUsage(args?.Length ?? 0);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.StackTrace);
    Console.ReadLine();
}
finally
{
    //Console.WriteLine("Press <Enter> to exit.");
}

static List<string> ValidateArguments(string rootFolder
    , string searchPatterns
    , string outputFileName)
{
    var errors = new List<string>();

    ValidateRootFolder(rootFolder, errors);

    ValidateSearchPatterns(searchPatterns, errors);

    ValidateOutputFileName(outputFileName, errors);

    return errors;
}

static void ValidateRootFolder(string rootFolder, List<string> errors)
{
    if (string.IsNullOrWhiteSpace(rootFolder))
    {
        errors.Add("<root-folder> must not be empty.");
    }
    else if (!Directory.Exists(rootFolder))
    {
        errors.Add($"<root-folder> '{rootFolder}' does not exist or is not a folder.");
    }
}

static void ValidateSearchPatterns(string searchPatterns, List<string> errors)
{
    if (string.IsNullOrWhiteSpace(searchPatterns))
    {
        errors.Add("<search-patterns> must not be empty.");
    }
    else if (searchPatterns.Split(',').Any(string.IsNullOrWhiteSpace))
    {
        errors.Add($"<search-patterns> '{searchPatterns}' contains an empty pattern (check for leading, trailing or doubled commas).");
    }
}

static void ValidateOutputFileName(string outputFileName, List<string> errors)
{
    if (string.IsNullOrWhiteSpace(outputFileName))
    {
        errors.Add("<output-file> must not be empty.");

        return;
    }

    if (Directory.Exists(outputFileName))
    {
        errors.Add($"<output-file> '{outputFileName}' is a folder, not a file.");

        return;
    }

    if (outputFileName.IndexOfAny(Path.GetInvalidPathChars()) >= 0
        || Path.GetFileName(outputFileName).IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
    {
        errors.Add($"<output-file> '{outputFileName}' contains characters that are not allowed in a file path.");

        return;
    }

    try
    {
        var outputFolder = Path.GetDirectoryName(Path.GetFullPath(outputFileName));

        if (outputFolder != null && !Directory.Exists(outputFolder))
        {
            errors.Add($"The folder of <output-file> '{outputFolder}' does not exist.");
        }
    }
    catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
    {
        errors.Add($"<output-file> '{outputFileName}' is not a valid path: {ex.Message}");
    }
}

static void ShowErrors(List<string> errors)
{
    Environment.ExitCode = 1;

    Console.WriteLine("Invalid arguments:");

    foreach (var error in errors)
    {
        Console.WriteLine($"  - {error}");
    }

    Console.WriteLine();

    PrintUsage();
}

static void ShowUsage(int argumentCount)
{
    Environment.ExitCode = 1;

    Console.WriteLine($"Expected 3 arguments, but got {argumentCount}.");
    Console.WriteLine();

    PrintUsage();
}

static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  ListFolders <root-folder> <search-patterns> <output-file>");
    Console.WriteLine();
    Console.WriteLine("Arguments:");
    Console.WriteLine("  <root-folder>      The folder to scan recursively.");
    Console.WriteLine("  <search-patterns>  Comma-separated file patterns to look for, e.g. \"*.mp4,*.mkv\".");
    Console.WriteLine("  <output-file>      The path of the XML file to create.");
    Console.WriteLine();
    Console.WriteLine("Example:");
    Console.WriteLine("  ListFolders \"C:\\Videos\" \"*.mp4,*.mkv\" \"C:\\Output\\video-list.xml\"");
    Console.WriteLine();
    Console.WriteLine("Put arguments that contain spaces in double quotes.");
}

static void Scan(DirectoryInfo folder, string searchPatterns, string outputFileName)
{
    Console.WriteLine($"Listing '{folder.FullName}' ('{searchPatterns}') to '{outputFileName}'");

    var creator = new Creator(new MultiDiscFolderConsolidator()
        , new NetworkPathTransformer()
        , new TwoLevelBackupStrategy());

    var (oldFileName, outFileName) = creator.Scan(folder, searchPatterns, outputFileName);

    if (File.Exists(oldFileName))
    {
        StartBeyondCompare(oldFileName, outFileName);
    }
}

static void StartBeyondCompare(string oldFileName, string outFileName)
{
    var bc5 = @"C:\Program Files\Beyond Compare 5\BCompare.exe";

    if (File.Exists(bc5))
    {
        var psi = new ProcessStartInfo(bc5);

        psi.ArgumentList.Add(outFileName);
        psi.ArgumentList.Add(oldFileName);

        var process = new Process()
        {
            StartInfo = psi,
        };

        process.Start();
    }
}