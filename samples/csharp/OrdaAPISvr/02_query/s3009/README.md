# 주식선물 현재가 조회 (s3009)

VS2010에서 OrdaAPISvr-s3009-StockFuturesQuote.sln을 열어 Debug 또는 Release x86으로 빌드합니다. .NET Framework 4 Client Profile과 등록된 x86 OrdaAPISvr 타입 라이브러리가 필요합니다. 접속과 로그인 후 **처음 조회**를 누릅니다.

## 입력과 확인 항목

주식선물 단축코드 focode는 영문 대문자와 숫자 8자리입니다. 한글명과 현재가·등락률·미결제약정·기초자산 호가 등 72개 필드의 값과 단위를 확인하세요. 반복 출력은 없습니다.

문자 입력의 남는 공간은 ASCII 공백으로 채웁니다. MainForm.cs의 [QueryClick](MainForm.cs#L400)에서 요청을 구성하고 [OnReceiveData](MainForm.cs#L452)에서 응답을 처리합니다.

## 전문과 수신

Header A, Block 1, Attr 1 (각 필드 직후 1바이트, 입력은 공백). Sample XML과 제품 BinD XML은 동일합니다. 압축과 별도 건수 필드는 없습니다.

s3009InBlock 9바이트, s3009OutBlock 628바이트.

고정 블록은 길이가 일치할 때마다 수신 번호와 함께 추가합니다.

공개 COM 이벤트에 연속 플래그와 다음 키, 요청 해제 통지가 없어 최초 조회만 제공합니다. 메시지만으로 완료를 판단하지 않습니다. SDK 타임아웃 또는 30초 대기 종료 후 재조회할 수 있습니다.

기존 s3009 주식선물 현재가 조회는 실제 서버 테스트를 완료했습니다.
