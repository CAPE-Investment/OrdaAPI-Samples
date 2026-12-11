using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1222
    {
        public const string TRCode = "t1222";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 금액수량구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] upcode; // 지수코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] pricejisu; // 지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _pricejisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] change; // 대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] diff; // 등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] value; // 거래대금
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _value;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock2
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jisu; // 지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] change; // 대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] diff; // 등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] date; // 일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _date;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock3
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 환율명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jisu; // 지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] change; // 대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname1; // 환율명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jisu1; // 지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jisu1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign1; // 대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] change1; // 대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change1;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock4
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 투자주체명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] val18; // 외국인
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _val18;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] val17; // 기관계
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _val17;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] val8; // 개인
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _val8;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock5
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] date; // 일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _date;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 증시명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jkval1; // 수치1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkval1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname1; // 증시명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] jkval2; // 수치2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkval2;
        }
    }
}
