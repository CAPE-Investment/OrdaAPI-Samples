# 업종별종목시세(t1258)

Visual Studio 2010에서 `OrdaAPISvr-t1258-IndustryStocks.sln`을 열고 Debug 또는 Release의 x86 구성을 선택합니다. .NET Framework 4 Client Profile과 등록된 32비트 OrdaAPISvr 타입 라이브러리를 사용합니다. 실행 위치에서 SDK를 찾지 못하면 `sdk/bin`의 절대 경로를 첫 번째 인자로 지정합니다.

접속과 로그인을 마친 후 **처음 조회**를 누릅니다. 실제 서버 결과는 사용자 테스트 대기 상태입니다.

- Header Type A, Block 사용, Attr 사용. `t1258InBlock` 20바이트, `t1258OutBlock` 42바이트, `t1258OutBlock1` 181바이트.
- 각 반복 블록의 첫 레코드는 오프셋 0입니다. 건수는 콜백 데이터 길이를 해당 블록의 레코드 크기로 나눠 계산합니다. 0바이트 반복 블록은 0건으로 표시합니다.
- 공개 COM 이벤트에 C++의 `RELEASE_DATA`와 `szPNFlag`가 없어 최초 조회만 제공합니다. 정의된 블록이 한 번씩 표시되면 조회 버튼을 다시 활성화합니다. 같은 이름의 추가 콜백은 알림을 남기고 첫 블록을 유지합니다. 실제 서버의 분할 전달 여부와 0건 블록 전달 여부는 테스트가 필요합니다.

제품 BinD XML에는 거래소 기본값과 `EXCHANGE` 참조가 있지만, Sample XML의 업종코드·구분·종목코드·다음 키 기본값 및 `T1258` 참조가 없습니다. 화면은 Sample `codes.xml` 및 C++ 샘플의 구분과 기본값을 사용합니다. 고정 블록에서 `ContiKey`를 표시하며 최초 요청에서는 이 필드를 공백으로 보냅니다.
