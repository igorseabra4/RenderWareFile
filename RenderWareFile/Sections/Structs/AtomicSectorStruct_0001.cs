namespace RenderWareFile.Sections;

public class AtomicSectorStruct_0001 : RWSection
{
    public int matListWindowBase { get; set; }
    public int numTriangles { get; set; }
    public int numVertices { get; set; }
    public Vertex3 boxMaximum { get; set; }
    public Vertex3 boxMinimum { get; set; }
    public int collSectorPresent { get; set; }
    public int unused { get; set; }

    public Vertex3[] vertexArray { get; set; }
    public Color[] colorArray { get; set; }
    public Vertex2[] uvArray { get; set; }
    public Triangle[] triangleArray { get; set; }

    public bool isNativeData { get; internal set; } = false;
    private bool? collisionLayout;
    private bool? shadowLayout;
    private byte[] precedingColors;
    private byte[] precedingTriangles;

    public AtomicSectorStruct_0001() { }
    public AtomicSectorStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;
        collisionLayout = ReadFileMethods.isCollision;
        shadowLayout = ReadFileMethods.isShadow;

        matListWindowBase = binaryReader.ReadInt32();
        numTriangles = binaryReader.ReadInt32();
        numVertices = binaryReader.ReadInt32();
        boxMaximum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
        boxMinimum = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
        collSectorPresent = binaryReader.ReadInt32();
        unused = binaryReader.ReadInt32();

        if (binaryReader.BaseStream.Position == startSectionPosition + sectionSize && (numVertices != 0 || numTriangles != 0))
        {
            isNativeData = true;
            return;
        }

        binaryReader.BaseStream.Position = startSectionPosition + 11 * 4;

        vertexArray = new Vertex3[numVertices];
        for (int i = 0; i < numVertices; i++)
        {
            vertexArray[i].X = binaryReader.ReadSingle();
            vertexArray[i].Y = binaryReader.ReadSingle();
            vertexArray[i].Z = binaryReader.ReadSingle();
        }

        binaryReader.BaseStream.Position = startSectionPosition + 11 * 4 + 12 * numVertices;

        long triangleStart = startSectionPosition + sectionSize - 8L * numTriangles;
        if (!collisionLayout.Value && binaryReader.BaseStream.Position + 12L * numVertices > triangleStart)
            collisionLayout = true;

        if (!collisionLayout.Value)
        {
            int supposedTotalSectionLenght = (11 * 4) + (12 + 4 + 8) * numVertices + 8 * numTriangles;
            bool twoVcolorArrays = false;

            if (sectionSize - supposedTotalSectionLenght == numVertices * 4) twoVcolorArrays = true;
            else if (sectionSize - supposedTotalSectionLenght == numVertices * 12) twoVcolorArrays = true;

            if (twoVcolorArrays) precedingColors = binaryReader.ReadBytes(4 * numVertices);

            colorArray = new Color[numVertices];
            for (int i = 0; i < numVertices; i++)
            {
                colorArray[i].R = binaryReader.ReadByte();
                colorArray[i].G = binaryReader.ReadByte();
                colorArray[i].B = binaryReader.ReadByte();
                colorArray[i].A = binaryReader.ReadByte();
            }

            if (twoVcolorArrays)
                binaryReader.BaseStream.Position = startSectionPosition + 11 * 4 + 20 * numVertices;
            else
                binaryReader.BaseStream.Position = startSectionPosition + 11 * 4 + 16 * numVertices;

            uvArray = new Vertex2[numVertices];
            for (int i = 0; i < numVertices; i++)
            {
                uvArray[i].X = binaryReader.ReadSingle();
                uvArray[i].Y = binaryReader.ReadSingle();
            }
        }

        if (binaryReader.BaseStream.Position < triangleStart)
            precedingTriangles = binaryReader.ReadBytes(checked((int)(triangleStart - binaryReader.BaseStream.Position)));
        binaryReader.BaseStream.Position = startSectionPosition + sectionSize - 8 * numTriangles;

        if (shadowLayout.Value)
        {
            // shadow
            triangleArray = new Triangle[numTriangles];
            for (int i = 0; i < numTriangles; i++)
            {
                triangleArray[i].vertex1 = binaryReader.ReadUInt16();
                triangleArray[i].vertex2 = binaryReader.ReadUInt16();
                triangleArray[i].vertex3 = binaryReader.ReadUInt16();
                triangleArray[i].materialIndex = binaryReader.ReadUInt16();
            }
        }
        else
        {
            // heroes
            triangleArray = new Triangle[numTriangles];
            for (int i = 0; i < numTriangles; i++)
            {
                triangleArray[i].materialIndex = binaryReader.ReadUInt16();
                triangleArray[i].vertex1 = binaryReader.ReadUInt16();
                triangleArray[i].vertex2 = binaryReader.ReadUInt16();
                triangleArray[i].vertex3 = binaryReader.ReadUInt16();
            }
        }

        binaryReader.BaseStream.Position = startSectionPosition + sectionSize;
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write(matListWindowBase);
        writer.Write(numTriangles);
        writer.Write(numVertices);
        writer.Write(boxMaximum.X);
        writer.Write(boxMaximum.Y);
        writer.Write(boxMaximum.Z);
        writer.Write(boxMinimum.X);
        writer.Write(boxMinimum.Y);
        writer.Write(boxMinimum.Z);
        writer.Write(collSectorPresent);
        writer.Write(unused);

        if (isNativeData)
            return;

        for (int i = 0; i < vertexArray.Length; i++)
        {
            writer.Write(vertexArray[i].X);
            writer.Write(vertexArray[i].Y);
            writer.Write(vertexArray[i].Z);
        }

        if (!(collisionLayout ?? ReadFileMethods.isCollision))
        {
            if (precedingColors != null)
                writer.Write(precedingColors);
            for (int i = 0; i < colorArray.Length; i++)
            {
                writer.Write(colorArray[i].R);
                writer.Write(colorArray[i].G);
                writer.Write(colorArray[i].B);
                writer.Write(colorArray[i].A);
            }

            for (int i = 0; i < uvArray.Length; i++)
            {
                writer.Write(uvArray[i].X);
                writer.Write(uvArray[i].Y);
            }
        }

        if (precedingTriangles != null)
            writer.Write(precedingTriangles);

        if (shadowLayout ?? ReadFileMethods.isShadow)
            for (int i = 0; i < triangleArray.Length; i++)
            {
                writer.Write(triangleArray[i].vertex1);
                writer.Write(triangleArray[i].vertex2);
                writer.Write(triangleArray[i].vertex3);
                writer.Write(triangleArray[i].materialIndex);
            }
        else
            for (int i = 0; i < triangleArray.Length; i++)
            {
                writer.Write(triangleArray[i].materialIndex);
                writer.Write(triangleArray[i].vertex1);
                writer.Write(triangleArray[i].vertex2);
                writer.Write(triangleArray[i].vertex3);
            }
    }
}
