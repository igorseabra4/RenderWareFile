using RenderWareCorpusTester;

if (args.Length != 1 && (args.Length != 3 || args[1] != "--log"))
{
    Console.Error.WriteLine("Usage: RenderWareCorpusTester <file-or-directory> [--log <report-file>]");
    return 2;
}

try
{
    string input = Path.GetFullPath(args[0]);
    string report = args.Length == 3
        ? Path.GetFullPath(args[2])
        : Path.Combine(Environment.CurrentDirectory, $"renderware-corpus-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}.log");

    FileAttributes attributes = File.GetAttributes(input);
    string[] files = (attributes & FileAttributes.Directory) != 0
        ? Directory.GetFiles(input, "*", new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = false,
            AttributesToSkip = 0
        }).OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ThenBy(path => path, StringComparer.Ordinal).ToArray()
        : [input];

    if (files.Any(path => string.Equals(Path.GetFullPath(path), report, StringComparison.OrdinalIgnoreCase)))
        throw new IOException("The report path is an input file.");

    using var stream = new FileStream(report, FileMode.Create);
    using var log = new StreamWriter(stream);
    log.WriteLine($"Input: {input}");
    log.WriteLine($"Started (UTC): {DateTime.UtcNow:O}");
    CorpusSummary summary = CorpusRunner.Run(files, log);
    log.Flush();
    Console.WriteLine($"Report: {report}");
    CorpusRunner.WriteSummary(summary, Console.Out);
    return summary.LoadFailed == 0 && summary.RewriteFailed == 0 ? 0 : 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    return 2;
}
