using System.Buffers.Binary;

namespace RenderWareFile;

public static class Shared
{
    public static bool DoNotSwitch = false;

    public static float Switch(float f)
    {
        return BitConverter.Int32BitsToSingle(BinaryPrimitives.ReverseEndianness(BitConverter.SingleToInt32Bits(f)));
    }

    public static int Switch(int f)
    {
        return BinaryPrimitives.ReverseEndianness(f);
    }

    public static uint Switch(uint f)
    {
        return BinaryPrimitives.ReverseEndianness(f);
    }

    public static short Switch(short f)
    {
        return BinaryPrimitives.ReverseEndianness(f);
    }

    public static ushort Switch(ushort f)
    {
        return BinaryPrimitives.ReverseEndianness(f);
    }

    public static float SwitchToggleable(float f)
    {
        return DoNotSwitch ? f : Switch(f);
    }

    public static int SwitchToggleable(int f)
    {
        return DoNotSwitch ? f : Switch(f);
    }

    public static short SwitchToggleable(short f)
    {
        return DoNotSwitch ? f : Switch(f);
    }

    public static string ReadFromZeroTerminatedString(BinaryReader binaryReader)
    {
        List<char> charList = new List<char>();
        byte c = binaryReader.ReadByte();
        while (c != 0)
        {
            charList.Add((char)c);
            c = binaryReader.ReadByte();
        }

        return new string(charList.ToArray());
    }

    public static List<int> MaterialList;
}
