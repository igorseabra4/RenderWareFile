namespace RenderWareFile.Sections;

public class GenericSection : RWSection
{
    public byte[] data { get; set; }

    public GenericSection(BinaryReader binaryReader, Section section)
    {
        sectionIdentifier = section;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        data = binaryReader.ReadBytes(sectionSize);
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        writer.Write(data);
    }
}
