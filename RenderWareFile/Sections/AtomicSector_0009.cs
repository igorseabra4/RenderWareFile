namespace RenderWareFile.Sections;

public class AtomicSector_0009 : RWSection
{
    public AtomicSectorStruct_0001 atomicSectorStruct { get; set; }
    public Extension_0003 atomicSectorExtension { get; set; }

    public AtomicSector_0009() { }
    public AtomicSector_0009(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.AtomicSector;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;

        Section atomicStructSection = (Section)binaryReader.ReadInt32();
        if (atomicStructSection != Section.Struct) throw new Exception();
        atomicSectorStruct = new AtomicSectorStruct_0001(binaryReader);

        Section atomicExtensionSection = (Section)binaryReader.ReadInt32();
        if (atomicExtensionSection != Section.Extension) throw new Exception();
        atomicSectorExtension = new Extension_0003(binaryReader);

        binaryReader.BaseStream.Position = startSectionPosition + sectionSize;
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.AtomicSector;

        atomicSectorStruct.Write(writer, fileVersion);
        atomicSectorExtension.Write(writer, fileVersion);
    }
}
