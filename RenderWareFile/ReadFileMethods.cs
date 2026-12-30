using RenderWareFile.Sections;

namespace RenderWareFile;

public static class ReadFileMethods
{
    public static bool isShadow = false;
    public static bool isCollision = false;

    public static RWSection[] ReadRenderWareFile(string fileName)
    {
        return ReadRenderWareFile(new FileStream(fileName, FileMode.Open));
    }

    public static RWSection[] ReadRenderWareFile(byte[] file)
    {
        return ReadRenderWareFile(new MemoryStream(file));
    }

    public static RWSection[] ReadRenderWareFile(Stream File)
    {
        using BinaryReader binaryReader = new BinaryReader(File);
        List<RWSection> renderWareFile = new List<RWSection>();

        while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
        {
            Section currentSection = (Section)binaryReader.ReadInt32();
            switch (currentSection)
            {
                case Section.World:
                    renderWareFile.Add(new World_000B(binaryReader));
                    break;
                case Section.Clump:
                    renderWareFile.Add(new Clump_0010(binaryReader));
                    break;
                case Section.TextureDictionary:
                    renderWareFile.Add(new TextureDictionary_0016(binaryReader));
                    break;
                default:
                    renderWareFile.Add(new GenericSection(binaryReader, currentSection));
                    break;
            }
        }
        return renderWareFile.ToArray();
    }

    public static byte[] ExportRenderWareFile(RWSection RWFile, RWVersion? version = null)
    {
        return ExportRenderWareFile([RWFile], version);
    }

    public static byte[] ExportRenderWareFile(RWSection[] RWFile, RWVersion? version = null)
    {
        return ExportRenderWareFileCore(RWFile, version);
    }

    private static byte[] ExportRenderWareFileCore(RWSection[] RWFile, RWVersion? version = null)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        foreach (RWSection i in RWFile)
            i.Write(writer, version ?? i.renderWareVersion);
        return stream.ToArray();
    }
}
