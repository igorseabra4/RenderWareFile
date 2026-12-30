namespace RenderWareFile.Sections;

public struct MorphTarget
{
    public Vertex3 sphereCenter { get; set; }
    public float radius { get; set; }
    public int hasVertices { get; set; }
    public int hasNormals { get; set; }

    public Vertex3[] vertices { get; set; }
    public Vertex3[] normals { get; set; }
}

public class GeometryStruct_0001 : RWSection
{
    public GeometryFlags geometryFlags { get; set; }
    public bool GeometryTristrip => (geometryFlags & GeometryFlags.rpGEOMETRYTRISTRIP) != 0;
    public bool GeometryPositions => (geometryFlags & GeometryFlags.rpGEOMETRYPOSITIONS) != 0;
    public bool GeometryTextured => (geometryFlags & GeometryFlags.rpGEOMETRYTEXTURED) != 0;
    public bool GeometryPrelit => (geometryFlags & GeometryFlags.rpGEOMETRYPRELIT) != 0;
    public bool GeometryNormals => (geometryFlags & GeometryFlags.rpGEOMETRYNORMALS) != 0;
    public bool GeometryLights => (geometryFlags & GeometryFlags.rpGEOMETRYLIGHTS) != 0;
    public bool GeometryModulateMaterialColor => (geometryFlags & GeometryFlags.rpGEOMETRYMODULATEMATERIALCOLOR) != 0;
    public bool GeometryTextured2 => (geometryFlags & GeometryFlags.rpGEOMETRYTEXTURED2) != 0;
    public bool GeometryNative => (geometryFlags & GeometryFlags.rpGEOMETRYNATIVE) != 0;

    public int numTriangles { get; set; }
    public int numVertices { get; set; }
    public int numMorphTargets { get; set; }

    public float ambient { get; set; }
    public float specular { get; set; }
    public float diffuse { get; set; }

    public float sphereCenterX { get; set; }
    public float sphereCenterY { get; set; }
    public float sphereCenterZ { get; set; }
    public float sphereRadius { get; set; }
    public int hasVertices { get; set; }
    public int hasNormals { get; set; }

    public Color[] vertexColors { get; set; }
    public Vertex2[] textCoords { get; set; }
    public Vertex2[] textCoords2 { get; set; }
    public Vertex2[][] additionalTextCoords { get; set; }
    public Triangle[] triangles { get; set; }
    public MorphTarget[] morphTargets { get; set; }

    public byte[] nativeExtraData { get; set; }

    public GeometryStruct_0001() { }
    public GeometryStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;

        geometryFlags = (GeometryFlags)binaryReader.ReadInt32();
        numTriangles = binaryReader.ReadInt32();
        numVertices = binaryReader.ReadInt32();
        numMorphTargets = binaryReader.ReadInt32();

        int numTexCoords = GeometryTextured ? 1 : GeometryTextured2 ? 2 : ((int)geometryFlags >> 16) & 0xFF;

        if (renderWareVersion < (3,4))
        {
            ambient = binaryReader.ReadSingle();
            specular = binaryReader.ReadSingle();
            diffuse = binaryReader.ReadSingle();
        }

        if (GeometryNative)
        {
            sphereCenterX = binaryReader.ReadSingle();
            sphereCenterY = binaryReader.ReadSingle();
            sphereCenterZ = binaryReader.ReadSingle();
            sphereRadius = binaryReader.ReadSingle();
            hasVertices = binaryReader.ReadInt32();
            hasNormals = binaryReader.ReadInt32();

            nativeExtraData = binaryReader.ReadBytes(checked((int)(startSectionPosition + sectionSize - binaryReader.BaseStream.Position)));
            return;
        }

        if (GeometryPrelit)
        {
            vertexColors = new Color[numVertices];
            for (int i = 0; i < numVertices; i++)
            {
                vertexColors[i] = new Color()
                {
                    R = binaryReader.ReadByte(),
                    G = binaryReader.ReadByte(),
                    B = binaryReader.ReadByte(),
                    A = binaryReader.ReadByte()
                };
            }
        }

        if (numTexCoords >= 1)
        {
            textCoords = new Vertex2[numVertices];
            for (int i = 0; i < numVertices; i++)
                textCoords[i] = new Vertex2()
                {
                    X = binaryReader.ReadSingle(),
                    Y = binaryReader.ReadSingle()
                };
        }

        if (numTexCoords >= 2)
        {
            textCoords2 = new Vertex2[numVertices];
            for (int i = 0; i < numVertices; i++)
                textCoords2[i] = new Vertex2()
                {
                    X = binaryReader.ReadSingle(),
                    Y = binaryReader.ReadSingle()
                };

            additionalTextCoords = new Vertex2[numTexCoords - 2][];
            for (int i = 0; i < additionalTextCoords.Length; i++)
            {
                additionalTextCoords[i] = new Vertex2[numVertices];
                for (int j = 0; j < numVertices; j++)
                    additionalTextCoords[i][j] = new Vertex2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
            }
        }

        triangles = new Triangle[numTriangles];
        for (int i = 0; i < numTriangles; i++)
        {
            triangles[i] = new Triangle()
            {
                vertex2 = binaryReader.ReadUInt16(),
                vertex1 = binaryReader.ReadUInt16(),
                materialIndex = binaryReader.ReadUInt16(),
                vertex3 = binaryReader.ReadUInt16()
            };
        }

        morphTargets = new MorphTarget[numMorphTargets];
        for (int i = 0; i < numMorphTargets; i++)
        {
            MorphTarget m = new MorphTarget
            {
                sphereCenter = new Vertex3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle()),
                radius = binaryReader.ReadSingle(),
                hasVertices = binaryReader.ReadInt32(),
                hasNormals = binaryReader.ReadInt32()
            };

            if (m.hasVertices != 0)
            {
                m.vertices = new Vertex3[numVertices];
                for (int j = 0; j < numVertices; j++)
                {
                    m.vertices[j] = new Vertex3()
                    {
                        X = binaryReader.ReadSingle(),
                        Y = binaryReader.ReadSingle(),
                        Z = binaryReader.ReadSingle()
                    };
                }
            }

            if (m.hasNormals != 0)
            {
                m.normals = new Vertex3[numVertices];
                for (int j = 0; j < numVertices; j++)
                {
                    m.normals[j] = new Vertex3()
                    {
                        X = binaryReader.ReadSingle(),
                        Y = binaryReader.ReadSingle(),
                        Z = binaryReader.ReadSingle()
                    };
                }
            }

            morphTargets[i] = m;
        }
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write((int)geometryFlags);
        writer.Write(numTriangles);
        writer.Write(numVertices);
        writer.Write(numMorphTargets);

        if (fileVersion < (3,4))
        {
            writer.Write(ambient);
            writer.Write(specular);
            writer.Write(diffuse);
        }

        if ((geometryFlags & GeometryFlags.rpGEOMETRYNATIVE) != 0)
        {
            writer.Write(sphereCenterX);
            writer.Write(sphereCenterY);
            writer.Write(sphereCenterZ);
            writer.Write(sphereRadius);
            writer.Write(hasVertices);
            writer.Write(hasNormals);
            if (nativeExtraData != null)
                writer.Write(nativeExtraData);
        }
        else
        {
            if ((geometryFlags & GeometryFlags.rpGEOMETRYPRELIT) != 0)
            {
                for (int i = 0; i < numVertices; i++)
                {
                    writer.Write((byte)(vertexColors[i].R));
                    writer.Write((byte)(vertexColors[i].G));
                    writer.Write((byte)(vertexColors[i].B));
                    writer.Write((byte)(vertexColors[i].A));
                }
            }

            int numTexCoords = GeometryTextured ? 1 : GeometryTextured2 ? 2 : ((int)geometryFlags >> 16) & 0xFF;
            if (numTexCoords >= 1)
            {
                for (int i = 0; i < numVertices; i++)
                {
                    writer.Write(textCoords[i].X);
                    writer.Write(textCoords[i].Y);
                }
            }

            if (numTexCoords >= 2)
            {
                for (int i = 0; i < numVertices; i++)
                {
                    writer.Write(textCoords2[i].X);
                    writer.Write(textCoords2[i].Y);
                }
            }

            for (int i = 2; i < numTexCoords; i++)
                for (int j = 0; j < numVertices; j++)
                {
                    writer.Write(additionalTextCoords[i - 2][j].X);
                    writer.Write(additionalTextCoords[i - 2][j].Y);
                }

            for (int i = 0; i < numTriangles; i++)
            {
                writer.Write(triangles[i].vertex2);
                writer.Write(triangles[i].vertex1);
                writer.Write(triangles[i].materialIndex);
                writer.Write(triangles[i].vertex3);
            }

            for (int i = 0; i < numMorphTargets; i++)
            {
                writer.Write(morphTargets[i].sphereCenter.X);
                writer.Write(morphTargets[i].sphereCenter.Y);
                writer.Write(morphTargets[i].sphereCenter.Z);
                writer.Write(morphTargets[i].radius);
                writer.Write(morphTargets[i].hasVertices);
                writer.Write(morphTargets[i].hasNormals);

                if (morphTargets[i].hasVertices != 0)
                {
                    for (int j = 0; j < numVertices; j++)
                    {
                        writer.Write(morphTargets[i].vertices[j].X);
                        writer.Write(morphTargets[i].vertices[j].Y);
                        writer.Write(morphTargets[i].vertices[j].Z);
                    }
                }

                if (morphTargets[i].hasNormals != 0)
                {
                    for (int j = 0; j < numVertices; j++)
                    {
                        writer.Write(morphTargets[i].normals[j].X);
                        writer.Write(morphTargets[i].normals[j].Y);
                        writer.Write(morphTargets[i].normals[j].Z);
                    }
                }
            }
        }
    }
}
