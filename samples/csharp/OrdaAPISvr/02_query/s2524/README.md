# 뉴스본문조회 (s2524)

VS2010에서 OrdaAPISvr-s2524-NewsContent.sln을 열어 Debug 또는 Release x86으로 빌드합니다. .NET Framework 4 Client Profile과 등록된 x86 OrdaAPISvr 타입 라이브러리가 필요합니다. 접속과 로그인 후 **처음 조회**를 누릅니다.

## 입력과 확인 항목

뉴스번호 sNewsno(최대 24바이트)는 선행 0과 구분 문자를 유지합니다. XML상 OutBlock과 OutBlock1은 반복, OutBlock2는 고정입니다. C++ 샘플처럼 관련 종목·본문·제목을 각각 원문으로 누적하므로 정의 크기로 나누거나 건수를 계산하지 않습니다. 빈 조각은 기존 내용을 유지합니다. 수신별 길이와 누적 길이를 로그에 남깁니다. 대기 복사본 포함 블록별 최대 8 MiB입니다. 첫 NUL 앞까지 CP949로 표시합니다. 수신 경계의 한글, 공백, 줄바꿈, 제목과 본문의 전달 순서를 확인하세요.

문자 입력의 남는 공간은 ASCII 공백으로 채웁니다. MainForm.cs의 [QueryClick](MainForm.cs#L404)에서 요청을 구성하고 [OnReceiveData](MainForm.cs#L465)에서 응답을 처리합니다.

## 전문과 수신

Header A, Block 1, Attr 없음. Sample XML과 제품 BinD XML은 동일합니다. 압축과 별도 건수 필드는 없습니다.

s2524InBlock 24바이트, s2524OutBlock 6바이트, s2524OutBlock1 100바이트, s2524OutBlock2 300바이트.

공개 COM 이벤트에 연속 플래그와 다음 키, 요청 해제 통지가 없어 최초 조회만 제공합니다. 메시지만으로 완료를 판단하지 않습니다. SDK 타임아웃 또는 30초 대기 종료 후 재조회할 수 있습니다.

실제 서버 테스트 대기 중입니다. 빈 응답, 블록별 순서·횟수, 중복 또는 분할 여부, 메시지 순서와 재조회를 확인하세요.
