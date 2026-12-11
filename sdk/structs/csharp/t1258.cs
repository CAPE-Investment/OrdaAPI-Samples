using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1258
    {
        public const string TRCode = "t1258";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] upcode; // 업종코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] ContiKey; // 다음키값
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ContiKey;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] exchange; // 거래소구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _exchange;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] pricejisu; // 지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _pricejisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 전일대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] change; // 전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] jdiff; // 등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] ContiKey; // 다음키값
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ContiKey;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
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
            public byte[] volume; // 누적거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sojinrate; // 소진율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sojinrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] beta; // 베타계수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _beta;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] perx; // PER
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _perx;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] frgsvolume; // 외인순매수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _frgsvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] orgsvolume; // 기관순매수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _orgsvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] diff_vol; // 거래증가율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diff_vol;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 종목코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] total; // 시가총액
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _total;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] value; // 거래대금
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _value;
        }
    }
}
