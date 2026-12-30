namespace RenderWareFile.Sections;

public class Frame
{
    public Matrix3x3 rotationMatrix { get; set; }
    public Vertex3 position { get; set; }
    public int parentFrame { get; set; }
    public int unknown { get; set; }

    public Frame(Matrix3x3? rotationMatrix = null, Vertex3? position = null, int parentFrame = -1, int unknown = 0)
    {
        this.rotationMatrix = rotationMatrix ?? Matrix3x3.Identity;
        this.position = position ?? new Vertex3();
        this.parentFrame = parentFrame;
        this.unknown = unknown;
    }
}

public class FrameListStruct_0001 : RWSection
{
    public Frame[] frames { get; set; }

    public FrameListStruct_0001(Frame[] frames) 
    {
        this.frames = frames;
    }
    public FrameListStruct_0001(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.Struct;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        frames = new Frame[binaryReader.ReadInt32()];
        for (int i = 0; i < frames.Length; i++)
            frames[i] = new Frame()
            {
                rotationMatrix = new Matrix3x3
                {
                    M11 = binaryReader.ReadSingle(),
                    M12 = binaryReader.ReadSingle(),
                    M13 = binaryReader.ReadSingle(),
                    M21 = binaryReader.ReadSingle(),
                    M22 = binaryReader.ReadSingle(),
                    M23 = binaryReader.ReadSingle(),
                    M31 = binaryReader.ReadSingle(),
                    M32 = binaryReader.ReadSingle(),
                    M33 = binaryReader.ReadSingle()
                },
                position = new Vertex3
                {
                    X = binaryReader.ReadSingle(),
                    Y = binaryReader.ReadSingle(),
                    Z = binaryReader.ReadSingle()
                },
                parentFrame = binaryReader.ReadInt32(),
                unknown = binaryReader.ReadInt32()
            };
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.Struct;

        writer.Write(frames.Length);
        foreach (Frame i in frames)
        {
            writer.Write(i.rotationMatrix.M11);
            writer.Write(i.rotationMatrix.M12);
            writer.Write(i.rotationMatrix.M13);
            writer.Write(i.rotationMatrix.M21);
            writer.Write(i.rotationMatrix.M22);
            writer.Write(i.rotationMatrix.M23);
            writer.Write(i.rotationMatrix.M31);
            writer.Write(i.rotationMatrix.M32);
            writer.Write(i.rotationMatrix.M33);
            writer.Write(i.position.X);
            writer.Write(i.position.Y);
            writer.Write(i.position.Z);
            writer.Write(i.parentFrame);
            writer.Write(i.unknown);
        }
    }
}