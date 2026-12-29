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
    // RenderWare stores three signed bytes and one padding byte per world normal.
    public byte[] packedNormals { get; set; } = [];

    public static byte[] PackNormals(Vertex3[] normals)
    {
        static byte Pack(float value) => unchecked((byte)(sbyte)MathF.Round(Math.Clamp(value, -1f, 1f) * 127f));

        byte[] result = new byte[4 * normals.Length];
        for (int i = 0; i < normals.Length; i++)
        {
            result[4 * i] = Pack(normals[i].X);
            result[4 * i + 1] = Pack(normals[i].Y);
            result[4 * i + 2] = Pack(normals[i].Z);
        }
        return result;
    }

    public Color[] colorArray { get; set; }
    public Vertex2[] uvArray { get; set; }
    public Triangle[] triangleArray { get; set; }

    public bool isNativeData { get; internal set; } = false;
    private bool? collisionLayout;
    private bool? shadowLayout;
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

            if (twoVcolorArrays) packedNormals = binaryReader.ReadBytes(4 * numVertices);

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

    public override void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes)
    {
        sectionIdentifier = Section.Struct;

        listBytes.AddRange(BitConverter.GetBytes(matListWindowBase));
        listBytes.AddRange(BitConverter.GetBytes(numTriangles));
        listBytes.AddRange(BitConverter.GetBytes(numVertices));
        listBytes.AddRange(BitConverter.GetBytes(boxMaximum.X));
        listBytes.AddRange(BitConverter.GetBytes(boxMaximum.Y));
        listBytes.AddRange(BitConverter.GetBytes(boxMaximum.Z));
        listBytes.AddRange(BitConverter.GetBytes(boxMinimum.X));
        listBytes.AddRange(BitConverter.GetBytes(boxMinimum.Y));
        listBytes.AddRange(BitConverter.GetBytes(boxMinimum.Z));
        listBytes.AddRange(BitConverter.GetBytes(collSectorPresent));
        listBytes.AddRange(BitConverter.GetBytes(unused));

        if (isNativeData)
            return;

        for (int i = 0; i < vertexArray.Length; i++)
        {
            listBytes.AddRange(BitConverter.GetBytes(vertexArray[i].X));
            listBytes.AddRange(BitConverter.GetBytes(vertexArray[i].Y));
            listBytes.AddRange(BitConverter.GetBytes(vertexArray[i].Z));
        }

        if (!(collisionLayout ?? ReadFileMethods.isCollision))
        {
            if (packedNormals.Length != 0 && packedNormals.Length != 4 * numVertices)
                throw new InvalidDataException("BSP normal count must match the vertex count.");
            listBytes.AddRange(packedNormals);
            for (int i = 0; i < colorArray.Length; i++)
            {
                listBytes.Add(colorArray[i].R);
                listBytes.Add(colorArray[i].G);
                listBytes.Add(colorArray[i].B);
                listBytes.Add(colorArray[i].A);
            }

            for (int i = 0; i < uvArray.Length; i++)
            {
                listBytes.AddRange(BitConverter.GetBytes(uvArray[i].X));
                listBytes.AddRange(BitConverter.GetBytes(uvArray[i].Y));
            }
        }

        if (precedingTriangles != null)
            listBytes.AddRange(precedingTriangles);

        if (shadowLayout ?? ReadFileMethods.isShadow)
            for (int i = 0; i < triangleArray.Length; i++)
            {
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex1));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex2));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex3));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].materialIndex));
            }
        else
            for (int i = 0; i < triangleArray.Length; i++)
            {
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].materialIndex));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex1));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex2));
                listBytes.AddRange(BitConverter.GetBytes(triangleArray[i].vertex3));
            }
    }
}
