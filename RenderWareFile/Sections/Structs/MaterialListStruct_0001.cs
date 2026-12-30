namespace RenderWareFile.Sections;

public class MaterialListStruct_0001 : RWSection
{
    public int materialCount { get; internal set; }

    public MaterialListStruct_0001(int materialCount)
    {
        sectionIdentifier = Section.Struct;
        this.materialCount = materialCount;
    }

    public MaterialListStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        materialCount = binaryReader.ReadInt32();
        for (int i = 0; i < materialCount; i++)
        {
            binaryReader.ReadInt32();
        }
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write(materialCount);
        for (int i = 0; i < materialCount; i++)
        {
            writer.Write(-1);
        }
    }
}
