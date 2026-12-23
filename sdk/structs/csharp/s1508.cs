using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class s1508
    {
        public const string TRCode = "s1508";

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1, ArraySubType = UnmanagedType.U1)]
            public byte[] dummy; // 공백
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.U1)]
            public byte[] lastym; // 만기월
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10, ArraySubType = UnmanagedType.U1)]
            public byte[] lastnm; // 만기월명
        }
    }
}
