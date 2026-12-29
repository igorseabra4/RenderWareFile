using RenderWareFile;

namespace RenderWareCorpusTester;

public sealed class CorpusSummary
{
    public int Files { get; internal set; }
    public int Loaded { get; internal set; }
    public int LoadFailed { get; internal set; }
    public int Rewritten { get; internal set; }
    public int RewriteFailed { get; internal set; }
    public int Identical { get; internal set; }
    public int Different { get; internal set; }
    public int GenericTopLevel { get; internal set; }
}

public static class CorpusRunner
{
    public static CorpusSummary Run(IEnumerable<string> paths, TextWriter log)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(log);

        var previousMaterialList = Shared.MaterialList;
        bool previousShadow = ReadFileMethods.isShadow;
        bool previousCollision = ReadFileMethods.isCollision;
        try
        {
            return RunCore(paths, log);
        }
        finally
        {
            Shared.MaterialList = previousMaterialList;
            ReadFileMethods.isShadow = previousShadow;
            ReadFileMethods.isCollision = previousCollision;
        }
    }

    private static CorpusSummary RunCore(IEnumerable<string> paths, TextWriter log)
    {
        var summary = new CorpusSummary();
        foreach (string path in paths)
        {
            summary.Files++;
            byte[] original;
            RWSection[] sections;
            string[] generic;
            try
            {
                original = File.ReadAllBytes(path);
                // The native geometry parser stores its current material list globally.
                Shared.MaterialList = null;
                ReadFileMethods.isShadow = false;
                ReadFileMethods.isCollision = false;
                sections = ReadFileMethods.ReadRenderWareFile(original);
                if (sections.Length == 0)
                    throw new InvalidDataException("The file contains no RenderWare sections.");
                summary.Loaded++;
                generic = sections.OfType<GenericSection>()
                    .Select(section => $"0x{(int)section.sectionIdentifier:X8}").ToArray();
                if (generic.Length > 0)
                    summary.GenericTopLevel++;
            }
            catch (Exception ex)
            {
                summary.LoadFailed++;
                log.WriteLine($"FILE {path}");
                log.WriteLine($"  Load: FAILED\n{ex}");
                continue;
            }

            try
            {
                using var output = new MemoryStream();
                foreach (RWSection section in sections)
                {
                    byte[] data = ReadFileMethods.ExportRenderWareFile(section, section.renderWareVersion);
                    output.Write(data);
                }
                byte[] rewritten = output.ToArray();
                summary.Rewritten++;
                if (original.AsSpan().SequenceEqual(rewritten))
                {
                    summary.Identical++;
                }
                else
                {
                    summary.Different++;
                    int offset = 0;
                    int commonLength = Math.Min(original.Length, rewritten.Length);
                    while (offset < commonLength && original[offset] == rewritten[offset])
                        offset++;
                    WriteIssueHeader(log, path, generic);
                    log.WriteLine($"  Rewrite: OK; different (original {original.Length} bytes, rewritten {rewritten.Length} bytes, first difference 0x{offset:X})");
                }
            }
            catch (Exception ex)
            {
                summary.RewriteFailed++;
                WriteIssueHeader(log, path, generic);
                log.WriteLine($"  Rewrite: FAILED\n{ex}");
            }
        }

        WriteSummary(summary, log);
        return summary;
    }

    private static void WriteIssueHeader(TextWriter log, string path, string[] generic)
    {
        log.WriteLine($"FILE {path}");
        if (generic.Length > 0)
            log.WriteLine($"  Generic top-level sections (not structurally parsed): {string.Join(", ", generic)}");
    }

    public static void WriteSummary(CorpusSummary summary, TextWriter output)
    {
        output.WriteLine();
        output.WriteLine($"Files: {summary.Files}");
        output.WriteLine($"Loaded: {summary.Loaded}; load failed: {summary.LoadFailed}");
        output.WriteLine($"Rewritten: {summary.Rewritten}; rewrite failed: {summary.RewriteFailed}");
        output.WriteLine($"Byte-identical: {summary.Identical}; different: {summary.Different}");
        output.WriteLine($"Files with generic top-level sections: {summary.GenericTopLevel}");
    }
}
