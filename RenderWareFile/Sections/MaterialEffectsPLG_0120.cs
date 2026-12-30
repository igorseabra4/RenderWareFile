namespace RenderWareFile.Sections;

public class MaterialEffectBumpMap : MaterialEffect
{
    public float Intensity { get; set; }
    public bool ContainsBumpMap
    {
        get => BumpMapTexture != null;
        set
        {
            if (value)
                BumpMapTexture = new Texture_0006();
            else
                BumpMapTexture = null;
        }
    }
    public bool ContainsHeightMap
    {
        get => HeightMapTexture != null;
        set
        {
            if (value)
                HeightMapTexture = new Texture_0006();
            else
                HeightMapTexture = null;
        }
    }

    public Texture_0006 BumpMapTexture { get; set; }
    public Texture_0006 HeightMapTexture { get; set; }

    public MaterialEffectBumpMap() { }
    public MaterialEffectBumpMap(BinaryReader binaryReader)
    {
        Intensity = binaryReader.ReadSingle();

        bool ContainsBumpMap = binaryReader.ReadInt32() != 0;
        if (ContainsBumpMap)
        {
            Section textureSection = (Section)binaryReader.ReadInt32();
            if (textureSection != Section.Texture) throw new Exception();
            BumpMapTexture = new Texture_0006(binaryReader);
        }

        bool ContainsHeightMap = binaryReader.ReadInt32() != 0;
        if (ContainsHeightMap)
        {
            Section textureSection = (Section)binaryReader.ReadInt32();
            if (textureSection != Section.Texture) throw new Exception();
            HeightMapTexture = new Texture_0006(binaryReader);
        }
    }

    public override void Write(BinaryWriter writer, RWVersion fileVersion)
    {
        writer.Write((int)MaterialEffectType.BumpMap);
        writer.Write(Intensity);
        writer.Write(BumpMapTexture == null ? 0 : 1);
        if (BumpMapTexture != null)
            BumpMapTexture.Write(writer, fileVersion);
        writer.Write(HeightMapTexture == null ? 0 : 1);
        if (HeightMapTexture != null)
            HeightMapTexture.Write(writer, fileVersion);
    }
}

public class MaterialEffectEnvironmentMap : MaterialEffect
{
    public float ReflectionCoefficient { get; set; }
    public bool UseFrameBufferAlphaChannel { get; set; }
    public Texture_0006 EnvironmentMapTexture { get; set; }

    public MaterialEffectEnvironmentMap()
    {
        EnvironmentMapTexture = new Texture_0006();
    }

    public MaterialEffectEnvironmentMap(BinaryReader binaryReader)
    {
        ReflectionCoefficient = binaryReader.ReadSingle();
        UseFrameBufferAlphaChannel = binaryReader.ReadInt32() != 0;
        bool ContainsEnvironmentMap = binaryReader.ReadInt32() != 0;
        if (ContainsEnvironmentMap)
        {
            Section textureSection = (Section)binaryReader.ReadInt32();
            if (textureSection != Section.Texture) throw new Exception();
            EnvironmentMapTexture = new Texture_0006(binaryReader);
        }
    }

    public override void Write(BinaryWriter writer, RWVersion fileVersion)
    {
        writer.Write((int)MaterialEffectType.EnvironmentMap);
        writer.Write(ReflectionCoefficient);
        writer.Write(UseFrameBufferAlphaChannel ? 1 : 0);

        writer.Write(EnvironmentMapTexture == null ? 0 : 1);
        if (EnvironmentMapTexture != null)
            EnvironmentMapTexture.Write(writer, fileVersion);
    }
}

public enum BlendFactorType : int
{
    None = 0x00,
    Zero = 0x01,
    One = 0x02,
    SourceColor = 0x03,
    InverseSourceColor = 0x04,
    SourceAlpha = 0x05,
    InverseSourceAlpha = 0x06,
    DestinationAlpha = 0x07,
    InverseDestinationAlpha = 0x08,
    DestinationColor = 0x09,
    InverseDestinationColor = 0x0A,
    SourceAlphaSaturated = 0x0B
}

public class MaterialEffectDualTextures : MaterialEffect
{
    public BlendFactorType SourceBlendMode { get; set; }
    public BlendFactorType DestBlendMode { get; set; }
    public bool ContainsTexture
    {
        get => Texture != null;
        set
        {
            if (value && Texture == null)
                Texture = new Texture_0006();
            if (!value && Texture != null)
                Texture = null;
        }
    }
    public Texture_0006 Texture { get; set; }

    public MaterialEffectDualTextures()
    {
        Texture = new Texture_0006();
    }

    public MaterialEffectDualTextures(BinaryReader binaryReader)
    {
        SourceBlendMode = (BlendFactorType)binaryReader.ReadInt32();
        DestBlendMode = (BlendFactorType)binaryReader.ReadInt32();

        bool ContainsTexture = binaryReader.ReadInt32() != 0;
        if (ContainsTexture)
        {
            Section textureSection = (Section)binaryReader.ReadInt32();
            if (textureSection != Section.Texture) throw new Exception();
            Texture = new Texture_0006(binaryReader);
        }
    }

    public override void Write(BinaryWriter writer, RWVersion fileVersion)
    {
        writer.Write((int)MaterialEffectType.DualTextures);
        writer.Write((int)SourceBlendMode);
        writer.Write((int)DestBlendMode);

        writer.Write(Texture == null ? 0 : 1);
        if (Texture != null)
            Texture.Write(writer, fileVersion);

    }
}

public class MaterialEffectUvTransformation : MaterialEffect
{
    public MaterialEffectUvTransformation()
    {
    }

    public override void Write(BinaryWriter writer, RWVersion fileVersion)
    {
        writer.Write((int)MaterialEffectType.UvTransformation);
    }
}

public abstract class MaterialEffect
{
    public abstract void Write(BinaryWriter writer, RWVersion fileVersion);
}

public enum MaterialEffectType
{
    NoEffect = 0,
    BumpMap = 1,
    EnvironmentMap = 2,
    BumpEnvironmentMap = 3,
    DualTextures = 4,
    UvTransformation = 5,
    DualTexturesUvTransformation = 6
}

public class MaterialEffectsPLG_0120 : RWSection
{
    public MaterialEffectType value { get; set; }

    public MaterialEffectType MaterialEffectType
    {
        get => value;
        set
        {
            if (value == MaterialEffectType.BumpMap || value == MaterialEffectType.BumpEnvironmentMap)
                materialEffect1 = new MaterialEffectBumpMap();
            else if (value == MaterialEffectType.EnvironmentMap)
                materialEffect1 = new MaterialEffectEnvironmentMap();
            else if (value == MaterialEffectType.DualTextures || value == MaterialEffectType.DualTexturesUvTransformation)
                materialEffect1 = new MaterialEffectDualTextures();
            else if (value == MaterialEffectType.UvTransformation)
                materialEffect1 = new MaterialEffectUvTransformation();
            else
                materialEffect1 = null;

            if (value == MaterialEffectType.BumpEnvironmentMap)
                materialEffect2 = new MaterialEffectEnvironmentMap();
            else if (value == MaterialEffectType.DualTexturesUvTransformation)
                materialEffect2 = new MaterialEffectUvTransformation();
            else
                materialEffect2 = null;

            this.value = value;
        }
    }
    public MaterialEffect materialEffect1 { get; set; }
    public MaterialEffect materialEffect2 { get; set; }
    public bool isAtomicExtension { get; set; } = false;

    public MaterialEffectsPLG_0120() { }
    public MaterialEffectsPLG_0120(BinaryReader binaryReader)
    {
        sectionIdentifier = Section.MaterialEffectsPLG;
        sectionSize = binaryReader.ReadInt32();
        renderWareVersion = (RWVersion)binaryReader.ReadInt32();

        long startSectionPosition = binaryReader.BaseStream.Position;

        value = (MaterialEffectType)binaryReader.ReadInt32();

        if (binaryReader.BaseStream.Position == startSectionPosition + sectionSize)
        {
            isAtomicExtension = true;
            return;
        }

        for (int i = 0; i < 2; i++)
        {
            MaterialEffect mEffect;
            MaterialEffectType locValue = (MaterialEffectType)binaryReader.ReadInt32();
            switch (locValue)
            {
                case MaterialEffectType.BumpMap:
                    mEffect = new MaterialEffectBumpMap(binaryReader); break;
                case MaterialEffectType.EnvironmentMap:
                    mEffect = new MaterialEffectEnvironmentMap(binaryReader); break;
                case MaterialEffectType.DualTextures:
                    mEffect = new MaterialEffectDualTextures(binaryReader); break;
                case MaterialEffectType.UvTransformation:
                    mEffect = new MaterialEffectUvTransformation(); break;
                case MaterialEffectType.NoEffect:
                    mEffect = null; break;
                default:
                    throw new Exception();
            }
            switch (i)
            {
                case 0:
                    materialEffect1 = mEffect;
                    break;
                case 1:
                    materialEffect2 = mEffect;
                    break;
            }
        }
    }

    public override void WriteData(BinaryWriter writer, RWVersion fileVersion)
    {
        sectionIdentifier = Section.MaterialEffectsPLG;

        if (isAtomicExtension)
            writer.Write((int)value);
        else
        {
            writer.Write((int)value);

            if (materialEffect1 != null)
                materialEffect1.Write(writer, fileVersion);
            else
                writer.Write(new byte[4]);

            if (materialEffect2 != null)
                materialEffect2.Write(writer, fileVersion);
            else
                writer.Write(new byte[4]);
        }
    }
}
