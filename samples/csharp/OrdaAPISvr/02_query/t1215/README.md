# 예상체결가등락율상위조회(t1215)

Visual Studio 2010에서 `OrdaAPISvr-t1215-ExpectedTopPriceChanges.sln`을 열고 Debug 또는 Release의 x86 구성을 선택합니다. .NET Framework 4 Client Profile과 등록된 32비트 OrdaAPISvr 타입 라이브러리를 사용합니다. 실행 위치에서 SDK를 찾지 못하면 `sdk/bin`의 절대 경로를 첫 번째 인자로 지정합니다.

접속과 로그인을 마친 후 **처음 조회**를 누릅니다. 실제 서버 결과는 사용자 테스트 대기 상태입니다.

- Header Type A, Block 사용, Attr 사용. `t1215InBlock` 57바이트, `t1215OutBlock` 5바이트, `t1215OutBlock1` 146바이트.
- 각 반복 블록의 첫 레코드는 오프셋 0입니다. 건수는 콜백 데이터 길이를 해당 블록의 레코드 크기로 나눠 계산합니다. 0바이트 반복 블록은 0건으로 표시합니다.
- 공개 COM 이벤트에 C++의 `RELEASE_DATA`와 `szPNFlag`가 없어 최초 조회만 제공합니다. 정의된 블록이 한 번씩 표시되면 조회 버튼을 다시 활성화합니다. 같은 이름의 추가 콜백은 알림을 남기고 첫 블록을 유지합니다. 실제 서버의 분할 전달 여부와 0건 블록 전달 여부는 테스트가 필요합니다.

## 제품 BinD 전문과의 차이

Sample XML·Header와 C++ 샘플은 5바이트 고정 `t1215OutBlock` 및 레코드당 146바이트 반복 `t1215OutBlock1`을 사용합니다. 제품 `Output/BinD/sys/t1215.xml`은 두 블록의 이름을 모두 `t1215OutBlock`으로 정의합니다. 이 샘플은 Sample 정의의 블록명을 사용하므로 제품 BinD 환경의 콜백 호환성은 미확인입니다. 제품 XML에는 입력 기본값과 `STKMKT`, `T1215_SIGN`, `T1215_JB`, `T1215_VL` 참조가 없습니다. 화면 선택값과 기본값은 C++ 샘플 및 Sample `codes.xml`을 따릅니다.
