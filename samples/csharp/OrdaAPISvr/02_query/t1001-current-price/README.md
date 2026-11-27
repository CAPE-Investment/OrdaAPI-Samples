# t1001 — 주식현재가조회

OrdaAPISvr.dll의 COM 인터페이스로 주식 현재가를 조회하는 C# Windows Forms Sample입니다.

## 빌드와 실행

1. Windows에서 .NET Framework 4.0 Client Profile 및 Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. 32비트 COM 등록이 저장소의 `sdk/bin/OrdaAPISvr.dll`을 가리키는지 확인합니다. 등록과 해제 명령은 [로그인 Sample](../../01_connection/login/README.md#com-등록)에 있습니다. Visual Studio가 등록된 타입 라이브러리에서 Interop 참조를 생성합니다.
3. Visual Studio 2010에서 `OrdaAPISvr-t1001-CurrentPrice.sln`을 열고 `Debug | x86` 또는 `Release | x86`으로 빌드한 뒤 F5를 누릅니다. 빌드 폴더의 EXE를 직접 실행할 수도 있습니다. 같은 폴더에 빌드된 Interop DLL을 두세요. SDK 경로는 실행 파일의 상위 폴더에서 검색하며, 첫 실행 인자로 SDK 디렉터리를 지정할 수 있습니다.
4. 서버를 선택하고 **접속**을 누릅니다. 고객 인증정보를 입력한 뒤 **로그인**을 누릅니다. 로그인 결과를 확인한 뒤 **조회**를 누릅니다.

## 입력과 출력

| 입력 | 형식 | 기본값 |
|---|---|---|
| 종목코드 `shcode` | 영문 또는 숫자 6자리 | 빈 값 |
| 거래소구분 `exchange` | KRX `1`, NXT `2`, 통합 `3` | 통합 `3` |

Header Type A, `block=1`, `attr=1`입니다. 입력은 종목코드 6바이트, 공백 속성 1바이트, 거래소 1바이트, 공백 속성 1바이트로 총 9바이트입니다. 출력은 `t1001OutBlock` 고정 블록 1,184바이트입니다. 화면에는 요청 종목코드, 종목명, 현재가, 대비 구분, 전일대비, 등락률, 거래량을 순서대로 표시합니다. 대비 구분은 수신 값 그대로 표시합니다.

## API 흐름

- [MainForm.cs](MainForm.cs)는 COM 초기화·이벤트 구독·세션 종료를 담당합니다.
- [MainForm.cs](MainForm.cs)의 `QueryClick`에서 `RequestData`에 입력의 첫 바이트, 전체 길이, 빈 연속조회 키를 전달합니다. 반환된 0~255는 요청 ID입니다.
- 한 번에 한 요청을 처리합니다. `OnReceiveData`에서 요청 ID·TR 코드·블록명·길이가 맞으면 해당 고정 블록을 표시합니다. 응답 바이트는 이벤트 안에서 복사하고, 필드는 지정 길이만 읽어 CP949로 표시합니다.
- `OnReceiveMsgData`에서 서버 메시지를 표시합니다. COM 인터페이스는 네이티브 `RELEASE_DATA`와 헤더의 오류 플래그를 전달하지 않으므로, t1001의 단일 출력 블록으로 데이터 수신을 완료합니다. 메시지만 수신했을 때는 데이터 또는 타임아웃을 기다립니다.
- SDK의 `OnTimeOut` 이후에는 다시 조회할 수 있습니다. Sample의 30초 제한이 먼저 지나면 접속을 해제한 뒤 재접속하여 조회하세요. 창을 닫으면 진행 중인 조회 상태를 지우고 세션과 COM 객체를 정리합니다.

`MainForm.cs`에서 접속부터 조회 이벤트와 종료까지 확인할 수 있습니다. SDK의 [t1001.cs](../../../../../sdk/structs/csharp/t1001.cs)는 프로젝트의 `Packet/t1001.cs`로 링크합니다. `QueryClick`은 입력 구조체를 `Helper.objectToByte`로 변환하고, `OnReceiveData`는 고정 블록을 `Helper.ByteToObject`로 변환해 필드를 표시합니다.
