namespace RenderWareFile.Sections;

public enum WorldFlags
{
    UseTriangleStrips = 0x00000001,
    HasVertexPositions = 0x00000002,
    HasOneSetOfTextCoords = 0x00000004,
    HasVertexColors = 0x00000008,
    HasNormals = 0x00000010,
    UseLighting = 0x00000020,
    ModulateMaterialColors = 0x00000040,
    HasMultipleSetsOfTextCoords = 0x00000080,
    IsNativeGeometry = 0x01000000,
    IsNativeInstance = 0x02000000,
    FlagsMask = 0x000000FF,
    NativeFlagsMask = 0x0F000000,
    WorldSectorsOverlap = 0x40000000
}

public class WorldStruct_0001 : RWSection
{
    public int rootIsWorldSector { get; set; }
    public Vertex3 inverseOrigin { get; set; }
    public uint numTriangles { get; set; }
    public uint numVertices { get; set; }
    public uint numPlaneSectors { get; set; }
    public uint numAtomicSectors { get; set; }
    public uint colSectorSize { get; set; }
    public WorldFlags worldFlags { get; set; }
    public Vertex3 boxMaximum { get; set; }
    public Vertex3 boxMinimum { get; set; }

    public WorldStruct_0001() { }
    public WorldStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;

        if (sectionSize == 0x40)
        {
            rootIsWorldSector = binaryReader.ReadInt32();
            inverseOrigin = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
            numTriangles = binaryReader.ReadUInt32();
            numVertices = binaryReader.ReadUInt32();
            numPlaneSectors = binaryReader.ReadUInt32();
            numAtomicSectors = binaryReader.ReadUInt32();
            colSectorSize = binaryReader.ReadUInt32();
            worldFlags = (WorldFlags)binaryReader.ReadUInt32();
            boxMaximum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
            boxMinimum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
        }
        else if (sectionSize == 0x34)
        {
            rootIsWorldSector = binaryReader.ReadInt32();
            inverseOrigin = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
            boxMaximum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
            boxMinimum = boxMaximum;
            numTriangles = binaryReader.ReadUInt32();
            numVertices = binaryReader.ReadUInt32();
            numPlaneSectors = binaryReader.ReadUInt32();
            numAtomicSectors = binaryReader.ReadUInt32();
            colSectorSize = binaryReader.ReadUInt32();
            worldFlags = (WorldFlags)binaryReader.ReadUInt32();
        }

        binaryReader.BaseStream.Position = startSectionPosition + sectionSize;
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        if (fileVersion == 0x0310)
        {
            writer.Write(rootIsWorldSector);
            writer.Write(inverseOrigin.X);
            writer.Write(inverseOrigin.Y);
            writer.Write(inverseOrigin.Z);
            writer.Write(boxMaximum.X);
            writer.Write(boxMaximum.Y);
            writer.Write(boxMaximum.Z);
            writer.Write(numTriangles);
            writer.Write(numVertices);
            writer.Write(numPlaneSectors);
            writer.Write(numAtomicSectors);
            writer.Write(colSectorSize);
            writer.Write((int)worldFlags);
        }
        else
        {
            writer.Write(rootIsWorldSector);
            writer.Write(inverseOrigin.X);
            writer.Write(inverseOrigin.Y);
            writer.Write(inverseOrigin.Z);
            writer.Write(numTriangles);
            writer.Write(numVertices);
            writer.Write(numPlaneSectors);
            writer.Write(numAtomicSectors);
            writer.Write(colSectorSize);
            writer.Write((int)worldFlags);
            writer.Write(boxMaximum.X);
            writer.Write(boxMaximum.Y);
            writer.Write(boxMaximum.Z);
            writer.Write(boxMinimum.X);
            writer.Write(boxMinimum.Y);
            writer.Write(boxMinimum.Z);
        }
    }
}
