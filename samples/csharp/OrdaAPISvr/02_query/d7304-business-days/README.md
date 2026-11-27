# d7304 — 영업일정보조회

OrdaAPISvr.dll의 COM 인터페이스로 Type C 영업일정보를 조회하는 Windows Forms Sample입니다.

## 빌드와 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. 저장소의 `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-d7304-BusinessDays.sln`을 열고 Debug 또는 Release의 x86 구성으로 빌드한 뒤 F5를 누릅니다. Visual Studio가 등록된 타입 라이브러리에서 Interop 참조를 생성합니다.
4. **접속**, **로그인**을 차례로 누릅니다. 오른쪽 조회 영역에서 구분을 선택하고 조회 조건을 입력한 뒤 **처음 조회**를 누릅니다.

## 입력

| 필드 | 길이(바이트) | 초기값과 선택값 |
|---|---:|---|
| `gubun` 구분 | 1 | 최초 미선택. N일전 `1`, N영업일전 `5` |
| `fromdt` 시작일자 | 8 | 공백 |
| `todt` 종료일자 | 8 | 공백 |
| `cnt` 일수 | 4 | 공백 |

입력 원문을 유지하고 남는 바이트는 ASCII 공백으로 채웁니다. 로그인 영역에는 계좌 목록을 표시하며 d7304 본문에는 계좌번호와 계좌 비밀번호 필드가 없습니다.

## 요청과 응답

[MainForm.cs](MainForm.cs)의 `QueryClick`는 21바이트 입력 본문과 빈 NextKey를 `RequestData`에 전달합니다. 반환값 0~255는 요청 ID입니다. Type C 통신 헤더 생성과 TR 설정에 따른 암호화는 SDK가 처리합니다. 이 Sample은 최초 조회만 지원합니다.

`OnReceiveData`는 블록명이 비어 있는 비블록 응답 본문을 전달합니다. 이벤트 안에서 바이트를 복사한 뒤 요청 ID, 서비스 코드, 블록명 및 36바이트 길이를 확인합니다. 고정 블록의 `bizdt`, `bfbizdt`, `afbizdt`, `afbizdt2`, `day_cnt`를 차례로 표시합니다. 필드 양끝의 패딩을 제거하고 선행 0, 부호와 소수점을 유지합니다.

`OnReceiveMsgData`는 서버 메시지를 표시합니다. 메시지만 수신하면 고정 데이터, `OnTimeOut` 또는 화면의 30초 대기 시간 만료까지 기다립니다. 조회가 끝나면 다시 조회할 수 있습니다.

`MainForm.cs`에서 접속부터 조회 이벤트와 종료까지 확인할 수 있습니다. SDK의 [d7304.cs](../../../../../sdk/structs/csharp/d7304.cs)는 프로젝트의 `Packet/d7304.cs`로 링크합니다. `QueryClick`은 입력 구조체를 `Helper.objectToByte`로 변환하고, `OnReceiveData`는 고정 블록을 `Helper.ByteToObject`로 변환해 필드를 표시합니다.
