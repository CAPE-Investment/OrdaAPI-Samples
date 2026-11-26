# OrdaAPI-d8800-FuturesOptionsBalance

선물/옵션잔고 조회 Win32 C++ 샘플입니다. XML과 SDK 헤더의 필드 이름, 순서, 길이 및 속성 바이트가 일치합니다.

- Header Type C, block 미지정(비블록), attr 1
- Visual Studio 2010, v100, Win32(x86), Debug / Release, Multi-Byte, C++03

## 빌드 및 실행

1. 솔루션을 열고 Debug 또는 Release와 Win32를 선택한 뒤 빌드합니다.
2. Visual Studio에서 실행하거나 작업 디렉터리를 저장소의 sdk/bin으로 설정해 실행합니다.
3. 서버와 로그인 정보를 입력하고 로그인한 뒤 조회 조건을 설정하고 처음 조회를 누릅니다.

## 입력

| 필드 | 설명 | 길이 | 기본값 및 코드 |
|---|---|---:|---|
| accno | 계좌번호 | 11 | 입력 필요 |
| expcode | 종목번호 | 8 | ASCII 공백 |
| cts_medocd | CTS_매매구분 | 1 | ASCII 공백 (최초 요청) |

입력 본문 전체를 ASCII 공백으로 초기화하고 문자열 그대로 복사합니다. 계좌번호와 종목번호의 선행 0을 보존합니다.

## 출력

- d8800OutBlock (68바이트, 고정 합계 영역). tdtsunik, cts_expcode, cts_medocd, tappamt, tsunik.
- d8800OutBlock1 (157바이트, 반복 ListView). expcode, medosu, jqty, cqty, pamt, mamt, medocd, dtsunik, sysprocseq, price, appamt, dtsunik1, sunikrt.

제품 SDK의 CServiceIO::SetReceiveData 순서에 따라 고정 출력 뒤 ASCII 5바이트 반복 건수를 읽습니다. 전체 본문 길이가 건수와 일치할 때만 처리합니다. 수신 건수와 표시 건수를 별도로 표시하며 ListView는 최대 200행입니다. 금액과 가격은 부호와 소수점이 보존되는 문자열입니다.

## 연속조회 및 실제 서버 확인

최초 조회를 제공합니다. 응답 cts_expcode가 다음 요청 expcode에 대응하는지 확인할 수 없습니다. 현재 XML과 SDK 헤더는 Type C이고, 로컬 SDK 및 제품 BinD의 trinfo.dat는 Type D입니다. 제품은 서버 TR 목록을 수신하므로 실제 적용 헤더를 서버에서 확인해야 합니다.

실제 서버에서 요청 조건과 초기값, 수신 본문 길이, 0건 응답, 응답 메시지를 확인해야 합니다.

오프라인 검증은 샘플 폴더에서 python tests/run-offline.py로 실행합니다. 이 검증은 격리된 가짜 DLL로 수행합니다.
