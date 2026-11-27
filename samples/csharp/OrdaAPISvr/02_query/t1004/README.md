# t1004 — 주식현재가호가조회

OrdaAPISvr.dll의 COM 인터페이스로 조회하는 Windows Forms Sample입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-t1004-StockOrderBook.sln`을 열고 x86 구성으로 빌드한 뒤 F5를 누릅니다.
4. **접속**, **로그인** 후 오른쪽에서 조회합니다. 영문·숫자 6자리 종목코드와 거래소를 입력합니다. 거래소는 KRX `1`, NXT `2`, 통합 `3`이며 기본값은 통합입니다.

## 전문과 응답

[MainForm.cs](MainForm.cs)의 `QueryClick`은 [`t1004.InBlock`](../../../../../sdk/structs/csharp/t1004.cs)을 `Helper.objectToByte`로 변환해 9바이트 본문과 빈 NextKey를 보냅니다. Packet 파일은 프로젝트의 `Packet/t1004.cs`로 링크합니다.

`OnReceiveData`는 `t1004OutBlock`의 길이를 확인하고 `Helper.ByteToObject`로 951바이트의 고정 블록을 변환합니다. 요약과 10단계 호가를 표시합니다. 서버 메시지만 도착하면 데이터 또는 타임아웃을 기다립니다.

최초 조회만 제공하는 고정 호가 조회입니다.
