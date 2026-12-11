using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class t1351
    {
        public const string TRCode = "t1351";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 단축코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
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

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] recprice; // 기준가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _recprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] avg; // 가중평균
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _avg;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] uplmtprice; // 상한가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _uplmtprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dnlmtprice; // 하한가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dnlmtprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] jnilvolume; // 전일거래량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jnilvolume;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] volumediff; // 거래량차
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _volumediff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] open; // 시가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _open;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] opentime; // 시가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _opentime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] high; // 고가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _high;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] hightime; // 고가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _hightime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] low; // 저가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _low;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] lowtime; // 저가시간
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowtime;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] high52w; // 52최고가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _high52w;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] high52wdate; // 52최고가일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _high52wdate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] low52w; // 52최저가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _low52w;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] low52wdate; // 52최저가일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _low52wdate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] exhratio; // 소진율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _exhratio;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] flmtvol; // 외국인보유수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _flmtvol;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] per; // PER
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _per;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] listing; // 상장주식수(천)
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _listing;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] jkrate; // 증거금율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jkrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] vol; // 회전율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _vol;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] shcode; // 단축코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _shcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] value; // 누적거래대금
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _value;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] highyear; // 연중최고가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _highyear;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] highyeardate; // 연중최고일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _highyeardate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] lowyear; // 연중최저가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowyear;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] lowyeardate; // 연중최저일자
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _lowyeardate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] upname; // 업종명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] upcode; // 업종코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] upprice; // 업종현재가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] upsign; // 업종전일비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] upchange; // 업종전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _upchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] updiff; // 업종등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _updiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] futname; // 선물최근월물명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] futcode; // 선물최근월물코드
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] futprice; // 선물현재가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] futsign; // 선물전일비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] futchange; // 선물전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] futdiff; // 선물등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _futdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] nav; // NAV
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _nav;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] navsign; // NAV전일대비구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _navsign;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] navchange; // NAV전일대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _navchange;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] navdiff; // NAV등락율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _navdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] cocrate; // 추적오차율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cocrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] kasis; // 괴리율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _kasis;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] subprice; // 대용가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _subprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] offerno1; // 매도증권사코드1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerno1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] bidno1; // 매수증권사코드1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidno1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dvol1; // 총매도수량1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dvol1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] svol1; // 총매수수량1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _svol1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dcha1; // 매도증감1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dcha1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] scha1; // 매수증감1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _scha1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ddiff1; // 매도비율1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ddiff1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sdiff1; // 매수비율1
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sdiff1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] offerno2; // 매도증권사코드2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerno2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] bidno2; // 매수증권사코드2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidno2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dvol2; // 총매도수량2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dvol2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] svol2; // 총매수수량2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _svol2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dcha2; // 매도증감2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dcha2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] scha2; // 매수증감2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _scha2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ddiff2; // 매도비율2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ddiff2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sdiff2; // 매수비율2
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sdiff2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] offerno3; // 매도증권사코드3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerno3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] bidno3; // 매수증권사코드3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidno3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dvol3; // 총매도수량3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dvol3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] svol3; // 총매수수량3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _svol3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dcha3; // 매도증감3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dcha3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] scha3; // 매수증감3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _scha3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ddiff3; // 매도비율3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ddiff3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sdiff3; // 매수비율3
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sdiff3;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] offerno4; // 매도증권사코드4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerno4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] bidno4; // 매수증권사코드4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidno4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dvol4; // 총매도수량4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dvol4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] svol4; // 총매수수량4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _svol4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dcha4; // 매도증감4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dcha4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] scha4; // 매수증감4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _scha4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ddiff4; // 매도비율4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ddiff4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sdiff4; // 매수비율4
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sdiff4;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] offerno5; // 매도증권사코드5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _offerno5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] bidno5; // 매수증권사코드5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _bidno5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dvol5; // 총매도수량5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dvol5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] svol5; // 총매수수량5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _svol5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] dcha5; // 매도증감5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dcha5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] scha5; // 매수증감5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _scha5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ddiff5; // 매도비율5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ddiff5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] sdiff5; // 매수비율5
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sdiff5;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] fwdvl; // 외국계매도합계수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fwdvl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] ftradmdcha; // 외국계매도직전대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ftradmdcha;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ftradmddiff; // 외국계매도비율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ftradmddiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] fwsvl; // 외국계매수합계수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _fwsvl;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] ftradmscha; // 외국계매수직전대비
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ftradmscha;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] ftradmsdiff; // 외국계매수비율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ftradmsdiff;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] tax; // 세금종류
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _tax;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 80)]
            public byte[] etnbasnm; // ETN대상지수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnbasnm;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] etnnum; // ETN구성종목수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnnum;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] etnlpqty; // ETNLP보유수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnlpqty;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] etnissuer; // ETN발행사
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnissuer;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] etnjisuassetid; // ETN자산분류
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnjisuassetid;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] etnlastdt; // ETN최종거래일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnlastdt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] etnpayday; // ETN지급일
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnpayday;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] etnprebaseprice; // ETN과표기준가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnprebaseprice;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] etnlast_iiv; // ETN지표가치
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etnlast_iiv;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
            public byte[] etniiv_amt; // ETN지표가치금액
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etniiv_amt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] midrfunqty; // 중도상환최소청구수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _midrfunqty;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] midrfunfee; // 중도상환수수료율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _midrfunfee;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] investatt; // 투자유의구분Y/N
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _investatt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] etftrcrate; // 추적수익율배수
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _etftrcrate;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
            public byte[] ordpopup; // 투자유의주문팝업
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _ordpopup;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] operhname; // 운용사명
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _operhname;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] main_close; // KRX종가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _main_close;
        }
    }
}
