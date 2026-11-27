# b8024 — 종목별 신용한도 조회

OrdaAPISvr.dll의 COM 인터페이스로 Type B 종목별 신용한도를 조회하는 Windows Forms Sample입니다.

## 빌드와 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. 저장소의 `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-b8024-CreditLimit.sln`을 열고 Debug 또는 Release의 x86 구성으로 빌드한 뒤 F5를 누릅니다. Visual Studio가 등록된 타입 라이브러리에서 Interop 참조를 생성합니다.
4. **접속**과 **로그인**을 차례로 누릅니다. 계좌 목록에서 확인한 계좌번호와 조회 조건을 입력하고 **처음 조회**를 누릅니다.

## 입력

| 필드 | 길이 | 기본값과 선택값 |
|---|---:|---|
| `reccnt` 레코드갯수 | 5 | `00001` |
| `lmtclasscd` 한도분류코드 | 2 | 최초 미선택. 융자 `A4`, 대주 `A5` |
| `expcode` 종목번호 | 12 | 공백 |
| `AcntNo` 계좌번호 | 20 | 공백. 계좌번호 직접 입력 |
| `jolmtgb` 종목한도구분 | 1 | `1` |
| `lmtvaluegb` 한도값구분 | 1 | 최초 미선택. 융자 `1`, 대주 `2` |

필드는 ASCII 공백으로 패딩합니다. 계좌번호와 코드의 선행 0을 유지합니다. 계좌비밀번호 필드는 없습니다. Type B 통신 헤더, 계좌 확인과 TR 설정에 따른 암호화는 SDK가 처리합니다.

## 응답 처리

[MainForm.cs](MainForm.cs)의 `QueryClick`는 41바이트 입력 본문과 빈 NextKey를 전달합니다. 반환값 0~255는 요청 ID입니다.

`OnReceiveData`는 블록명이 비어 있는 비블록 응답의 전체 본문을 전달합니다. 이벤트 안에서 바이트를 복사하고, 요청 ID·서비스·블록명과 아래 본문 길이를 검증합니다.

| 시작 위치 | 길이 | 내용 |
|---:|---:|---|
| 0 | 41 | 고정 `b8024OutBlock` |
| 41 | 5 | ASCII 반복 건수 |
| 46 | 399 × N | 반복 `b8024OutBlock1` |

고정 블록의 `reccnt`는 화면에 표시하는 필드입니다. 반복 건수는 오프셋 41의 숫자에서 읽고 전체 길이와 일치할 때만 고정·반복 결과를 표시합니다. 반복 목록은 C++ Sample의 출력 순서대로 표시하며 스크롤로 전체 레코드를 볼 수 있습니다. `OnReceiveMsgData`는 서버 메시지를 표시하며, 해당 메시지만 받은 경우에는 데이터나 타임아웃을 기다립니다.

**최초 조회만 지원합니다.** 다음 조회에 필요한 18바이트 키와 연속조회 플래그는 네이티브 응답 헤더에 있으며 공개 COM 이벤트에 전달되지 않습니다.

`MainForm.cs`에서 접속부터 조회 이벤트와 종료까지 확인할 수 있습니다. SDK의 [b8024.cs](../../../../../sdk/structs/csharp/b8024.cs)는 프로젝트의 `Packet/b8024.cs`로 링크합니다. `QueryClick`은 입력 구조체를 `Helper.objectToByte`로 변환하고, `OnReceiveData`는 고정 블록과 각 반복 레코드를 `Helper.ByteToObject`로 변환해 필드를 표시합니다.
