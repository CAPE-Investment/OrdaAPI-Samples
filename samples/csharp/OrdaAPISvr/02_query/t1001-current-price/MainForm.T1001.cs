using System;
using System.Collections.Generic;
using System.Text;

internal partial class MainForm
{
    private const string ServiceCode = "t1001";
    private const string OutputBlock = "t1001OutBlock";
    private const int OutputSize = 1184;
    private static readonly Encoding Korean = Encoding.GetEncoding(949);

    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery, queryTimedOut;
    private string requestSymbol;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(RequestT1001);
    }

    private void RequestT1001()
    {
        if (api.IsLogin() != Success)
        {
            loggedIn = false;
            ResetQuery();
            accountList.Items.Clear();
            WriteResult("로그인이 필요합니다.");
            return;
        }

        string code = symbol.Text;
        byte[] input = CreateInput(code, exchange.SelectedIndex);
        ClearQuote();
        requestSymbol = code;
        lastRequestId = -1;
        submittingQuery = true;
        try
        {
            // 9바이트 본문의 첫 주소와 길이를 전달합니다. 빈 키는 최초 조회입니다.
            int result = api.RequestData(ServiceCode, ref input[0], input.Length, "");
            Report("RequestData(t1001)", result);
            if (connected && loggedIn && result >= 0 && result <= 255)
            {
                requestId = lastRequestId = result;
                queryTimer.Start();
            }
            else if (result < 0 || result > 255)
                WriteResult("조회 요청이 실패했습니다.");
        }
        finally
        {
            submittingQuery = false;
            while (deferredQueryEvents.Count > 0)
                deferredQueryEvents.Dequeue()();
        }
    }

    private static byte[] CreateInput(string code, int marketIndex)
    {
        if (code.Length != 6)
            throw new InvalidOperationException("종목코드를 6자리로 입력하세요.");
        foreach (char c in code)
            if (!(c >= '0' && c <= '9' || c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z'))
                throw new InvalidOperationException("종목코드는 영문 또는 숫자만 입력하세요.");
        if (marketIndex < 0 || marketIndex > 2)
            throw new InvalidOperationException("거래소를 선택하세요.");

        // 종목코드 6바이트 + attr + 거래소 1바이트 + attr.
        var input = new byte[9];
        Encoding.ASCII.GetBytes(code, 0, 6, input, 0);
        input[6] = input[8] = (byte)' ';
        input[7] = (byte)('1' + marketIndex);
        return input;
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && id != requestId))
            return;

        // 이벤트가 끝나면 DLL이 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        byte[] payload = bytes != null && length == OutputSize && bytes.Length == length
            ? (byte[])bytes.Clone() : null;
        DispatchQueryEvent(delegate { ReceiveT1001(id, code, block, payload); });
    }

    private void ReceiveT1001(int id, string code, string block, byte[] payload)
    {
        if (requestId < 0 || id != requestId)
            return;
        if (code != ServiceCode || block != OutputBlock)
        {
            WriteResult("요청한 t1001 서비스 또는 출력 블록과 다른 응답입니다.");
            return;
        }

        FinishQuery();
        if (payload == null)
        {
            WriteResult("t1001 응답이 올바른 1,184바이트 블록이 아닙니다.");
            return;
        }

        // SDK t1001.h의 오프셋을 사용합니다. 각 필드 뒤에는 attr 1바이트가 있습니다.
        requestedSymbol.Text = requestSymbol;
        stockName.Text = ReadField(payload, 0, 20);
        price.Text = ReadField(payload, 21, 8);
        sign.Text = ReadField(payload, 30, 1);
        change.Text = ReadField(payload, 32, 8);
        diff.Text = ReadField(payload, 41, 6);
        volume.Text = ReadField(payload, 48, 12);
        WriteResult("주식현재가 조회 결과를 수신했습니다. 요청 ID " + id);
    }

    private static string ReadField(byte[] payload, int offset, int length)
    {
        return Korean.GetString(payload, offset, length).TrimEnd(' ', '\0').TrimStart(' ');
    }

    private void OnReceiveMsgData(int id, string code, string message)
    {
        DispatchQueryEvent(delegate
        {
            if (lastRequestId >= 0 && id == lastRequestId)
                WriteResult("서버 메시지 [" + code + "] " + message);
        });
    }

    private void OnTimeOut(int id)
    {
        DispatchQueryEvent(delegate
        {
            if (requestId >= 0 && id == requestId)
            {
                FinishQuery();
                WriteResult("SDK 조회 시간이 초과되었습니다. 다시 조회할 수 있습니다.");
            }
        });
    }

    private void DispatchQueryEvent(Action response)
    {
        if (closing)
            return;
        // RequestData 반환 전 수신한 이벤트는 요청 ID가 확정된 후 처리합니다.
        if (submittingQuery)
            deferredQueryEvents.Enqueue(response);
        else
            response();
    }

    private void QueryTimeout(object sender, EventArgs e)
    {
        queryTimedOut = true;
        FinishQuery();
        WriteResult("조회 결과 대기 시간이 초과되었습니다. 접속 해제 후 다시 접속하세요.");
    }

    private void FinishQuery()
    {
        queryTimer.Stop();
        requestId = -1;
        UpdateControls();
    }

    private void ResetQuery()
    {
        lastRequestId = -1;
        deferredQueryEvents.Clear();
        queryTimedOut = false;
        FinishQuery();
        ClearQuote();
    }

    private void ClearQuote()
    {
        requestedSymbol.Clear();
        stockName.Clear();
        price.Clear();
        sign.Clear();
        change.Clear();
        diff.Clear();
        volume.Clear();
    }
}
