# 선물/옵션잔고평가 (d8810)

OrdaAPISvr.dll의 COM 인터페이스를 사용하는 Windows Forms 조회 샘플입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)과 등록된 32비트 OrdaAPISvr 타입 라이브러리를 준비합니다.
2. [OrdaAPISvr-d8810-FuturesBalance.sln](OrdaAPISvr-d8810-FuturesBalance.sln)을 열고 Debug 또는 Release x86으로 빌드한 뒤 F5를 누릅니다.
3. 서버 선택 후 접속과 로그인을 진행합니다. 조회 조건을 확인하고 **처음 조회**를 누릅니다.

기본 입력 — 계좌번호 (accno)은 빈 값 · 비밀번호 (passwd)은 빈 값 · 잔고평가구분 (pamtgb)은 1 기본값

## 전문과 응답

Header Type D, Block 미사용, Attr 사용입니다. [Packet](../../../../../sdk/structs/csharp/d8810.cs)을 프로젝트에 링크합니다. InBlock 34바이트, 고정 OutBlock 68바이트, 반복 OutBlock1 레코드 157바이트입니다.

빈 블록명으로 전달된 배열에서 고정 블록 뒤 ASCII 십진수 5바이트를 반복 건수로 읽습니다. 첫 레코드는 오프셋 73에서 시작하고 전체 길이 73 + 건수 × 157바이트가 일치해야 합니다. 건수 0을 지원합니다.

잔고평가구분은 C++ 샘플과 XML에서 확인한 `1`만 표시합니다.

서버 메시지만 수신하면 데이터 또는 타임아웃을 기다립니다. 응답 본문의 cts_expcode, cts_medocd는 표시용입니다. COM 이벤트가 연속 플래그와 18바이트 SDK 연속 키를 노출하지 않아 최초 조회만 제공합니다.

실제 서버에서는 요청 조건별 응답, 블록명과 길이, 정상 0건의 전달 방식을 확인합니다.
