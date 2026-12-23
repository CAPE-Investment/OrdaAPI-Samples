# 주식선물투자자 시간별 동향 (s2106)

VS2010에서 OrdaAPISvr-s2106-StockFuturesInvestorTrends.sln을 열어 Debug 또는 Release x86으로 빌드합니다. .NET Framework 4 Client Profile과 등록된 x86 OrdaAPISvr 타입 라이브러리가 필요합니다. 접속과 로그인 후 **처음 조회**를 누릅니다.

## 입력과 확인 항목

s2105의 기초자산코드 eitem(최대 10바이트)을 입력합니다. flag는 1 금액·2 수량, unit은 1 백만원·2 억원, jnilflag는 1 당일·2 전일이며 모두 기본값 1입니다. 최초 cont는 공백 20바이트입니다. 응답 cont를 표시하지만 재전달과 종료 조건이 불명확합니다. 투자자별 합계와 시간별 상세의 단위를 확인하세요.

문자 입력의 남는 공간은 ASCII 공백으로 채웁니다. MainForm.cs의 [QueryClick](MainForm.cs#L404)에서 요청을 구성하고 [OnReceiveData](MainForm.cs#L480)에서 응답을 처리합니다.

## 전문과 수신

Header A, Block 1, Attr 1 (각 필드 직후 1바이트, 입력은 공백). Sample XML과 제품 BinD XML은 동일합니다. 압축과 별도 건수 필드는 없습니다.

s2106InBlock 38바이트, s2106OutBlock 567바이트, s2106OutBlock1 198바이트.

OutBlock은 고정이며 OutBlock1과 독립적으로 표시합니다. OutBlock1은 첫 바이트부터 수신 길이를 198로 나눕니다. 0바이트는 0건이며 나머지가 있으면 오류입니다. 모든 행을 수신별로 표시합니다.

고정 블록은 길이가 일치할 때마다 수신 번호와 함께 추가합니다.

공개 COM 이벤트에 연속 플래그와 다음 키, 요청 해제 통지가 없어 최초 조회만 제공합니다. 메시지만으로 완료를 판단하지 않습니다. SDK 타임아웃 또는 30초 대기 종료 후 재조회할 수 있습니다.

실제 서버 테스트 대기 중입니다. 빈 응답, 블록별 순서·횟수, 중복 또는 분할 여부, 메시지 순서와 재조회를 확인하세요.
