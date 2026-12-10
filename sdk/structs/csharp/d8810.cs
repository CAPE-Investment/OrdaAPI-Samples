using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class d8810
    {
        public const string TRCode = "d8810";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 11)]
            public byte[] accno; // 계좌번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _accno;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] passwd; // 비밀번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _passwd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] cts_expcode; // CTS_종목번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_expcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] cts_medocd; // CTS_매매구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_medocd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] pamtgb; // 잔고평가구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _pamtgb;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] tdtsunik; // 매매손익합계
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _tdtsunik;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] cts_expcode; // CTS_종목번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_expcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] cts_medocd; // CTS_매매구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cts_medocd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] tappamt; // 평가금액
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _tappamt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] tsunik; // 평가손익
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _tsunik;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] expcode; // 종목번호
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _expcode;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] medosu; // 구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _medosu;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] jqty; // 잔고수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _jqty;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] cqty; // 청산가능수량
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _cqty;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] pamt; // 평균단가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _pamt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] mamt; // 총매입금액
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _mamt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] medocd; // 매매구분
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _medocd;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] dtsunik; // 매매손익
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dtsunik;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] sysprocseq; // 처리순번
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sysprocseq;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] price; // 현재가
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _price;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] appamt; // 평가금액
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _appamt;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 18)]
            public byte[] dtsunik1; // 평가손익
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _dtsunik1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] sunikrt; // 수익율
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] _sunikrt;
        }
    }
}
