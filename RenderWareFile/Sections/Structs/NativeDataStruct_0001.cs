namespace RenderWareFile.Sections;

public class NativeDataStruct_0001 : RWSection
{
    public NativeDataType nativeDataType { get; set; }
    public NativeDataGC nativeData { get; set; }
    public NativeDataPS2 nativeDataPs2 { get; set; }

    internal int originalSectionSize { get; private set; }
    internal int originalDataLength { get; private set; }

    public NativeDataStruct_0001(BinaryReader binaryReader, int? availableSize = null)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();
        originalSectionSize = sectionSize;
        originalDataLength = availableSize.HasValue ? Math.Min(sectionSize, availableSize.Value) : sectionSize;
        if (originalDataLength < sizeof(int))
            throw new InvalidDataException("Invalid native geometry section size.");

        long nativeDataStart = binaryReader.BaseStream.Position;
        long nativeDataEnd = nativeDataStart + originalDataLength;
        if (binaryReader.BaseStream.Length < nativeDataEnd)
            throw new EndOfStreamException("Incomplete native geometry data.");

        nativeDataType = (NativeDataType)binaryReader.ReadInt32();
        switch (nativeDataType)
        {
            case NativeDataType.GameCube:
                try
                {
                    nativeData = new NativeDataGC(binaryReader, false);
                }
                catch
                {
                    binaryReader.BaseStream.Position = nativeDataStart + sizeof(int);
                    nativeData = new NativeDataGC(binaryReader, true);
                }
                break;
            case NativeDataType.PS2:
                nativeDataPs2 = new NativeDataPS2(binaryReader);
                break;
            default:
                throw new NotSupportedException($"Unsupported native geometry platform: {nativeDataType}.");
        }

        binaryReader.BaseStream.Position = nativeDataEnd;
    }

    protected override int GetSectionSize(int payloadSize)
    {
        if (originalSectionSize > originalDataLength && payloadSize == originalDataLength)
            return originalSectionSize;

        return payloadSize;
    }

    public override void SetListBytes(RWVersion fileVersion, ref List<byte> listBytes)
    {
        sectionIdentifier = Section.Struct;
        listBytes.AddRange(BitConverter.GetBytes((int)nativeDataType));

        switch (nativeDataType)
        {
            case NativeDataType.GameCube:
                listBytes.AddRange(nativeData.GetBytes());
                break;
            case NativeDataType.PS2:
                listBytes.AddRange(nativeDataPs2.GetBytes());
                break;
            default:
                throw new NotSupportedException($"Unsupported native geometry platform: {nativeDataType}.");
        }
    }
}
