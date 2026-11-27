# d8311 — 주식잔고

OrdaAPISvr.dll의 COM 인터페이스로 Type D 주식잔고를 조회하는 Windows Forms Sample입니다.

## 빌드와 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. 저장소의 `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-d8311-StockBalance.sln`을 열고 Debug 또는 Release의 x86 구성으로 빌드한 뒤 F5를 누릅니다. Visual Studio가 등록된 타입 라이브러리에서 Interop 참조를 생성합니다.
4. **접속**, **로그인**을 차례로 누릅니다. 계좌 목록에서 확인한 계좌번호를 직접 입력하고 조회 조건을 설정한 뒤 **처음 조회**를 누릅니다.

## 입력

| 필드 | 길이(바이트) | 초기값과 선택값 |
|---|---:|---|
| `accno` 계좌번호 | 11 | 빈칸. 계좌번호 직접 입력 |
| `passwd` 계좌 비밀번호 | 8 | 빈칸. 입력 마스킹 |
| `expcode` 종목번호 | 12 | 공백 |
| `cts_expcode` 연속 종목번호 | 12 | 공백. 읽기 전용 |
| `exchange` 거래소 | 1 | 기본값 통합 `3`. KRX `1`, NXT `2` |

입력 원문과 선행 0을 유지하고 남는 자리 및 각 필드 뒤의 Attr 1바이트는 ASCII 공백으로 채웁니다. 조회 호출이 끝나면 요청 바이트 배열과 계좌 비밀번호 입력을 지웁니다. SDK 전문 로그를 켜면 계좌 비밀번호가 포함된 요청 본문이 기록될 수 있습니다. 실제 계좌로 실행할 때는 SDK 전문 로그가 꺼진 환경을 사용하세요.

## Packet 구조체와 변환

SDK의 [d8311.cs](../../../../../sdk/structs/csharp/d8311.cs)를 프로젝트에서 `Packet/d8311.cs`로 링크합니다. 구조체의 필드는 고정 길이 바이트 배열이며 입력과 출력에서 CP949로 변환합니다.

## 요청과 응답

[MainForm.D8311.cs](MainForm.D8311.cs)의 `RequestD8311`은 `d8311.InBlock`에 각 필드를 설정하고 `Helper.objectToByte`로 변환한 49바이트 본문과 빈 NextKey를 `RequestData`에 전달합니다. 반환값 0~255는 요청 ID입니다. 계좌 확인, Type D 통신 헤더 생성 및 TR 설정에 따른 암호화는 SDK가 처리합니다.

`OnReceiveData`의 블록명이 비어 있는 비블록 응답을 이벤트 안에서 복사합니다. 요청 ID·서비스 코드·블록명과 아래 전체 길이를 확인한 뒤 결과를 표시합니다.

| 시작 위치 | 길이(바이트) | 내용 |
|---:|---:|---|
| 0 | 13 | 고정 `d8311OutBlock` |
| 13 | 5 | ASCII 반복 건수 |
| 18 | 150 × N | 반복 `d8311OutBlock1` |

고정 블록과 각 반복 레코드를 `Buffer.BlockCopy`로 복사하고 `Helper.ByteToObject`로 각각 `d8311.OutBlock`, `d8311.OutBlock1`에 변환합니다. 고정 블록의 `cts_expcode`를 표시하고 반복 레코드는 WinAPI Sample의 화면 순서로 표시합니다. 수신한 모든 행은 목록에서 스크롤할 수 있습니다. `OnReceiveMsgData`는 서버 메시지를 표시합니다. 메시지만 수신하면 데이터, `OnTimeOut` 또는 화면의 30초 대기 시간 만료까지 기다립니다.

**최초 조회만 지원합니다.** 다음 페이지 요청에는 본문의 `cts_expcode`와 응답 헤더의 연속조회 플래그 및 18바이트 키가 필요합니다. 공개 COM 이벤트는 본문을 전달하며 헤더 플래그와 키를 제공하지 않습니다.
