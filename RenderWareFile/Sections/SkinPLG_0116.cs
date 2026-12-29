using System.Numerics;

namespace RenderWareFile.Sections;

public struct SkinVertex
{
    public byte boneIndex0 { get; set; }
    public byte boneIndex1 { get; set; }
    public byte boneIndex2 { get; set; }
    public byte boneIndex3 { get; set; }
    public float weight0 { get; set; }
    public float weight1 { get; set; }
    public float weight2 { get; set; }
    public float weight3 { get; set; }

    public byte GetBoneIndex(int influence) => influence switch
    {
        0 => boneIndex0,
        1 => boneIndex1,
        2 => boneIndex2,
        3 => boneIndex3,
        _ => throw new ArgumentOutOfRangeException(nameof(influence))
    };

    public void SetBoneIndex(int influence, byte value)
    {
        switch (influence)
        {
            case 0: boneIndex0 = value; break;
            case 1: boneIndex1 = value; break;
            case 2: boneIndex2 = value; break;
            case 3: boneIndex3 = value; break;
            default: throw new ArgumentOutOfRangeException(nameof(influence));
        }
    }

    public float GetWeight(int influence) => influence switch
    {
        0 => weight0,
        1 => weight1,
        2 => weight2,
        3 => weight3,
        _ => throw new ArgumentOutOfRangeException(nameof(influence))
    };

    public void SetWeight(int influence, float value)
    {
        switch (influence)
        {
            case 0: weight0 = value; break;
            case 1: weight1 = value; break;
            case 2: weight2 = value; break;
            case 3: weight3 = value; break;
            default: throw new ArgumentOutOfRangeException(nameof(influence));
        }
    }
}

public struct SkinBone
{
    public uint unused { get; set; }
    public Matrix4x4 transform { get; set; }
}

public struct SkinBoneGroup
{
    public byte firstBone { get; set; }
    public byte numBones { get; set; }
}

public struct SkinBoneRemap
{
    public byte boneIndex { get; set; }
    public byte indices { get; set; }
}

public class SkinPLG_0116 : RWSection
{
    public static RWSection ReadSkinSection(BinaryReader binaryReader, int vertexCount, long extensionEnd)
    {
        long sectionStart = binaryReader.BaseStream.Position;
        int payloadSize = binaryReader.ReadInt32();
        long sectionEnd = sectionStart + 8L + payloadSize;
        if (payloadSize < 0 || sectionEnd > extensionEnd || sectionEnd > binaryReader.BaseStream.Length)
            throw new InvalidDataException("The SKIN plugin section extends beyond its containing geometry extension.");

        binaryReader.BaseStream.Position = sectionStart;
        try
        {
            return new SkinPLG_0116(binaryReader, vertexCount);
        }
        catch (Exception ex) when (ex is EndOfStreamException || ex is InvalidDataException || ex is OverflowException)
        {
            binaryReader.BaseStream.Position = sectionStart;
            return new GenericSection(binaryReader, Section.SkinPLG);
        }
        finally
        {
            binaryReader.BaseStream.Position = sectionEnd;
        }
    }

    private const float NativeWeightScale = 128f;

    public byte numBones { get; set; }
    public byte usedBones { get; set; }
    public byte maxVertexWeights { get; set; }
    public byte padding { get; set; }
    public int numVertices { get; private set; }
    public byte[] usedBoneIndices { get; set; } = new byte[0];
    public SkinVertex[] vertices { get; set; } = new SkinVertex[0];
    public SkinBone[] bones { get; set; } = new SkinBone[0];
    public int boneLimit { get; set; }
    public int numGroups { get; set; }
    public int numRemaps { get; set; }
    public byte[] boneRemapIndices { get; set; } = new byte[0];
    public SkinBoneGroup[] boneGroups { get; set; } = new SkinBoneGroup[0];
    public SkinBoneRemap[] boneRemaps { get; set; } = new SkinBoneRemap[0];
    public bool isNativeData { get; private set; }
    public NativeDataType nativePlatform { get; private set; }
    public RWVersion nativeRenderWareVersion { get; private set; }

    public SkinPLG_0116(int numVertices = 0)
    {
        this.numVertices = numVertices;
    }

    public SkinPLG_0116(BinaryReader binaryReader, int numVertices)
    {
        sectionIdentifier = Section.SkinPLG;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();
        this.numVertices = numVertices;

        if (sectionSize < 0)
            throw new InvalidDataException("The SKIN plugin section has a negative size.");

        long sectionEnd = binaryReader.BaseStream.Position + sectionSize;
        if (sectionEnd > binaryReader.BaseStream.Length)
            throw new EndOfStreamException("The SKIN plugin section is truncated.");

        if (IsNativeSkin(binaryReader, sectionSize))
        {
            isNativeData = true;
            ReadNativeSkin(binaryReader, sectionEnd);
        }
        else
            ReadStandardSkin(binaryReader);

        if (binaryReader.BaseStream.Position > sectionEnd)
            throw new EndOfStreamException("The SKIN plugin data extends beyond its section.");

        binaryReader.BaseStream.Position = sectionEnd;
    }

    private static bool IsNativeSkin(BinaryReader binaryReader, int payloadSize)
    {
        if (payloadSize < 16)
            return false;

        long startPosition = binaryReader.BaseStream.Position;
        try
        {
            if ((Section)binaryReader.ReadInt32() != Section.Struct || binaryReader.ReadInt32() != payloadSize - 12)
                return false;

            RWVersion version = new RWVersion(binaryReader.ReadInt32());
            NativeDataType platform = (NativeDataType)binaryReader.ReadInt32();
            return RWVersion.IsValidRange(version) && Enum.IsDefined(typeof(NativeDataType), platform);
        }
        finally
        {
            binaryReader.BaseStream.Position = startPosition;
        }
    }

    public override void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes)
    {
        sectionIdentifier = Section.SkinPLG;

        if (isNativeData)
        {
            SetNativeListBytes(listBytes);
            return;
        }

        listBytes.Add(numBones);
        listBytes.Add(usedBones);
        listBytes.Add(maxVertexWeights);
        listBytes.Add(padding);
        listBytes.AddRange(usedBoneIndices);

        foreach (SkinVertex vertex in vertices)
        {
            listBytes.Add(vertex.boneIndex0);
            listBytes.Add(vertex.boneIndex1);
            listBytes.Add(vertex.boneIndex2);
            listBytes.Add(vertex.boneIndex3);
        }

        foreach (SkinVertex vertex in vertices)
        {
            listBytes.AddRange(BitConverter.GetBytes(vertex.weight0));
            listBytes.AddRange(BitConverter.GetBytes(vertex.weight1));
            listBytes.AddRange(BitConverter.GetBytes(vertex.weight2));
            listBytes.AddRange(BitConverter.GetBytes(vertex.weight3));
        }

        foreach (SkinBone bone in bones)
        {
            if (fileVersion < (3, 7) && maxVertexWeights == 0)
                listBytes.AddRange(BitConverter.GetBytes(bone.unused));
            WriteMatrix(bone.transform, listBytes);
        }

        SetSplitDataListBytes(listBytes);
    }

    private void SetNativeListBytes(List<byte> listBytes)
    {
        listBytes.AddRange(BitConverter.GetBytes((int)Section.Struct));
        int structSizeIndex = listBytes.Count;
        listBytes.AddRange(BitConverter.GetBytes(0));
        listBytes.AddRange(BitConverter.GetBytes(nativeRenderWareVersion.Write()));
        int structDataStart = listBytes.Count;

        listBytes.AddRange(BitConverter.GetBytes((int)nativePlatform));
        listBytes.Add(numBones);
        listBytes.Add(usedBones);
        listBytes.Add(maxVertexWeights);
        listBytes.Add(padding);
        listBytes.AddRange(usedBoneIndices);

        foreach (SkinVertex vertex in vertices)
            for (int influence = 0; influence < maxVertexWeights; influence++)
                listBytes.Add(vertex.GetBoneIndex(influence));

        foreach (SkinVertex vertex in vertices)
            for (int influence = 0; influence < maxVertexWeights; influence++)
                listBytes.Add((byte)Math.Round(vertex.GetWeight(influence) * NativeWeightScale));

        foreach (SkinBone bone in bones)
            WriteGameCubeMatrix(bone.transform, listBytes);

        if (usedBones != 0)
            SetSplitDataListBytes(listBytes);

        byte[] structSize = BitConverter.GetBytes(listBytes.Count - structDataStart);
        for (int i = 0; i < structSize.Length; i++)
            listBytes[structSizeIndex + i] = structSize[i];
    }

    private void SetSplitDataListBytes(List<byte> listBytes)
    {
        listBytes.AddRange(BitConverter.GetBytes(boneLimit));
        listBytes.AddRange(BitConverter.GetBytes(numGroups));
        listBytes.AddRange(BitConverter.GetBytes(numRemaps));

        if (numGroups > 0)
        {
            listBytes.AddRange(boneRemapIndices);
            foreach (SkinBoneGroup group in boneGroups)
            {
                listBytes.Add(group.firstBone);
                listBytes.Add(group.numBones);
            }

            foreach (SkinBoneRemap remap in boneRemaps)
            {
                listBytes.Add(remap.boneIndex);
                listBytes.Add(remap.indices);
            }
        }
    }

    private void ReadStandardSkin(BinaryReader binaryReader)
    {
        numBones = binaryReader.ReadByte();
        usedBones = binaryReader.ReadByte();
        maxVertexWeights = binaryReader.ReadByte();
        padding = binaryReader.ReadByte();
        ReadUsedBoneIndices(binaryReader);

        vertices = new SkinVertex[numVertices];
        for (int i = 0; i < vertices.Length; i++)
            for (int influence = 0; influence < 4; influence++)
                vertices[i].SetBoneIndex(influence, binaryReader.ReadByte());

        for (int i = 0; i < vertices.Length; i++)
            for (int influence = 0; influence < 4; influence++)
                vertices[i].SetWeight(influence, binaryReader.ReadSingle());

        bones = new SkinBone[numBones];
        for (int i = 0; i < bones.Length; i++)
        {
            SkinBone bone = new SkinBone();
            if (renderWareVersion < (3, 7) && maxVertexWeights == 0)
                bone.unused = binaryReader.ReadUInt32();
            bone.transform = ReadMatrix(binaryReader);
            bones[i] = bone;
        }

        ReadSplitData(binaryReader);
    }

    private void ReadNativeSkin(BinaryReader binaryReader, long sectionEnd)
    {
        binaryReader.ReadInt32();
        binaryReader.ReadInt32();
        nativeRenderWareVersion = new RWVersion(binaryReader.ReadInt32());
        nativePlatform = (NativeDataType)binaryReader.ReadInt32();
        if (nativePlatform != NativeDataType.GameCube)
            throw new InvalidDataException($"Native SKIN data for {nativePlatform} is not supported.");

        numBones = binaryReader.ReadByte();
        usedBones = binaryReader.ReadByte();
        maxVertexWeights = binaryReader.ReadByte();
        padding = binaryReader.ReadByte();
        ReadUsedBoneIndices(binaryReader);

        if (maxVertexWeights > 4)
            throw new InvalidDataException("The native SKIN plugin has more than four vertex influences.");

        if (!TryResolveGameCubeLayout(binaryReader, sectionEnd, out bool hasVertexData))
            throw new InvalidDataException("The native SKIN plugin layout could not be resolved.");

        vertices = new SkinVertex[hasVertexData ? numVertices : 0];
        for (int i = 0; i < vertices.Length; i++)
            for (int influence = 0; influence < maxVertexWeights; influence++)
                vertices[i].SetBoneIndex(influence, binaryReader.ReadByte());

        for (int i = 0; i < vertices.Length; i++)
            for (int influence = 0; influence < maxVertexWeights; influence++)
                vertices[i].SetWeight(influence, binaryReader.ReadByte() / NativeWeightScale);

        bones = new SkinBone[numBones];
        for (int i = 0; i < bones.Length; i++)
            bones[i] = new SkinBone { transform = ReadGameCubeMatrix(binaryReader) };

        if (usedBones != 0)
            ReadSplitData(binaryReader);
    }

    private void ReadUsedBoneIndices(BinaryReader binaryReader)
    {
        usedBoneIndices = binaryReader.ReadBytes(usedBones);
        if (usedBoneIndices.Length != usedBones)
            throw new EndOfStreamException("The SKIN plugin has a truncated used-bone table.");
    }

    private void ReadSplitData(BinaryReader binaryReader)
    {
        boneLimit = binaryReader.ReadInt32();
        numGroups = binaryReader.ReadInt32();
        numRemaps = binaryReader.ReadInt32();
        if (numGroups < 0 || numRemaps < 0)
            throw new InvalidDataException("The SKIN plugin has invalid split-mesh counts.");

        if (numGroups > 0)
        {
            boneRemapIndices = binaryReader.ReadBytes(numBones);
            if (boneRemapIndices.Length != numBones)
                throw new EndOfStreamException("The SKIN plugin has truncated split-mesh data.");

            boneGroups = new SkinBoneGroup[numGroups];
            for (int i = 0; i < boneGroups.Length; i++)
                boneGroups[i] = new SkinBoneGroup
                {
                    firstBone = binaryReader.ReadByte(),
                    numBones = binaryReader.ReadByte()
                };

            boneRemaps = new SkinBoneRemap[numRemaps];
            for (int i = 0; i < boneRemaps.Length; i++)
                boneRemaps[i] = new SkinBoneRemap
                {
                    boneIndex = binaryReader.ReadByte(),
                    indices = binaryReader.ReadByte()
                };
        }
    }

    private bool TryResolveGameCubeLayout(BinaryReader binaryReader, long sectionEnd, out bool hasVertexData)
    {
        long matrixStart = binaryReader.BaseStream.Position;
        long vertexDataLength = (long)numVertices * maxVertexWeights * 2;
        if (vertexDataLength > 0 && MatchesGameCubeLayout(binaryReader, matrixStart + vertexDataLength, sectionEnd))
        {
            hasVertexData = true;
            return true;
        }

        hasVertexData = false;
        return MatchesGameCubeLayout(binaryReader, matrixStart, sectionEnd);
    }

    private bool MatchesGameCubeLayout(BinaryReader binaryReader, long matrixStart, long sectionEnd)
    {
        long matrixEnd = matrixStart + numBones * 64L;
        if (matrixEnd > sectionEnd)
            return false;
        if (usedBones == 0)
            return matrixEnd == sectionEnd;
        if (matrixEnd + 12 > sectionEnd)
            return false;

        long originalPosition = binaryReader.BaseStream.Position;
        try
        {
            binaryReader.BaseStream.Position = matrixEnd + 4;
            int candidateGroupCount = binaryReader.ReadInt32();
            int candidateRemapCount = binaryReader.ReadInt32();
            if (candidateGroupCount < 0 || candidateRemapCount < 0)
                return false;

            long remapLength = candidateGroupCount > 0
                ? numBones + 2L * (candidateGroupCount + candidateRemapCount)
                : 0;
            return matrixEnd + 12 + remapLength == sectionEnd;
        }
        finally
        {
            binaryReader.BaseStream.Position = originalPosition;
        }
    }

    private static Matrix4x4 ReadMatrix(BinaryReader binaryReader) => new Matrix4x4
    {
        M11 = binaryReader.ReadSingle(),
        M12 = binaryReader.ReadSingle(),
        M13 = binaryReader.ReadSingle(),
        M14 = binaryReader.ReadSingle(),
        M21 = binaryReader.ReadSingle(),
        M22 = binaryReader.ReadSingle(),
        M23 = binaryReader.ReadSingle(),
        M24 = binaryReader.ReadSingle(),
        M31 = binaryReader.ReadSingle(),
        M32 = binaryReader.ReadSingle(),
        M33 = binaryReader.ReadSingle(),
        M34 = binaryReader.ReadSingle(),
        M41 = binaryReader.ReadSingle(),
        M42 = binaryReader.ReadSingle(),
        M43 = binaryReader.ReadSingle(),
        M44 = binaryReader.ReadSingle()
    };

    private static Matrix4x4 ReadGameCubeMatrix(BinaryReader binaryReader) => new Matrix4x4
    {
        M11 = Shared.Switch(binaryReader.ReadSingle()),
        M12 = Shared.Switch(binaryReader.ReadSingle()),
        M13 = Shared.Switch(binaryReader.ReadSingle()),
        M14 = Shared.Switch(binaryReader.ReadSingle()),
        M21 = Shared.Switch(binaryReader.ReadSingle()),
        M22 = Shared.Switch(binaryReader.ReadSingle()),
        M23 = Shared.Switch(binaryReader.ReadSingle()),
        M24 = Shared.Switch(binaryReader.ReadSingle()),
        M31 = Shared.Switch(binaryReader.ReadSingle()),
        M32 = Shared.Switch(binaryReader.ReadSingle()),
        M33 = Shared.Switch(binaryReader.ReadSingle()),
        M34 = Shared.Switch(binaryReader.ReadSingle()),
        M41 = Shared.Switch(binaryReader.ReadSingle()),
        M42 = Shared.Switch(binaryReader.ReadSingle()),
        M43 = Shared.Switch(binaryReader.ReadSingle()),
        M44 = Shared.Switch(binaryReader.ReadSingle())
    };

    private static void WriteMatrix(Matrix4x4 matrix, List<byte> listBytes)
    {
        listBytes.AddRange(BitConverter.GetBytes(matrix.M11));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M12));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M13));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M14));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M21));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M22));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M23));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M24));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M31));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M32));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M33));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M34));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M41));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M42));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M43));
        listBytes.AddRange(BitConverter.GetBytes(matrix.M44));
    }

    private static void WriteGameCubeMatrix(Matrix4x4 matrix, List<byte> listBytes)
    {
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M11)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M12)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M13)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M14)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M21)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M22)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M23)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M24)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M31)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M32)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M33)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M34)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M41)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M42)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M43)));
        listBytes.AddRange(BitConverter.GetBytes(Shared.Switch(matrix.M44)));
    }
}
