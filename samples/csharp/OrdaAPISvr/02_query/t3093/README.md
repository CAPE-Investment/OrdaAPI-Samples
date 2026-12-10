# t3093 — 상품선물마스터조회

OrdaAPISvr.dll의 COM 인터페이스로 조회하는 Windows Forms Sample입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. SDK DLL과 sys 리소스를 sdk/bin에 준비하고 OrdaAPISvr.dll을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. OrdaAPISvr-t3093-CommodityFuturesMaster.sln을 열고 Debug 또는 Release x86으로 빌드한 뒤 F5를 누릅니다.
4. 왼쪽에서 **접속**, **로그인**합니다. 단축코드를 Windows ANSI 기준 8바이트 이하로 입력하고 **처음 조회**를 누릅니다. 기본값은 공백이며 단축코드, 종목코드, 종목명을 표시합니다.

## 전문과 응답

[MainForm.cs](MainForm.cs)의 QueryClick은 [t3093.InBlock](../../../../../sdk/structs/csharp/t3093.cs)을 Helper.objectToByte로 변환해 9바이트 본문과 빈 NextKey를 전송합니다. 구조체는 프로젝트의 Packet/t3093.cs에서 링크되며 필드와 Attr는 고정 길이 바이트 배열입니다.

t3093OutBlock은 53바이트 레코드가 이어지는 반복 블록입니다. 반복 본문 길이를 레코드 크기로 나누어 건수를 계산합니다.

OnReceiveData는 Helper.ByteToObject로 각 구조체를 변환합니다. CP949 문자열에서 패딩을 제거하고 선행 0, 부호, 소수점을 보존합니다. 정상 0건과 전체 반복 레코드를 표시합니다. 서버 메시지만 수신하면 데이터나 타임아웃을 기다립니다.

C++ 샘플에 입력으로 되돌릴 출력 커서가 정의되어 있지 않고 COM 이벤트에서 헤더 연속 플래그를 받지 못하므로 최초 조회를 지원합니다.
