namespace RenderWareFile.Sections;

public class Split
{
    public Sector negativeSector { get; set; }
    public Sector positiveSector { get; set; }

    public Split()
    {
        negativeSector = new Sector();
        positiveSector = new Sector();
    }
}

public enum SectorAxis : byte
{
    PositiveX = 0x00,
    NegativeX = 0x01,
    PositiveY = 0x04,
    NegativeY = 0x05,
    PositiveZ = 0x08,
    NegativeZ = 0x09
}

public class Sector
{
    public SectorAxis type { get; set; }
    public byte triangleAmount { get; set; }
    public ushort referenceIndex { get; set; }
    public float splitPosition { get; set; }

    public Vertex3 Min { get; set; }
    public Vertex3 Max { get; set; }
    public List<ushort> TriangleIndexList { get; set; }

    public Sector()
    {
        TriangleIndexList = new List<ushort>();
    }
}

public class ColTreeStruct_0001 : RWSection
{
    public int useMap { get; set; }
    public Vertex3 boxMinimum { get; set; }
    public Vertex3 boxMaximum { get; set; }
    public int numTriangles { get; set; }
    public int numSplits { get; set; }

    public Split[] splitArray { get; set; }
    public ushort[] triangleArray { get; set; }

    public ColTreeStruct_0001() { }

    public ColTreeStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        useMap = binaryReader.ReadInt32();
        boxMinimum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
        boxMaximum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
        numTriangles = binaryReader.ReadInt32();
        numSplits = binaryReader.ReadInt32();

        splitArray = new Split[numSplits];

        for (int i = 0; i < numSplits; i++)
        {
            splitArray[i] = new Split
            {
                negativeSector = new Sector
                {
                    type = (SectorAxis)binaryReader.ReadByte(),
                    triangleAmount = binaryReader.ReadByte(),
                    referenceIndex = binaryReader.ReadUInt16(),
                    splitPosition = binaryReader.ReadSingle()
                },
                positiveSector = new Sector
                {
                    type = (SectorAxis)binaryReader.ReadByte(),
                    triangleAmount = binaryReader.ReadByte(),
                    referenceIndex = binaryReader.ReadUInt16(),
                    splitPosition = binaryReader.ReadSingle()
                }
            };
        }

        triangleArray = new ushort[numTriangles];

        for (int i = 0; i < numTriangles; i++)
        {
            triangleArray[i] = binaryReader.ReadUInt16();
        }
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write(useMap);
        writer.Write(boxMinimum.X);
        writer.Write(boxMinimum.Y);
        writer.Write(boxMinimum.Z);
        writer.Write(boxMaximum.X);
        writer.Write(boxMaximum.Y);
        writer.Write(boxMaximum.Z);
        writer.Write(numTriangles);
        writer.Write(numSplits);

        for (int i = 0; i < numSplits; i++)
        {
            writer.Write((byte)splitArray[i].negativeSector.type);
            writer.Write(splitArray[i].negativeSector.triangleAmount);
            writer.Write(splitArray[i].negativeSector.referenceIndex);
            writer.Write(splitArray[i].negativeSector.splitPosition);

            writer.Write((byte)splitArray[i].positiveSector.type);
            writer.Write(splitArray[i].positiveSector.triangleAmount);
            writer.Write(splitArray[i].positiveSector.referenceIndex);
            writer.Write(splitArray[i].positiveSector.splitPosition);
        }

        if (triangleArray != null)
            for (int i = 0; i < numTriangles; i++)
                writer.Write(triangleArray[i]);
    }
}