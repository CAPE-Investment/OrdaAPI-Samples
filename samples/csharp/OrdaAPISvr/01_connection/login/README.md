# OrdaAPISvr C# 접속 및 로그인 Sample

OrdaAPISvr.dll의 서버 접속, 로그인, 계좌 조회와 세션 종료를 보여 주는 Windows Forms Sample입니다. 화면은 솔루션 탐색기의 `MainForm.cs`를 디자이너로 열어 수정할 수 있습니다.

## 개발 및 실행 환경

- Windows, **Visual Studio 2010**, **.NET Framework 4.0 Client Profile**, **C# 4.0**, **x86** 구성
- 빌드에는 .NET Framework 4.0 참조 어셈블리와 Windows SDK 7.0A의 .NET Framework 4.0 도구를 사용합니다. 실행은 대상 Windows에서 지원되는 .NET Framework 4.x 런타임을 사용하세요. [Windows와 .NET Framework 버전](https://learn.microsoft.com/dotnet/framework/install/versions-and-dependencies)
- Microsoft Visual C++ **2010 SP1 Redistributable (x86)**. SDK는 `ATL100.dll`, `MSVCR100.dll`, `MSVCP100.dll`을 사용합니다. [Microsoft VC++ 런타임 다운로드](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist)
- SDK는 저장소의 `sdk/bin`을 사용합니다. 두 Orda DLL, 인증·통신 관련 의존 DLL과 `sys` 디렉터리는 SDK의 배치대로 유지하세요.

## COM 등록

64비트 Windows에서 관리자 권한 명령 프롬프트를 열고 **저장소 루트**에서 실행합니다. 이미 다른 위치의 OrdaAPISvr가 등록되어 있다면 경로를 먼저 확인하세요. 같은 CLSID를 새 경로로 등록하면 그 등록을 공유하는 다른 프로그램에도 영향을 줍니다.

```bat
reg query "HKCR\CLSID\{5B6B12CD-3063-4CD2-8FE7-24FF6BE3A1B3}\InprocServer32" /reg:32
"%SystemRoot%\SysWOW64\regsvr32.exe" "%CD%\sdk\bin\OrdaAPISvr.dll"
```

이 SDK 등록을 제거할 때는 현재 등록이 해당 SDK DLL을 가리키는지 확인한 뒤 다음 명령을 사용합니다. 32비트 Windows에서는 등록과 제거에 `%SystemRoot%\System32\regsvr32.exe`를 사용합니다.

```bat
"%SystemRoot%\SysWOW64\regsvr32.exe" /u "%CD%\sdk\bin\OrdaAPISvr.dll"
```

Sample은 32비트 등록 경로를 확인합니다. 등록과 등록 해제는 사용자가 위 명령으로 수행합니다.

## 빌드 및 실행

1. 위 절차로 SDK DLL을 등록한 뒤 Visual Studio에서 `OrdaAPISvr-Login.sln`을 엽니다. 프로젝트의 `OrdaAPISvrLib` COM 참조는 등록된 32비트 타입 라이브러리를 사용합니다. Visual Studio가 표준 COM 참조 처리 중 `TlbImp.exe`로 Interop 어셈블리를 생성합니다.
2. `Debug | x86` 또는 `Release | x86`을 선택하고 F5로 실행합니다. 시작 프로젝트가 지정되어 있지 않으면 솔루션 탐색기에서 `OrdaAPISvr-Login`을 우클릭하고 **시작 프로젝트로 설정**을 선택합니다. 빌드 폴더의 EXE를 직접 실행할 수도 있습니다. 실행 파일은 상위 경로에서 저장소의 `sdk/bin`을 찾습니다. 별도 위치에서 실행한다면 첫 인자로 SDK **디렉터리**를 지정하고 EXE와 생성된 Interop DLL을 같은 폴더에 둡니다.
3. 개발서버 또는 운영서버를 선택하고 서버 주소와 포트를 확인한 뒤 **접속**을 누릅니다. 기본 포트는 8080이며 주소와 포트는 변경할 수 있습니다.
4. 로그인 ID와 두 비밀번호를 입력하고 **로그인**을 누릅니다. 비밀번호는 마스킹되며 요청 후 입력란에서 지워집니다. 두 비밀번호가 모두 입력되면 제품은 ID 로그인 경로를 사용하고, 그 외에는 클라우드 인증 경로를 선택합니다. 클라우드 인증에서는 SDK가 인증 창을 표시할 수 있습니다.
5. 상태, 계좌 목록, 결과 메시지를 확인합니다. **로그아웃** 또는 **접속 해제**를 누르거나 창을 닫아 종료합니다. DLL 내부 동기 호출 중에는 창의 응답이 잠시 지연될 수 있습니다.

## API 흐름과 이벤트

1. STA 폼이 표시될 때 COM 객체를 생성하고 이벤트 네 개를 구독합니다. `Initialize`에는 OrdaAPI.dll이 있는 SDK 디렉터리를 전달합니다.
2. `Connect` 반환값과 `OnConnect` 결과를 확인하고 `IsConnected`로 접속 상태를 조회합니다.
3. `Login` 반환값은 요청 단계의 결과입니다. 메시지 루프를 유지하면서 `OnLogin`을 최대 60초 기다립니다. 성공 이벤트와 `IsLogin`을 확인한 뒤 `GetAccountCount`, `GetAccountNoName`으로 계좌를 표시합니다.
4. **로그아웃**은 `Logout`을 호출하고 `OnLogout`을 짧게 기다립니다. **접속 해제** 또는 창 닫기는 로그인 상태에 따라 `Logout`을 요청하고 `Disconnect`를 호출합니다. 창을 닫을 때 `Finalize`, 이벤트 구독 해제, COM 객체 해제 순서로 정리합니다.

로그인 ID와 두 비밀번호는 제품의 내부 버퍼 크기에 맞춰 Windows ANSI 기준 각 15바이트 이하로 입력합니다. 접속 결과 코드와 로그인 메시지는 화면에 표시하며 입력한 인증정보는 가립니다. 프로그램 출력에는 계좌 번호와 계좌명이 포함됩니다.
