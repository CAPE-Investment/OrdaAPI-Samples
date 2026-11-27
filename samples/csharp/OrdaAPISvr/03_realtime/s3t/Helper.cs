using System;
using System.Runtime.InteropServices;

internal static class Helper
{
    public static object ByteToObject(byte[] data, Type type)
    {
        int size = Marshal.SizeOf(type);
        if (data == null || data.Length != size)
            throw new ArgumentException("데이터 길이가 전문 구조체 크기와 다릅니다.", "data");

        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.Copy(data, 0, buffer, size);
            return Marshal.PtrToStructure(buffer, type);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }
}
