using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1215
    {
        public const string TRCode = "t1215";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 거래소구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 상하락구분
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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] idx; // IDX
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _idx;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] volume; // 거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] yesprice; // 예상체결시작가격
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yesprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] yeeprice; // 예상체결종료가격
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yeeprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] yevolume; // 예상체결량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yevolume;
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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] jkrate; // 증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jnilvolume; // 전일거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilvolume;
        }
    }
}
