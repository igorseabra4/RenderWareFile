namespace RenderWareFile.Sections;

public class Extension_0003 : RWSection
{
    public RWSection[] extensionSectionList { get; set; }

    public Extension_0003()
    {
        extensionSectionList = [];
    }

    public Extension_0003(RWSection[] extensionSectionList)
    {
        this.extensionSectionList = extensionSectionList;
    }

    public Extension_0003(BinaryReader binaryReader, int? geometryVertexCount = null)
    {
        sectionIdentifier = Section.Extension;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long CurrentPosition = binaryReader.BaseStream.Position;
        long endPosition = CurrentPosition + sectionSize;

        RWSection GetExtensionSection(Section currentSection)
        {
            switch (currentSection)
            {
                case Section.BinMeshPLG:
                    return new BinMeshPLG_050E(binaryReader);
                case Section.NativeDataPLG:
                    return new NativeDataPLG_0510(binaryReader);
                case Section.SkinPLG when geometryVertexCount.HasValue:
                    return SkinPLG_0116.ReadSkinSection(binaryReader, geometryVertexCount.Value, endPosition);
                case Section.HAnimPLG:
                    return new HAnimPLG_011E(binaryReader);
                case Section.CollisionPLG:
                {
                    binaryReader.BaseStream.Position += 8;
                    int version = binaryReader.ReadInt32();
                    binaryReader.BaseStream.Position -= 12;

                    if (version >= 0x36001)
                        return new CollisionPLG_011D(binaryReader);
                    else
                        return new CollisionPLG_011D_Pre36001(binaryReader);
                }
                case Section.UserDataPLG:
                    return new UserDataPLG_011F(binaryReader);
                case Section.MaterialEffectsPLG:
                    return new MaterialEffectsPLG_0120(binaryReader);
                default:
                    return new GenericSection(binaryReader, currentSection);
            }
        }

        var extensionSectionList = new List<RWSection>();
        while (binaryReader.BaseStream.Position < endPosition)
        {
            Section currentSection = (Section)binaryReader.ReadInt32();
            extensionSectionList.Add(GetExtensionSection(currentSection));
        }
        this.extensionSectionList = extensionSectionList.ToArray();
    }

    public override void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes)
    {
        sectionIdentifier = Section.Extension;
        
        for (int i = 0; i < extensionSectionList.Length; i++)
            listBytes.AddRange(extensionSectionList[i].GetBytes(fileVersion));
    }

    public void Add(RWSection section)
    {
        var list = extensionSectionList.ToList();
        list.Add(section);
        extensionSectionList = list.ToArray();
    }

    public void RemoveAll(Predicate<RWSection> predicate)
    {
        var list = extensionSectionList.ToList();
        list.RemoveAll(predicate);
        extensionSectionList = list.ToArray();
    }
}
