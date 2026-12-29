namespace RenderWareFile;

[Flags]
public enum HAnimNodeFlags : int
{
    None = 0,
    PopParentMatrix = 0x00000001,
    PushParentMatrix = 0x00000002
}
