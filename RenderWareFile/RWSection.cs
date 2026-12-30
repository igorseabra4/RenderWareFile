namespace RenderWareFile.Sections;

public abstract class RWSection
{
    public Section sectionIdentifier { get; internal set; }
    public int sectionSize { get; internal set; }
    public RWVersion renderWareVersion { get; internal set; }

    public byte[] GetBytes(int fileVersion)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        Write(writer, fileVersion);
        return stream.ToArray();
    }

    public void Write(BinaryWriter writer, RWVersion fileVersion)
    {
        long start = writer.BaseStream.Position;
        writer.Write(0);
        writer.Write(0);
        writer.Write(fileVersion.Write());
        long payloadStart = writer.BaseStream.Position;
        WriteData(writer, fileVersion);
        long end = writer.BaseStream.Position;
        sectionSize = GetSectionSize(checked((int)(end - payloadStart)));
        renderWareVersion = fileVersion;
        writer.BaseStream.Position = start;
        writer.Write((int)sectionIdentifier);
        writer.Write(sectionSize);
        writer.BaseStream.Position = end;
    }

    protected virtual int GetSectionSize(int payloadSize) => payloadSize;

    public abstract void WriteData(BinaryWriter writer, RWVersion fileVersion);
}
