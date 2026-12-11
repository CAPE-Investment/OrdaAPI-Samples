using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1205
    {
        public const string TRCode = "t1205";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun1; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] custno; // 종목번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _custno;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 한글명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] price; // 현재가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _price;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] change; // 대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] diff; // 등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] yeprice; // 예상체결가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yeprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] ysign; // 예상전일대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ysign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] ychange; // 예상전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ychange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ydiff; // 예상등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ydiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] yevolume; // 예상체결량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yevolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 누적거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] date; // 지정일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _date;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;
        }
    }
}
