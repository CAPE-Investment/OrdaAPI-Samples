using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1107
    {
        public const string TRCode = "t1107";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 시장구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] jongchk; // 위탁신용구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jongchk;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] jkrate; // 증거금율구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // cts_IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] jkrate; // 위탁증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] sjkrate; // 신용증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sjkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 종목명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] jkrate; // 위탁증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] sjkrate; // 신용증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sjkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] subprice; // 대용가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _subprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] recprice; // 전일종가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _recprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] price; // 현재가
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
            public byte[] volume; // 누적거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;
        }
    }
}
