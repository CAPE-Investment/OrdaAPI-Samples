# t3087 — 위클리옵션마스터조회(t3087)

OrdaAPISvr.dll의 COM 인터페이스로 조회하는 Windows Forms Sample입니다.

## 실행

1. Visual Studio 2010, .NET Framework 4.0 Client Profile, Visual C++ 2010 SP1 런타임(x86)을 준비합니다.
2. `sdk/bin/OrdaAPISvr.dll`을 32비트 COM 서버로 등록합니다. [등록 및 해제 절차](../../01_connection/login/README.md#com-등록)
3. `OrdaAPISvr-t3087-WeeklyOptionsMaster.sln`을 열고 x86 구성으로 빌드한 뒤 F5를 누릅니다.
4. **접속**, **로그인** 후 오른쪽에서 조회합니다. 입력 없이 조회합니다. 전문의 `dummy` 4바이트와 Attr는 공백으로 전송합니다.

## 전문과 응답

[MainForm.cs](MainForm.cs)의 `QueryClick`은 [`t3087.InBlock`](../../../../../sdk/structs/csharp/t3087.cs)을 `Helper.objectToByte`로 변환해 5바이트 본문과 빈 NextKey를 보냅니다. Packet 파일은 프로젝트의 `Packet/t3087.cs`로 링크합니다.

`OnReceiveData`는 `t3087OutBlock`의 길이를 확인하고 `Helper.ByteToObject`로 52바이트 레코드를 변환합니다. 건수는 본문 길이를 레코드 크기로 나누어 계산하며, 0건을 포함해 정상 수신된 전체 레코드를 표시합니다. 서버 메시지만 도착하면 데이터 또는 타임아웃을 기다립니다.

최초 조회만 지원합니다. C++ Sample에도 입력으로 되돌릴 출력 커서의 매핑이 없으며, 공개 COM 이벤트는 네이티브 응답 헤더의 연속 플래그를 전달하지 않습니다.
