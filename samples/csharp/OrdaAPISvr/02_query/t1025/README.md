# t1025 — 기간별주가

OrdaAPISvr.dll의 COM 인터페이스로 조회하는 Windows Forms Sample입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. SDK DLL과 sys 리소스를 sdk/bin에 준비하고 OrdaAPISvr.dll을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. OrdaAPISvr-t1025-HistoricalPrices.sln을 열고 Debug 또는 Release x86으로 빌드한 뒤 F5를 누릅니다.
4. 왼쪽에서 **접속**, **로그인**합니다. 단축코드, 주기(기본 1 일, 2 주, 3 월), 날짜(기본 공백 또는 YYYYMMDD), 건수(기본 0020), 거래소(1 KRX, 2 NXT, 기본 3 통합)를 확인하고 **처음 조회**를 누릅니다. 최초 조회의 IDX는 공백으로 전송하며 수신한 CNT, 날짜, IDX와 주가 목록을 표시합니다.

## 전문과 응답

[MainForm.cs](MainForm.cs)의 QueryClick은 [t1025.InBlock](../../../../../sdk/structs/csharp/t1025.cs)을 Helper.objectToByte로 변환해 30바이트 본문과 빈 NextKey를 전송합니다. 구조체는 프로젝트의 Packet/t1025.cs에서 링크되며 필드와 Attr는 고정 길이 바이트 배열입니다.

고정 블록(19바이트)과 반복 블록(248바이트/건)을 이름으로 구분합니다. 반복 본문 길이를 레코드 크기로 나누며, 두 블록이 모두 도착하면 결과를 완료합니다. COM에는 요청 해제 완료 이벤트가 없습니다. 반복 블록이 여러 이벤트로 전달되는 서버 응답은 실제 서버에서 확인해야 합니다.

t1025.h의 일부 길이 및 시작 위치 주석은 실제 배열 선언과 다릅니다. 구조체는 XML과 C++ 배열 선언이 일치하는 실제 폭을 사용합니다.

OnReceiveData는 Helper.ByteToObject로 각 구조체를 변환합니다. CP949 문자열에서 패딩을 제거하고 선행 0, 부호, 소수점을 보존합니다. 정상 0건과 전체 반복 레코드를 표시합니다. 서버 메시지만 수신하면 데이터나 타임아웃을 기다립니다.

C++ 연속조회는 본문 커서와 헤더 연속 플래그를 사용합니다. COM 이벤트에서 헤더 플래그를 받지 못하므로 최초 조회를 지원합니다.
