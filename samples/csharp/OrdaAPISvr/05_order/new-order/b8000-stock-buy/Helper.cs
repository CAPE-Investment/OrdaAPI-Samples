using System;
using System.Runtime.InteropServices;
using System.Text;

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
            ClearAndFree(buffer, size);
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
            // 고정 응답에도 계좌 비밀번호 필드가 있습니다.
            ClearAndFree(buffer, size);
        }
    }

    private static void ClearAndFree(IntPtr buffer, int size)
    {
        try
        {
            for (int i = 0; i < size; i++)
                Marshal.WriteByte(buffer, i, 0);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    public static byte[] EncodeField(string value, int width, string label, Encoding encoding)
    {
        int length = encoding.GetByteCount(value);
        if (value.IndexOf('\0') >= 0 || length > width)
            throw new InvalidOperationException(label + " 입력은 Windows ANSI 기준 "+ width + "바이트 이하여야 합니다.");

        byte[] field = new byte[width];
        encoding.GetBytes(value, 0, value.Length, field, 0);
        for (int i = length; i < width; i++)
            field[i] = (byte)' ';
        return field;
    }
}
