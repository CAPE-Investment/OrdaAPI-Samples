using System;
using System.Runtime.InteropServices;

internal static class Helper
{
    // 인라인 고정 길이 배열로 구성된 전문 구조체를 바이트 배열로 변환합니다.
    public static byte[] objectToByte(object obj)
    {
        int size = Marshal.SizeOf(obj);
        byte[] data = new byte[size];
        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(obj, buffer, false);
            Marshal.Copy(buffer, data, 0, size);
            return data;
        }
        finally
        {
            // 요청 전문에 계좌 비밀번호가 들어갈 수 있습니다.
            for (int i = 0; i < size; i++)
                Marshal.WriteByte(buffer, i, 0);
            Marshal.FreeHGlobal(buffer);
        }
    }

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
