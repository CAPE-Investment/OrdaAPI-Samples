using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1181
    {
        public const string TRCode = "t1181";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] type1; // 정렬필드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _type1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] type2; // 기준타입
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _type2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] before; // 기준카운터
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _before;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jc_num; // 대상제외
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jc_num;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] sprice; // 시작가격
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] eprice; // 종료가격
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _eprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] exchange; // 거래소구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _exchange;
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
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] hname; // 종목명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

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
            public byte[] stdvolume; // 기준거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _stdvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volchange; // 급증량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] voldiff; // 급증율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _voldiff;
        }
    }
}
