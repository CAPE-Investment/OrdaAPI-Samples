# OrdaAPI-d8316-StockBalance

주식잔고2 조회 Win32 C++ 샘플입니다. XML과 SDK 헤더의 필드 이름, 순서, 길이 및 속성 바이트가 일치합니다.

- Header Type D, block 미지정(비블록), attr 1
- Visual Studio 2010, v100, Win32(x86), Debug / Release, Multi-Byte, C++03

## 빌드 및 실행

1. 솔루션을 열고 Debug 또는 Release와 Win32를 선택한 뒤 빌드합니다.
2. Visual Studio에서 실행하거나 작업 디렉터리를 저장소의 sdk/bin으로 설정해 실행합니다.
3. 서버와 로그인 정보를 입력하고 로그인한 뒤 조회 조건을 설정하고 처음 조회를 누릅니다.

## 입력

| 필드 | 설명 | 길이 | 기본값 및 코드 |
|---|---|---:|---|
| accno | 계좌번호 | 11 | 입력 필요 |
| passwd | 비밀번호 | 8 | 입력 필요 |
| prcgb | 단가구분 | 1 | 1 / 1 평균단가, 2 BEP단가, 3 전일종가 |
| chegb | 체결구분 | 1 | ASCII 공백 |
| dangb | 단일가구분 | 1 | ASCII 공백 |
| charge | 제비용포함여부 | 1 | 0 / 0 제비용미포함, 2 제비용포함 |
| tongsingb | 통신구분 | 1 | 0 |
| cts_expcode | CTS_종목번호 | 22 | ASCII 공백 (최초 요청) |
| exchange | 거래소구분 | 1 | 3 / 1 KRX, 2 NXT, 3 통합 |

입력 본문 전체를 ASCII 공백으로 초기화하고 문자열 그대로 복사합니다. 계좌번호와 종목번호의 선행 0을 보존합니다.
거래소는 KRX(1), NXT(2), 통합(3)입니다. 체결구분, 단일가구분, 통신구분은 XML 기본값을 사용하며 추가 코드값은 서버 확인 대상입니다.
계좌 비밀번호는 마스킹 입력으로 받아 기존 조회 샘플처럼 SDK 요청 구조체에 복사하고 호출 후 버퍼를 지웁니다. 전문 암호화는 제품 런타임의 TR 설정을 따릅니다.

## 출력

- d8316OutBlock (65바이트, 고정 합계 영역). dtsunik, mamt, sunamt1, cts_expcode.
- d8316OutBlock1 (198바이트, 반복 ListView). expcode, jangb, janqty, mdposqt, pamt, mamt, sinamt, lastdt, sysprocseq, loandt, hname, marketgb, janrt, price, sininter, sinrate, sfee, diff.

제품 SDK의 CServiceIO::SetReceiveData 순서에 따라 고정 출력 뒤 ASCII 5바이트 반복 건수를 읽습니다. 전체 본문 길이가 건수와 일치할 때만 처리합니다. 수신 건수와 표시 건수를 별도로 표시하며 ListView는 최대 200행입니다. 금액과 가격은 부호와 소수점이 보존되는 문자열입니다.

## 연속조회 및 실제 서버 확인

Type D 응답의 szPNFlag가 1일 때 헤더 szContKey의 18바이트를 공백까지 보존하여 다섯 번째 인자로 전달합니다. SDK에 정의된 동명 본문 키 cts_expcode도 응답에서 그대로 복사합니다. 사용한 헤더·본문 키 조합이 다시 오거나 필수 키가 비면 종료합니다.

실제 서버에서 요청 조건과 초기값, 수신 본문 길이, 0건 응답, 응답 메시지를 확인해야 합니다. 첫 페이지와 다음 페이지의 키 재전달 및 마지막 페이지 처리도 확인해야 합니다.

오프라인 검증은 샘플 폴더에서 python tests/run-offline.py로 실행합니다. 이 검증은 격리된 가짜 DLL로 수행합니다.
