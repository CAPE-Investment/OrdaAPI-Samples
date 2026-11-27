# t3084 — 선물마스터조회

OrdaAPISvr.dll의 COM 인터페이스로 선물 마스터를 조회하고 반복 레코드를 Windows Forms ListView에 표시합니다.

## 빌드와 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)이 필요합니다.
2. 저장소의 `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. 등록과 해제 절차는 [로그인 Sample](../../01_connection/login/README.md#com-등록)을 참조하세요. Visual Studio가 등록된 타입 라이브러리에서 Interop 참조를 생성합니다.
3. `OrdaAPISvr-t3084-FuturesMaster.sln`을 열고 `Debug | x86` 또는 `Release | x86`에서 빌드한 뒤 F5를 누릅니다. 빌드된 EXE를 직접 실행할 경우 생성된 Interop DLL을 EXE와 같은 폴더에 둡니다. Sample은 실행 파일 상위에서 `sdk/bin`을 찾으며, 첫 실행 인자로 SDK 디렉터리를 지정할 수도 있습니다.
4. **접속**과 **로그인**을 차례대로 누릅니다. 로그인 성공 후 단축코드를 확인하고 **처음 조회**를 누릅니다. 계좌 목록과 조회 결과는 각각 스크롤할 수 있습니다.

## 입력과 출력

| 입력 | 형식 | 기본값 |
|---|---|---|
| 단축코드 `focode` | 최대 8바이트, 남는 자리는 ASCII 공백 | 공백 8바이트 |

Header Type A, `block=1`, `attr=1`입니다. 입력은 `focode` 8바이트와 공백 속성 1바이트로 총 9바이트입니다. 출력은 `t3084OutBlock`의 반복 레코드이며, 각 레코드에는 단축코드 `shcode` 8바이트, 표준코드 `expcode` 12바이트, 종목명 `hname` 30바이트와 필드별 속성 바이트 3개가 있습니다. ListView는 행 번호와 세 필드를 순서대로 표시합니다.

## API 흐름

- [MainForm.cs](MainForm.cs)는 COM 초기화·로그인·이벤트 구독과 종료를 담당합니다.
- [MainForm.cs](MainForm.cs)는 `RequestData`에 9바이트 본문의 첫 주소, 길이와 빈 연속조회 키를 전달합니다. 0~255는 요청 ID입니다. 이 서비스는 최초 조회만 요청합니다.
- `OnReceiveData`에서 요청 ID·TR·블록명·길이를 확인하고, 이벤트 내에서 배열을 복사합니다. 별도 건수 접두부 없이 첫 바이트부터 53바이트 레코드가 이어지므로 전체 길이를 53으로 나눠 건수를 산출합니다. 유효한 빈 블록은 0건입니다. 종목명은 CP949로 읽고 표시용 패딩만 제거합니다.
- t3084의 단일 출력 블록으로 데이터 수신을 완료합니다. 서버 메시지는 `OnReceiveMsgData`에 표시하고, 메시지만 도착하면 데이터 또는 타임아웃을 기다립니다. SDK의 `OnTimeOut`이나 Sample의 30초 제한 이후에는 다시 조회할 수 있습니다.
- 창을 닫으면 조회 상태를 정리하고 세션과 COM 객체를 해제합니다.

`MainForm.cs`에서 접속부터 조회 이벤트와 종료까지 확인할 수 있습니다. SDK의 [t3084.cs](../../../../../sdk/structs/csharp/t3084.cs)는 프로젝트의 `Packet/t3084.cs`로 링크합니다. `QueryClick`은 입력 구조체를 `Helper.objectToByte`로 변환하고, `OnReceiveData`는 각 반복 레코드를 `Helper.ByteToObject`로 변환해 필드를 표시합니다.
