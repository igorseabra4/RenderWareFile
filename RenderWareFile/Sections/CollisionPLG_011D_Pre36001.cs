namespace RenderWareFile.Sections;

public enum SectorType : ushort
{
    rpCOLLBSP_LEAF_NODE = 0x01,
    rpCOLLBSP_BRANCH_NODE = 0x02,
}

public struct RpCollBSPBranchNode
{
    public SectorAxis type { get; set; }
    public SectorType leftType { get; set; }
    public SectorType rightType { get; set; }
    public ushort leftNode { get; set; }
    public ushort rightNode { get; set; }
    public float leftValue { get; set; }
    public float rightValue { get; set; }
}

public struct RpCollBSPLeafNode
{
    public ushort firstPolygon { get; set; }
    public ushort numPolygons { get; set; }
}

public class CollisionPLG_011D_Pre36001 : RWSection
{
    public RpCollBSPBranchNode[] branchNodes { get; set; }
    public RpCollBSPLeafNode[] leafNodes { get; set; }
    public int[] triangleMap { get; set; }

    public CollisionPLG_011D_Pre36001(RpCollBSPBranchNode[] branchNodes, RpCollBSPLeafNode[] leafNodes, int[] triangleMap)
    {
        this.branchNodes = branchNodes;
        this.leafNodes = leafNodes;
        this.triangleMap = triangleMap;
    }

    public CollisionPLG_011D_Pre36001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.CollisionPLG;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        int numLeafNodes = binaryReader.ReadInt32();
        int numTriangles = binaryReader.ReadInt32();

        branchNodes = new RpCollBSPBranchNode[numLeafNodes - 1];

        for (int i = 0; i < numLeafNodes - 1; i++)
            branchNodes[i] = new RpCollBSPBranchNode
            {
                rightType = (SectorType)binaryReader.ReadByte(),
                leftType = (SectorType)binaryReader.ReadByte(),
                type = (SectorAxis)binaryReader.ReadUInt16(),

                rightNode = binaryReader.ReadUInt16(),
                leftNode = binaryReader.ReadUInt16(),

                leftValue = binaryReader.ReadSingle(),
                rightValue = binaryReader.ReadSingle()
            };

        leafNodes = new RpCollBSPLeafNode[numLeafNodes];

        for (int i = 0; i < numLeafNodes; i++)
            leafNodes[i] = new RpCollBSPLeafNode
            {
                firstPolygon = binaryReader.ReadUInt16(),
                numPolygons = binaryReader.ReadUInt16()
            };

        triangleMap = new int[numTriangles];

        for (int i = 0; i < numTriangles; i++)
            triangleMap[i] = binaryReader.ReadInt32();
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.CollisionPLG;

        writer.Write(branchNodes.Length + 1);
        writer.Write(triangleMap.Length);

        foreach (var split in branchNodes)
        {
            writer.Write((byte)split.rightType);
            writer.Write((byte)split.leftType);
            writer.Write((ushort)split.type);

            writer.Write(split.rightNode);
            writer.Write(split.leftNode);

            writer.Write(split.leftValue);
            writer.Write(split.rightValue);
        }

        foreach (var leaf in leafNodes)
        {
            writer.Write(leaf.firstPolygon);
            writer.Write(leaf.numPolygons);
        }

        foreach (var i in triangleMap)
            writer.Write(i);
    }
}
