using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1253
    {
        public const string TRCode = "t1253";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] upcode; // 업종코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upcode;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] gubun; // 업종구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _gubun;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] hname; // 업종명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] pricejisu; // 현재지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _pricejisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] jniljisu; // 전일지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jniljisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sign; // 전일대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] change; // 전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _change;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] diffjisu; // 지수등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _diffjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jnilvolume; // 전일거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volume; // 당일거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volumechange; // 거래량전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volumechange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] volumerate; // 거래량비율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volumerate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jnilvalue; // 전일거래대금
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilvalue;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] value; // 당일거래대금
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _value;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] valuechange; // 거래대금전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _valuechange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] valuerate; // 거래대금비율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _valuerate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] openjisu; // 시가지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _openjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] opendiff; // 시가등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _opendiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] opentime; // 시가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _opentime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] highjisu; // 고가지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _highjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] highdiff; // 고가등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _highdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] hightime; // 고가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hightime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] lowjisu; // 저가지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] lowdiff; // 저가등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] lowtime; // 저가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowtime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] whjisu; // 52주최고지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _whjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] whchange; // 52주최고현재가대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _whchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] whjday; // 52주최고지수일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _whjday;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] wljisu; // 52주최저지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _wljisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] wlchange; // 52주최저현재가대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _wlchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] wljday; // 52주최저지수일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _wljday;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] yhjisu; // 연중최고지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yhjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] yhchange; // 연중최고현재가대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yhchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] yhjday; // 연중최고지수일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yhjday;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] yljisu; // 연중최저지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yljisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] ylchange; // 연중최저현재가대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ylchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] yljday; // 연중최저지수일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _yljday;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] firstjcode; // 첫번째지수코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firstjcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] firstjname; // 첫번째지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firstjname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] firstjisu; // 첫번째지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firstjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] firsign; // 첫번째대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] firchange; // 첫번째전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] firdiff; // 첫번째등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _firdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] secondjcode; // 두번째지수코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secondjcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] secondjname; // 두번째지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secondjname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] secondjisu; // 두번째지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secondjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] secsign; // 두번째대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] secchange; // 두번째전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] secdiff; // 두번째등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _secdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] thirdjcode; // 세번째지수코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thirdjcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] thirdjname; // 세번째지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thirdjname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] thirdjisu; // 세번째지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thirdjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] thrsign; // 세번째대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thrsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] thrchange; // 세번째전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thrchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] thrdiff; // 세번째등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _thrdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] fourthjcode; // 네번째지수코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fourthjcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] fourthjname; // 네번째지수명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fourthjname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] fourthjisu; // 네번째지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fourthjisu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] forsign; // 네번째대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _forsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] forchange; // 네번째전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _forchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] fordiff; // 네번째등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fordiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] highjo; // 상승종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _highjo;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] upjo; // 상한종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upjo;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] unchgjo; // 보합종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _unchgjo;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] lowjo; // 하락종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowjo;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] downjo; // 하한종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _downjo;
        }
    }
}
