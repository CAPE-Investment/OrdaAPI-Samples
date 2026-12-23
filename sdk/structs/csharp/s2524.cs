using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class s2524
    {
        public const string TRCode = "s2524";

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24, ArraySubType = UnmanagedType.U1)]
            public byte[] sNewsno; // 뉴스번호
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6, ArraySubType = UnmanagedType.U1)]
            public byte[] sJongcode; // 뉴스종목
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100, ArraySubType = UnmanagedType.U1)]
            public byte[] sBody; // 뉴스본문
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct OutBlock2
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 300, ArraySubType = UnmanagedType.U1)]
            public byte[] sTitle; // 뉴스타이틀
        }
    }
}
