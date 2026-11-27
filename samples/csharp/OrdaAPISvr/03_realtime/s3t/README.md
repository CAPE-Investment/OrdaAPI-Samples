# S3T — 실시간 주식 통합체결

OrdaAPISvr.dll의 COM 인터페이스로 한 종목의 실시간 통합체결을 구독하는 Windows Forms Sample입니다.

## 빌드와 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. 저장소의 `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-S3T-StockTrade.sln`을 열고 Debug 또는 Release의 x86 구성으로 빌드한 뒤 F5를 누릅니다.
4. **접속**, **로그인** 후 ASCII 영문·숫자 6자리 종목코드를 입력하고 **실시간 등록**을 누릅니다.

## 등록과 수신

[MainForm.cs](MainForm.cs)의 `AdviseClick`에서 `AdviseRealData(S3T.TRCode, code, 6)`을 호출합니다. 반환값 `1`은 로컬 API 성공입니다. 현재 등록 종목과 실제 수신 데이터를 화면에서 확인하세요. 같은 종목을 다시 등록하면 중복 호출을 하지 않습니다. 다른 종목을 등록할 때는 기존 키의 해제 성공 후 새 키를 등록합니다.

**실시간 해제**는 실제 등록 키로 `UnadviseRealData(S3T.TRCode, code, 6)`을 호출합니다. 해제에 실패하면 기존 등록 표시를 유지합니다. 신규 등록 실패 시 해당 키를 해제하며, 정리에도 실패하면 접속 해제 후 다시 접속합니다. 로그아웃·정상 종료 시에는 유효한 세션에서 등록 키를 먼저 해제합니다.

`OnReceiveRealData`에서 서비스 코드, 바이트 배열, 223바이트 길이와 본문의 `shcode`를 확인합니다. 이벤트 안에서 본문을 복사하고 `Helper.ByteToObject`로 [`S3T.OutBlock`](../../../../../sdk/structs/csharp/S3T.cs)에 변환합니다. Packet 파일은 `Packet/S3T.cs`로 링크합니다. 화면에는 최신 체결과 유효 수신 건수를 표시합니다.
