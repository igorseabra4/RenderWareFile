namespace RenderWareFile;

public abstract class RWSection
{
    public Section sectionIdentifier { get; internal set; }
    public int sectionSize { get; internal set; }
    public RWVersion renderWareVersion { get; internal set; }

    public byte[] GetBytes(int fileVersion)
    {
        List<byte> listBytes = new List<byte>();

        SetListBytes(fileVersion, ref listBytes);

        sectionSize = GetSectionSize(listBytes.Count);

        renderWareVersion = fileVersion;

        listBytes.InsertRange(0, BitConverter.GetBytes(renderWareVersion.Write()));
        listBytes.InsertRange(0, BitConverter.GetBytes(sectionSize));
        listBytes.InsertRange(0, BitConverter.GetBytes((int)sectionIdentifier));

        return listBytes.ToArray();
    }

    protected virtual int GetSectionSize(int payloadSize) => payloadSize;

    public abstract void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes);
}
