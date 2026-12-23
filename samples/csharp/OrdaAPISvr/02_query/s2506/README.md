# FNG 재무제표 (s2506)

VS2010에서 OrdaAPISvr-s2506-FinancialStatements.sln을 열어 Debug 또는 Release x86으로 빌드합니다. .NET Framework 4 Client Profile과 등록된 x86 OrdaAPISvr 타입 라이브러리가 필요합니다. 접속과 로그인 후 **처음 조회**를 누릅니다.

## 입력과 확인 항목

종목코드 gicode(최대 7바이트)는 접두사 없이 입력값 그대로 보냅니다. 회계년월 gs_ym은 YYYYMM이며 생략 시 공백 6바이트입니다. 기본 선택이 없는 gubun은 0 요약대차대조표, 1 요약손익계산서, 2 현금흐름표 중 선택합니다. 연월 생략 허용 여부와 결산년월 5개에 대응하는 항목별 값을 확인하세요.

문자 입력의 남는 공간은 ASCII 공백으로 채웁니다. MainForm.cs의 [QueryClick](MainForm.cs#L403)에서 요청을 구성하고 [OnReceiveData](MainForm.cs#L475)에서 응답을 처리합니다.

## 전문과 수신

Header A, Block 1, Attr 1 (각 필드 직후 1바이트, 입력은 공백). Sample XML과 제품 BinD XML은 동일합니다. 압축과 별도 건수 필드는 없습니다.

s2506InBlock 17바이트, s2506OutBlock 35바이트, s2506OutBlock1 151바이트.

OutBlock은 고정이며 OutBlock1과 독립적으로 표시합니다. OutBlock1은 첫 바이트부터 수신 길이를 151로 나눕니다. 0바이트는 0건이며 나머지가 있으면 오류입니다. 모든 행을 수신별로 표시합니다.

고정 블록은 길이가 일치할 때마다 수신 번호와 함께 추가합니다.

공개 COM 이벤트에 연속 플래그와 다음 키, 요청 해제 통지가 없어 최초 조회만 제공합니다. 메시지만으로 완료를 판단하지 않습니다. SDK 타임아웃 또는 30초 대기 종료 후 재조회할 수 있습니다.

실제 서버 테스트 대기 중입니다. 빈 응답, 블록별 순서·횟수, 중복 또는 분할 여부, 메시지 순서와 재조회를 확인하세요.
