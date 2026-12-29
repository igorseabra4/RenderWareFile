namespace RenderWareFile;

[Flags]
public enum HAnimHierarchyFlags : int
{
    None = 0,
    SubHierarchy = 0x00000001,
    NoMatrices = 0x00000002,
    UpdateModellingMatrices = 0x00001000,
    UpdateLTMs = 0x00002000,
    LocalSpaceMatrices = 0x00004000,
    EarsBinding = 0x00008000,
    ShareNodeInfoData = 0x00010000,
    OwnsNodeInfoData = 0x00020000
}
