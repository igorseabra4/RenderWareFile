namespace RenderWareFile.Sections;

public class TextureDictionaryStruct_0001 : RWSection
{
    public short textureCount { get; internal set; }
    public short deviceId { get; set; }

    public TextureDictionaryStruct_0001(short textureCount, short unknown = 0)
    {
        this.textureCount = textureCount;
        this.deviceId = unknown;
    }

    public TextureDictionaryStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        if (renderWareVersion > (3,5))
        {
            textureCount = binaryReader.ReadInt16();
            deviceId = binaryReader.ReadInt16();
        }
        else
            textureCount = (short)binaryReader.ReadUInt32();
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        if (fileVersion > (3,5))
        {
            writer.Write(textureCount);
            writer.Write(deviceId);
        }
        else
            writer.Write((int)textureCount);
    }
}