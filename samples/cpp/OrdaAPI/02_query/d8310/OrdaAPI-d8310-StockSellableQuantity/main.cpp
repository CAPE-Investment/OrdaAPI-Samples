// 읽는 순서: WinMain 초기화 → 공통 로그인 통지 → 조회 요청 → 수신 → 해제 → 다음 조회 또는 종료.
// VS2010 v100 / Win32 / MultiByte / C++03. 공통 Helper는 변경하지 않습니다.
#include "../../../common/OrdaSampleCommon.h"
#include "d8310.h"
#include <string.h>
#include <stdio.h>
#include <limits.h>
#include <commctrl.h>
#include <string>
#include <vector>
#include <deque>

namespace Common = OrdaSampleCommon;
const char SERVICE_CODE[] = NAME_d8310;
const wchar_t SERVICE_TITLE[] = L"주식잔고-매도가능수량조회(d8310)";
const int QUERY_BUTTON = 300, DISPLAY_LIMIT = 200;
HWND g_inputs[4], g_queryButton, g_list, g_counts;
int g_requestId = -1, g_recordCount = 0;
BOOL g_submitting = FALSE, g_processing = FALSE, g_closing = FALSE;
BOOL g_closeRequested = FALSE, g_receivedData = FALSE, g_queryError = FALSE;
// RequestData 안에서 재진입한 통지는 빌린 버퍼가 유효할 때 복사합니다.
struct Notification
{
    UINT message;
    WPARAM kind;
    int id, systemError;
    BOOL malformed;
    RP_DATA_INFO response;
    std::vector<unsigned char> data;
    std::string code, text;
    Notification() : message(0), kind(0), id(-1), systemError(0), malformed(FALSE) {}
};
std::deque<Notification> g_pending;

// 고정 길이 문자열의 표시용 복사본만 만듭니다. 가격을 숫자로 변환하지 않습니다.
std::string Field(const void *data, int width)
{
    std::string value((const char *)data, width);
    while (!value.empty() && (value[value.size() - 1] == ' ' || value[value.size() - 1] == 0))
        value.erase(value.size() - 1);
    size_t first = value.find_first_not_of(' ');
    if (first == std::string::npos) return std::string();
    if (first != std::string::npos)
        value.erase(0, first);
    for (size_t i = 0; i < value.size(); ++i)
        if ((unsigned char)value[i] < 32)
            value[i] = '?';
    return value;
}

void UpdateQueryButton()
{
    BOOL idle = !g_closing && !g_submitting && !g_processing && !Common::IsBusy() &&
                g_requestId < 0;
    EnableWindow(g_queryButton, idle && Common::IsReady());
    for (int i = 0; i < _countof(g_inputs); ++i) EnableWindow(g_inputs[i], idle);
}

void ClearOutput()
{
    ListView_DeleteAllItems(g_list);
    SetWindowTextW(g_counts, L"수신 0건 / 표시 0건");
    g_recordCount = 0;
}

// 실제 SDK 멤버에 직접 복사하며 속성 바이트는 공백으로 유지합니다.
BOOL CopyInput(HWND control, char *field, int width, BOOL combo = FALSE)
{
    if (combo)
    {
        LRESULT selected = SendMessage(control, CB_GETCURSEL, 0, 0);
        if (selected == CB_ERR) return FALSE;
        LRESULT code = SendMessage(control, CB_GETITEMDATA, selected, 0);
        if (code == CB_ERR || width != 1) return FALSE;
        field[0] = (char)code;
        return TRUE;
    }

    char value[32] = {0};
    int length = GetWindowTextLengthA(control);
    BOOL valid = length <= width && GetWindowTextA(control, value, sizeof(value)) == length;
    if (valid) memcpy(field, value, length);
    SecureZeroMemory(value, sizeof(value));
    return valid;
}

BOOL ValidDate(const char *data)
{
    if (memcmp(data, "        ", 8) == 0) return TRUE;
    int date = 0;
    for (int i = 0; i < 8; ++i)
    {
        if (data[i] < '0' || data[i] > '9') return FALSE;
        date = date * 10 + data[i] - '0';
    }
    SYSTEMTIME day = {0};
    day.wYear = (WORD)(date / 10000);
    day.wMonth = (WORD)(date / 100 % 100);
    day.wDay = (WORD)(date % 100);
    const int days[] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    int year = day.wYear;
    BOOL leap = year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
    return year > 0 && day.wMonth >= 1 && day.wMonth <= 12 && day.wDay >= 1 &&
           day.wDay <= days[day.wMonth - 1] + (day.wMonth == 2 && leap ? 1 : 0);
}

BOOL BuildInput(d8310InBlock &input)
{
    memset(&input, ' ', sizeof(input));
    if (!CopyInput(g_inputs[0], input.accno, sizeof(input.accno))) return FALSE;
    if (memcmp(input.accno, "           ", sizeof(input.accno)) == 0) return FALSE;
    if (!CopyInput(g_inputs[1], input.expcode, sizeof(input.expcode))) return FALSE;
    if (!CopyInput(g_inputs[2], input.jangb, sizeof(input.jangb), TRUE)) return FALSE;
    if (!CopyInput(g_inputs[3], input.loandt, sizeof(input.loandt))) return FALSE;
    if (!ValidDate(input.loandt)) return FALSE;
    return TRUE;
}

void SetCell(int row, int column, const std::string &text)
{
    LVITEMA item = {0};
    item.mask = LVIF_TEXT;
    item.iItem = row;
    item.iSubItem = column;
    item.pszText = const_cast<char *>(text.c_str());
    if (column == 0)
        SendMessageA(g_list, LVM_INSERTITEMA, 0, (LPARAM)&item);
    else
        SendMessageA(g_list, LVM_SETITEMTEXTA, row, (LPARAM)&item);
}

// 비블록 SDK 처리와 동일하게 고정 출력 다음의 ASCII 5바이트 건수를 읽습니다.
BOOL ParseCount(const unsigned char *text, int &count)
{
    bool digit = false, trailing = false;
    count = 0;
    for (int i = 0; i < 5; ++i)
    {
        char c = text[i];
        if (c == ' ') { if (digit) trailing = true; }
        else if (c >= '0' && c <= '9' && !trailing)
        {
            digit = true;
            count = count * 10 + c - '0';
        }
        else return FALSE;
    }
    return digit;
}

BOOL ValidBody(const RP_DATA_INFO *response)
{
    const int countOffset = 0;
    const int rowOffset = countOffset + 5;
    if (!response || !response->lpData || response->nDataLength < rowOffset ||
        !Field(response->szBlockName, sizeof(response->szBlockName)).empty()) return FALSE;

    int count;
    return ParseCount(response->lpData + countOffset, count) &&
           (size_t)response->nDataLength == rowOffset + count * sizeof(d8310OutBlock);
}

BOOL ReceiveData(const RP_DATA_INFO *response)
{
    if (!response || response->nRqID != g_requestId || g_requestId < 0) return FALSE;
    if (Field(response->Header.szTrCode, sizeof(response->Header.szTrCode)) != SERVICE_CODE ||
        !ValidBody(response)) return FALSE;
    if (response->Header.szRetFlag[0] >= '1' && response->Header.szRetFlag[0] <= '9') return FALSE;

    const unsigned char *countText = response->lpData;
    int count;
    if (!ParseCount(countText, count)) return FALSE;
    if (count > INT_MAX - g_recordCount) return FALSE;

    // 첫 200건만 표시하고 전체 건수와 응답 본문의 연속키는 별도로 보존합니다.
    const unsigned char *rows = countText + 5;
    for (int row = 0; row < count && g_recordCount + row < DISPLAY_LIMIT; ++row)
    {
        d8310OutBlock output;
        memcpy(&output, rows + row * sizeof(output), sizeof(output));
        SetCell(g_recordCount + row, 0, Field(output.expcode, sizeof(output.expcode)));
        SetCell(g_recordCount + row, 1, Field(output.jangb, sizeof(output.jangb)));
        SetCell(g_recordCount + row, 2, Field(output.janqty, sizeof(output.janqty)));
        SetCell(g_recordCount + row, 3, Field(output.mdposqt, sizeof(output.mdposqt)));
        SetCell(g_recordCount + row, 4, Field(output.mamt, sizeof(output.mamt)));
        SetCell(g_recordCount + row, 5, Field(output.sinamt, sizeof(output.sinamt)));
        SetCell(g_recordCount + row, 6, Field(output.loandt, sizeof(output.loandt)));
        SetCell(g_recordCount + row, 7, Field(output.hname, sizeof(output.hname)));
    }
    g_recordCount += count;
    return TRUE;
}

void ShowOutput()
{
    wchar_t count[80];
    swprintf_s(count, L"수신 %d건 / 표시 %d건", g_recordCount, ListView_GetItemCount(g_list));
    SetWindowTextW(g_counts, count);
}

void ReleaseActiveRequest()
{
    int id = g_requestId;
    g_requestId = -1; // 해제 함수 안의 재진입에서도 같은 요청을 다시 해제하지 않습니다.
    if (id >= 0 && Common::Api())
        Common::Api()->ReleaseRequestData(id);
}

void ProcessNotification(Notification &item)
{
    if (g_closing || g_requestId < 0 || item.id != g_requestId)
        return;
    if (item.message == Common::API_MESSAGE_BASE + WM_TIMEOUT_DATA)
    {
        g_queryError = TRUE;
        ReleaseActiveRequest();
        ClearOutput();
        Common::SetResult(L"조회 응답 시간이 초과되었습니다. 자동 재조회하지 않습니다.");
    }
    else if (item.kind == REQUEST_DATA)
    {
        item.response.lpData = item.data.empty() ? NULL : &item.data[0];
        if (item.malformed || !ReceiveData(&item.response))
        {
            g_queryError = TRUE;
            Common::SetResult(L"응답 서비스·블록·길이 또는 서버 오류를 확인하십시오.");
            if (item.malformed)
                Common::SetResult(L"조회 응답 데이터가 없거나 길이가 맞지 않습니다.");
        }
        else
        {
            g_receivedData = TRUE;
            if (!g_queryError)
                Common::SetResult(L"조회 응답을 수신했습니다. 요청 해제 통지를 기다립니다.");
        }
    }
    else if (item.kind == MESSAGE_DATA || item.kind == SYSTEM_ERROR_DATA)
    {
        Common::SetServerResult(item.code.c_str(), item.text.c_str());
        if (item.malformed || item.systemError || item.kind == SYSTEM_ERROR_DATA)
            g_queryError = TRUE;
        // 제품은 nIsSystemError==1인 메시지를 해제할 때 해당 요청도 해제합니다.
        // 메시지 형식 오류와 SDK의 원본 시스템 오류 값은 구분합니다.
        if (item.systemError == 1)
        {
            g_requestId = -1;
            ClearOutput();
        }
    }
    else if (item.kind == RELEASE_DATA)
    {
        ReleaseActiveRequest();
        if (!g_receivedData)
        {
            g_queryError = TRUE;
            Common::SetResult(L"출력 본문을 확인할 수 없습니다.");
        }
        if (g_queryError) ClearOutput();
        ShowOutput();
        if (!g_queryError)
            Common::SetResult(L"조회 완료.");
    }
}

// 메시지는 즉시 해제하고, 데이터는 SDK 소유 버퍼에서 복사해 순서대로 처리합니다.
void CaptureNotification(UINT message, WPARAM kind, LPARAM parameter)
{
    Notification item;
    item.message = message;
    item.kind = kind;
    if (message == Common::API_MESSAGE_BASE + WM_TIMEOUT_DATA || kind == RELEASE_DATA)
        item.id = (int)parameter;
    else if (kind == REQUEST_DATA)
    {
        if (g_closing || (g_requestId < 0 && !g_submitting))
            return;
        const RP_DATA_INFO *response = (const RP_DATA_INFO *)parameter;
        if (!response)
            return;
        item.id = response->nRqID;
        item.response = *response;
        item.response.lpData = NULL;
        item.malformed = !ValidBody(response);
        if (!item.malformed && response->nDataLength > 0)
            item.data.assign(response->lpData, response->lpData + response->nDataLength);
    }
    else if (kind == MESSAGE_DATA || kind == SYSTEM_ERROR_DATA)
    {
        const MSG_PACKET *packet = (const MSG_PACKET *)parameter;
        if (!packet)
            return;
        item.id = packet->nRqID;
        item.systemError = packet->nIsSystemError;
        item.code = Field(packet->szCode, sizeof(packet->szCode));
        item.malformed = packet->nMsgLength < 0 || packet->nMsgLength > 4096 ||
                         (packet->nMsgLength > 0 && !packet->lpszMessageData);
        item.text = item.malformed ? "Invalid server message length/data"
                                  : Field(packet->lpszMessageData ? packet->lpszMessageData :
                                          (const unsigned char *)"", packet->nMsgLength);
        g_pending.push_back(item);
        if (Common::Api())
            Common::Api()->ReleaseMessageData(parameter);
        return;
    }
    else
        return;
    g_pending.push_back(item);
}

void DrainNotifications(HWND window)
{
    if (g_submitting || g_processing)
        return;
    g_processing = TRUE;
    while (!g_pending.empty())
    {
        Notification item = g_pending.front();
        g_pending.pop_front();
        ProcessNotification(item);
    }
    g_processing = FALSE;
    UpdateQueryButton();
    if (g_closeRequested)
        PostMessage(window, WM_CLOSE, 0, 0);
}

// 조회 요청: 입력 확인 → 로그인 상태 재확인 → 4인자 요청 → 비동기 결과 대기.
void RequestData(HWND window)
{
    if (g_closing || g_submitting || g_processing || Common::IsBusy() || g_requestId >= 0)
        return;
    if (!Common::IsReady())
    {
        Common::SetResult(L"로그인이 필요합니다.");
        return;
    }
    d8310InBlock input;
    if (!BuildInput(input))
    {
        SecureZeroMemory(&input, sizeof(input));
        Common::SetResult(L"입력 길이·형식과 필수 항목을 확인하십시오.");
        return;
    }
    g_submitting = TRUE;
    UpdateQueryButton();
    Common::BeginCall();
    if (!Common::CheckSession() || g_closeRequested || !Common::IsReady())
    {
        Common::SetResult(L"로그인 상태를 확인하십시오. 필요하면 프로그램을 다시 실행하십시오.");
        SecureZeroMemory(&input, sizeof(input));
        g_submitting = FALSE;
        Common::EndCall(window);
        DrainNotifications(window);
        return;
    }
    ClearOutput();
    g_receivedData = FALSE;
    g_queryError = FALSE;
    // 최초 조회는 4인자 호출을 사용합니다.
    int result = Common::Api()->RequestData(window, NAME_d8310, &input, sizeof(input));
    SecureZeroMemory(&input, sizeof(input));
    g_requestId = result >= 0 && result <= 255 ? result : -1;
    if (g_requestId >= 0)
        Common::SetResult(L"조회 요청 접수. 최종 결과는 비동기 응답을 확인하십시오.");
    else
        Common::ShowCallResult(L"조회 요청 실패", result);
    g_submitting = FALSE;
    Common::EndCall(window);
    DrainNotifications(window);
}

// 종료 시 게시 대기 중인 메시지 패킷도 해제합니다. 데이터 포인터는 읽지 않습니다.
void DiscardQueuedNotifications(HWND window)
{
    MSG message;
    while (PeekMessage(&message, window, Common::API_MESSAGE_BASE + WM_RECEIVE_DATA,
                       Common::API_MESSAGE_BASE + WM_RECEIVE_DATA, PM_REMOVE))
        if ((message.wParam == MESSAGE_DATA || message.wParam == SYSTEM_ERROR_DATA) &&
            message.lParam && Common::Api())
        {
            const MSG_PACKET *packet = (const MSG_PACKET *)message.lParam;
            if (packet->nIsSystemError == 1 && packet->nRqID == g_requestId)
                g_requestId = -1;
            Common::Api()->ReleaseMessageData(message.lParam);
        }
    while (PeekMessage(&message, window, Common::API_MESSAGE_BASE + WM_TIMEOUT_DATA,
                       Common::API_MESSAGE_BASE + WM_TIMEOUT_DATA, PM_REMOVE)) {}
}

LRESULT CALLBACK WindowProc(HWND window, UINT message, WPARAM wParam, LPARAM lParam)
{
    if (message == Common::API_MESSAGE_BASE + WM_RECEIVE_DATA ||
        message == Common::API_MESSAGE_BASE + WM_TIMEOUT_DATA)
    {
        BOOL processing = g_processing;
        g_processing = TRUE;
        CaptureNotification(message, wParam, lParam);
        g_processing = processing;
        DrainNotifications(window);
        return 0;
    }
    if (!g_closing && Common::HandleMessage(window, message, wParam, lParam))
    {
        UpdateQueryButton();
        return 0;
    }
    switch (message)
    {
    case WM_CREATE:
    {
        Common::CreateLoginControls(window);
        Common::AddControl(window, L"STATIC", SERVICE_TITLE, 0, 580, 20, 540, 22, 0);
        Common::AddControl(window, L"STATIC", L"계좌번호 (accno)", 0, 580, 48, 205, 22, 0);
        g_inputs[0] = Common::AddControl(window, L"EDIT", L"", ES_AUTOHSCROLL | WS_TABSTOP, 790, 48, 300, 24, 400);
        SendMessage(g_inputs[0], EM_SETLIMITTEXT, 11, 0);
        Common::AddControl(window, L"STATIC", L"종목번호 (expcode)", 0, 580, 75, 205, 22, 0);
        g_inputs[1] = Common::AddControl(window, L"EDIT", L"", ES_AUTOHSCROLL | WS_TABSTOP, 790, 75, 300, 24, 401);
        SendMessage(g_inputs[1], EM_SETLIMITTEXT, 12, 0);
        Common::AddControl(window, L"STATIC", L"잔고구분 (jangb)", 0, 580, 102, 205, 22, 0);
        g_inputs[2] = Common::AddControl(window, L"COMBOBOX", L"", CBS_DROPDOWNLIST | WS_TABSTOP | WS_VSCROLL, 790, 102, 300, 170, 402);
        SendMessageW(g_inputs[2], CB_ADDSTRING, 0, (LPARAM)L"A 전체");
        SendMessage(g_inputs[2], CB_SETITEMDATA, 0, 'A');
        SendMessageW(g_inputs[2], CB_ADDSTRING, 0, (LPARAM)L"0 보통");
        SendMessage(g_inputs[2], CB_SETITEMDATA, 1, '0');
        SendMessageW(g_inputs[2], CB_ADDSTRING, 0, (LPARAM)L"1 대용");
        SendMessage(g_inputs[2], CB_SETITEMDATA, 2, '1');
        SendMessageW(g_inputs[2], CB_ADDSTRING, 0, (LPARAM)L"2 담보");
        SendMessage(g_inputs[2], CB_SETITEMDATA, 3, '2');
        SendMessageW(g_inputs[2], CB_ADDSTRING, 0, (LPARAM)L"4 신용");
        SendMessage(g_inputs[2], CB_SETITEMDATA, 4, '4');
        SendMessage(g_inputs[2], CB_SETCURSEL, 0, 0);
        Common::AddControl(window, L"STATIC", L"대출일자 (loandt)", 0, 580, 129, 205, 22, 0);
        g_inputs[3] = Common::AddControl(window, L"EDIT", L"", ES_AUTOHSCROLL | WS_TABSTOP, 790, 129, 300, 24, 403);
        SendMessage(g_inputs[3], EM_SETLIMITTEXT, 8, 0);
        g_queryButton = Common::AddControl(window, L"BUTTON", L"처음 조회", WS_TABSTOP, 790, 160, 140, 28, QUERY_BUTTON);
        g_counts = Common::AddControl(window, L"STATIC", L"수신 0건 / 표시 0건", 0, 20, 486, 540, 20, 0);
        g_list = Common::AddControl(window, WC_LISTVIEWW, L"", LVS_REPORT | LVS_SINGLESEL | WS_TABSTOP, 20, 512, 1100, 190, 0);
        ListView_SetExtendedListViewStyle(g_list, LVS_EX_FULLROWSELECT | LVS_EX_GRIDLINES);
        const wchar_t *columns[] = {
            L"종목번호 (expcode)",
            L"잔고구분명 (jangb)",
            L"잔고수량 (janqty)",
            L"매도가능수량 (mdposqt)",
            L"매입금액 (mamt)",
            L"대출금액 (sinamt)",
            L"대출일자 (loandt)",
            L"종목명 (hname)",
        };
        for (int col = 0; col < _countof(columns); ++col)
        {
            LVCOLUMNW column = {0};
            column.mask = LVCF_TEXT | LVCF_WIDTH;
            column.pszText = const_cast<wchar_t *>(columns[col]);
            column.cx = 175;
            SendMessageW(g_list, LVM_INSERTCOLUMNW, col, (LPARAM)&column);
        }
        UpdateQueryButton();
        return 0;
    }
    case WM_COMMAND:
        if (LOWORD(wParam) == QUERY_BUTTON && HIWORD(wParam) == BN_CLICKED)
            RequestData(window);
        return 0;
    case WM_CLOSE:
        if (g_submitting || g_processing)
        {
            g_closeRequested = TRUE;
            return 0;
        }
        if (!Common::BeginClose() || g_closing)
            return 0;
        g_closing = TRUE;
        UpdateQueryButton();
        DiscardQueuedNotifications(window);
        ReleaseActiveRequest();
        g_pending.clear();
        Common::Cleanup(); // Logout → Disconnect → FreeLibrary. HWND는 마지막에 파괴합니다.
        DestroyWindow(window);
        return 0;
    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }
    return DefWindowProcW(window, message, wParam, lParam);
}

int APIENTRY WinMain(HINSTANCE instance, HINSTANCE, LPSTR, int show)
{
    INITCOMMONCONTROLSEX controls = {sizeof(controls), ICC_LISTVIEW_CLASSES};
    if (!InitCommonControlsEx(&controls)) return 1;
    WNDCLASSW wc = {0};
    wc.lpfnWndProc = WindowProc;
    wc.hInstance = instance;
    wc.hCursor = LoadCursor(NULL, IDC_ARROW);
    wc.hbrBackground = (HBRUSH)(COLOR_BTNFACE + 1);
    wc.lpszClassName = L"OrdaAPId8310StockSellableQuantity";
    if (!RegisterClassW(&wc))
        return 1;
    HWND window = CreateWindowW(wc.lpszClassName, SERVICE_TITLE,
        WS_OVERLAPPED | WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX,
        CW_USEDEFAULT, CW_USEDEFAULT, 1150, 750, NULL, NULL, instance, NULL);
    if (!window)
        return 1;
    ShowWindow(window, show);
    UpdateWindow(window);
    Common::BeginCall();
    Common::Initialize(); // 작업 폴더 sdk/bin의 DLL을 LoadLibrary/GetProcAddress로 사용합니다.
    Common::EndCall(window);
    UpdateQueryButton();
    MSG message;
    int status;
    while ((status = GetMessageW(&message, NULL, 0, 0)) > 0)
        if (!IsDialogMessageW(window, &message))
        {
            TranslateMessage(&message);
            DispatchMessageW(&message);
        }
    if (status == -1 && IsWindow(window))
        SendMessage(window, WM_CLOSE, 0, 0);
    return status == -1 ? 1 : (int)message.wParam;
}
