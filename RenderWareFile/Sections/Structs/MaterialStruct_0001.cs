namespace RenderWareFile.Sections;

public class MaterialStruct_0001 : RWSection
{
    public int unusedFlags;
    public Color color;
    public int unusedInt2;
    public int isTextured;
    public float ambient;
    public float specular;
    public float diffuse;

    public MaterialStruct_0001() { }
    public MaterialStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        unusedFlags = binaryReader.ReadInt32();
        byte R = binaryReader.ReadByte();
        byte G = binaryReader.ReadByte();
        byte B = binaryReader.ReadByte();
        byte A = binaryReader.ReadByte();
        color = new Color() { R = R, G = G, B = B, A = A };
        unusedInt2 = binaryReader.ReadInt32();
        isTextured = binaryReader.ReadInt32();
        ambient = binaryReader.ReadSingle();
        specular = binaryReader.ReadSingle();
        diffuse = binaryReader.ReadSingle();
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write(unusedFlags);
        writer.Write((int)color);
        writer.Write(unusedInt2);
        writer.Write(isTextured);
        writer.Write(ambient);
        writer.Write(specular);
        writer.Write(diffuse);
    }
}