using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1212
    {
        public const string TRCode = "t1212";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 단축코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] cts_time; // 시간CTS
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_time;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] cnt; // 조회건수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cnt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] exchange; // 거래소구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _exchange;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] cts_time; // 시간CTS
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_time;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] chetime; // 시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _chetime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] price; // 예상체결가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _price;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 전일대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] change; // 전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] diff; // 등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] cvolume; // 예상체결량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] offerho1; // 매도호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerho1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bidho1; // 매수호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidho1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] offerrem1; // 매도잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerrem1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] bidrem1; // 매수잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidrem1;
        }
    }
}
