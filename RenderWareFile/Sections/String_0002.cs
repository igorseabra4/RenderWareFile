namespace RenderWareFile.Sections;

public class String_0002 : RWSection
{
    public String_0002()
    {
        stringString = "";
    }

    public String_0002(string value)
    {
        stringString = value;
    }

    public string stringString { get; private set; }
    private byte[] padding;

    public String_0002(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.String;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;

        stringString = Shared.ReadFromZeroTerminatedString(binaryReader);
        padding = binaryReader.ReadBytes(checked((int)(startSectionPosition + sectionSize - binaryReader.BaseStream.Position)));
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.String;

        foreach (char i in stringString)
            writer.Write((byte)i);

        if (padding != null)
        {
            writer.Write((byte)(0));
            writer.Write(padding);
            return;
        }

        if (stringString.Length % 4 == 0)
            writer.Write(new byte[] { 0, 0, 0, 0 });
        if (stringString.Length % 4 == 1)
            writer.Write(new byte[] { 0, 0, 0 });
        if (stringString.Length % 4 == 2)
            writer.Write(new byte[] { 0, 0 });
        if (stringString.Length % 4 == 3)
            writer.Write((byte)(0));
    }
}
