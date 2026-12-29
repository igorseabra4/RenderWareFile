namespace RenderWareFile.Sections;

public struct HAnimNode
{
    public uint nodeId { get; set; }
    public uint nodeIndex { get; set; }
    public HAnimNodeFlags flags { get; set; }
}

public class HAnimPLG_011E : RWSection
{
    public uint hAnimVersion { get; set; } = 0x00000100;
    public uint nodeId { get; set; }
    public HAnimHierarchyFlags hierarchyFlags { get; set; }
    public uint keyFrameSize { get; set; }
    public HAnimNode[] nodes { get; set; } = new HAnimNode[0];

    public HAnimPLG_011E()
    {
    }

    public HAnimPLG_011E(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.HAnimPLG;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long endPosition = binaryReader.BaseStream.Position + sectionSize;
        hAnimVersion = binaryReader.ReadUInt32();
        nodeId = binaryReader.ReadUInt32();
        uint nodeCount = binaryReader.ReadUInt32();

        if (nodeCount > 0)
        {
            hierarchyFlags = (HAnimHierarchyFlags)binaryReader.ReadUInt32();
            keyFrameSize = binaryReader.ReadUInt32();
            nodes = new HAnimNode[nodeCount];
            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i] = new HAnimNode
                {
                    nodeId = binaryReader.ReadUInt32(),
                    nodeIndex = binaryReader.ReadUInt32(),
                    flags = (HAnimNodeFlags)binaryReader.ReadUInt32()
                };
            }
        }

        binaryReader.BaseStream.Position = endPosition;
    }

    public override void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes)
    {
        sectionIdentifier = Section.HAnimPLG;

        listBytes.AddRange(BitConverter.GetBytes(hAnimVersion));
        listBytes.AddRange(BitConverter.GetBytes(nodeId));
        listBytes.AddRange(BitConverter.GetBytes((uint)nodes.Length));

        if (nodes.Length > 0)
        {
            listBytes.AddRange(BitConverter.GetBytes((uint)hierarchyFlags));
            listBytes.AddRange(BitConverter.GetBytes(keyFrameSize));
            foreach (HAnimNode node in nodes)
            {
                listBytes.AddRange(BitConverter.GetBytes(node.nodeId));
                listBytes.AddRange(BitConverter.GetBytes(node.nodeIndex));
                listBytes.AddRange(BitConverter.GetBytes((int)node.flags));
            }
        }
    }
}
