using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1151
    {
        public const string TRCode = "t1151";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun1; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun2; // 상승하락
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun3; // 당일전일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun3;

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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] offerrem1; // 매도잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerrem1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] offerho1; // 매도호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerho1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] bidho1; // 매수호가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidho1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] bidrem1; // 매수잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidrem1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] updaycnt; // 연속
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _updaycnt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] jnildiff; // 전일등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnildiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] open; // 시가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _open;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] high; // 고가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _high;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] low; // 저가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _low;
        }
    }
}
