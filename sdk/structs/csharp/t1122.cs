using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1122
    {
        public const string TRCode = "t1122";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] qrygb; // 조회구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _qrygb;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] jnilgubun; // 전일구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilgubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 상하한구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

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
            public byte[] cnt; // CNT
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cnt;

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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] diff_vol; // 거래증가율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff_vol;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] offerrem1; // 매도잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerrem1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] bidrem1; // 매수잔량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidrem1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] last; // 최종진입
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _last;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] lmtdaycnt; // 연속
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lmtdaycnt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jnilvolume; // 전일거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;
        }
    }
}
