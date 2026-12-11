using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1214
    {
        public const string TRCode = "t1214";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 거래소구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 상하한구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] jgubun; // 장구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jgubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jongchk; // 종목체크
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jongchk;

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
            public byte[] idx; // 종목IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // CTS
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] cnt; // 종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cnt;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] hname; // 한글명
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
            public byte[] volume; // 누적거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] offerrem; // 매도잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerrem;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] offerho; // 매도호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bidho; // 매수호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidho;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bidrem; // 매수잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidrem;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] cnt; // 연속일수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cnt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;
        }
    }
}
