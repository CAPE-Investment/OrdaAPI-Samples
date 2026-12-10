# 선물/옵션 체결/미체결 (d8812)

OrdaAPISvr.dll의 COM 인터페이스를 사용하는 Windows Forms 조회 샘플입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)과 등록된 32비트 OrdaAPISvr 타입 라이브러리를 준비합니다.
2. [OrdaAPISvr-d8812-FuturesOrders.sln](OrdaAPISvr-d8812-FuturesOrders.sln)을 열고 Debug 또는 Release x86으로 빌드한 뒤 F5를 누릅니다.
3. 서버 선택 후 접속과 로그인을 진행합니다. 조회 조건을 확인하고 **처음 조회**를 누릅니다.

기본 입력 — 계좌번호 (accno)은 빈 값 · 비밀번호 (passwd)은 빈 값 · 종목번호 (expcode)은 빈 값 · 체결구분 (chegb)은 0 전체 · 정렬순서 (sortgb)은 2 순

## 전문과 응답

Header Type D, Block 미사용, Attr 미사용입니다. [Packet](../../../../../sdk/structs/csharp/d8812.cs)을 프로젝트에 링크합니다. InBlock 36바이트, 고정 OutBlock 7바이트, 반복 OutBlock1 레코드 139바이트입니다.

빈 블록명으로 전달된 배열에서 고정 블록 뒤 ASCII 십진수 5바이트를 반복 건수로 읽습니다. 첫 레코드는 오프셋 12에서 시작하고 전체 길이 12 + 건수 × 139바이트가 일치해야 합니다. 건수 0을 지원합니다.

정렬순서의 XML 기본값은 `1 역순`입니다. 검증된 C++ 화면의 초기 선택을 따라 `2 순`을 기본으로 표시하고 최초 요청에도 해당 값을 보냅니다. 기존 C++ 오프라인 하니스는 정렬 바이트가 1이라고 검사합니다.

서버 메시지만 수신하면 데이터 또는 타임아웃을 기다립니다. 응답 본문의 cts_ordno는 표시용입니다. COM 이벤트가 연속 플래그와 18바이트 SDK 연속 키를 노출하지 않아 최초 조회만 제공합니다.

실제 서버에서는 요청 조건별 응답, 블록명과 길이, 정상 0건의 전달 방식을 확인합니다.
