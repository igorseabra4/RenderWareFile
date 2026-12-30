namespace RenderWareFile.Sections;

public class UserDataPLG_011F : RWSection
{
    public byte[] data { get; set; }

    public int userDataType { get; set; }
    public int unknown2 { get; set; }
    public string attribute { get; set; }
    public int unknown3 { get; set; }
    public int numTriangles { get; set; }
    public Color[] collisionFlags { get; set; }
    public int unknown4 { get; set; }
    public string userData { get; set; }
    public int unknown5 { get; set; }
    public int unknown6 { get; set; }
    public int unknown7 { get; set; }

    public UserDataPLG_011F(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.UserDataPLG;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        data = binaryReader.ReadBytes(sectionSize);

        if (!ReadFileMethods.isCollision)
            return;

        binaryReader.BaseStream.Position -= sectionSize;

        userDataType = binaryReader.ReadInt32();

        if (userDataType == 0x02)
        {
            unknown2 = binaryReader.ReadInt32();
            attribute = Shared.ReadFromZeroTerminatedString(binaryReader);
            unknown3 = binaryReader.ReadInt32();
            numTriangles = binaryReader.ReadInt32();
            collisionFlags = new Color[numTriangles];
            for (int i = 0; i < numTriangles; i++)
            {
                collisionFlags[i] = new Color(binaryReader.ReadInt32());
            }
            unknown4 = binaryReader.ReadInt32();
        }

        userData = Shared.ReadFromZeroTerminatedString(binaryReader);
        unknown5 = binaryReader.ReadInt32();
        unknown6 = binaryReader.ReadInt32();
        unknown7 = binaryReader.ReadInt32();
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.UserDataPLG;

        if (!ReadFileMethods.isCollision)
        {
            writer.Write(data);
            return;
        }

        writer.Write(userDataType);
        writer.Write(unknown2);
        foreach (char i in attribute)
            writer.Write((byte)i);
        writer.Write((byte)(0));
        writer.Write(unknown3);
        writer.Write(numTriangles);
        for (int i = 0; i < numTriangles; i++)
        {
            writer.Write(collisionFlags[i].R);
            writer.Write(collisionFlags[i].G);
            writer.Write(collisionFlags[i].B);
            writer.Write(collisionFlags[i].A);
        }
        writer.Write(unknown4);
        foreach (char i in userData)
            writer.Write((byte)i);
        writer.Write((byte)0);
        writer.Write(unknown5);
        writer.Write(unknown6);
        writer.Write(unknown7);
    }
}