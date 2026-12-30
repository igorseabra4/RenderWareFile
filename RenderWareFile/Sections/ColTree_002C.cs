namespace RenderWareFile.Sections;

public class ColTree_002C : RWSection
{
    public RWSection colTreeStruct { get; set; }

    public ColTree_002C() { }
    public ColTree_002C(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.ColTree;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        Section colTreeStructSection = (Section)binaryReader.ReadInt32();

        if (colTreeStructSection == Section.Struct)
            colTreeStruct = new ColTreeStruct_0001(binaryReader);
        else throw new System.Exception();
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.ColTree;

        colTreeStruct.Write(writer, fileVersion);
    }
}