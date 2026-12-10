using System.Runtime.InteropServices;

namespace APISVR_CS.Packet
{
    public static class d8812
    {
        public const string TRCode = "d8812";

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct InBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 11)]
            public byte[] accno; // 계좌번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] passwd; // 비밀번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] expcode; // 종목번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] chegb; // 체결구분

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] sortgb; // 정렬순서

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] cts_ordno; // CTS_주문번호
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] cts_ordno; // CTS_주문번호
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
        public struct OutBlock1
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] ordno; // 주문번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] orgordno; // 원주문번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] medosu; // 구분

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] ordgb; // 유형

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] qty; // 주문수량

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] price; // 주문가격

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] cheqty; // 체결수량

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] cheprice; // 체결가격

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            public byte[] ordrem; // 미체결잔량

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] status; // 상태

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] ordtime; // 주문시간

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] ordermtd; // 주문매체

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] expcode; // 종목번호

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] rtcode; // 사유코드

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            public byte[] sysprocseq; // 처리순번

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] hogatype; // 호가타입
        }
    }
}
