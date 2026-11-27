using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using APISVR_CS.Packet;

internal partial class MainForm
{
    private const int CountSize = 5;
    private static readonly Encoding Korean = Encoding.GetEncoding(949);
    private static readonly Encoding InputEncoding = Encoding.GetEncoding(
        949, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(RequestD8311);
    }

    private void RequestD8311()
    {
        if (!connected || !loggedIn || requestId >= 0 || logoutPending)
            return;
        if (api.IsLogin() != Success)
        {
            loggedIn = false;
            ResetQuery();
            accountList.Items.Clear();
            WriteResult("로그인이 필요합니다.");
            return;
        }

        d8311.InBlock inBlock = new d8311.InBlock();
        byte[] input = null;
        try
        {
            inBlock = CreateInput(accountNumberInput.Text, accountPassword.Text, issueCode.Text,
                exchange.SelectedIndex);
            int size = Marshal.SizeOf(inBlock);
            input = Helper.objectToByte(inBlock);
            ClearRows();
            lastRequestId = -1;
            submittingQuery = true;

            // 최초 조회는 49바이트 본문과 빈 NextKey만 전달합니다.
            int result = api.RequestData(d8311.TRCode, ref input[0], size, "");
            Report("RequestData(d8311)", result);
            if (result < 0 || result > 255)
                WriteResult("조회 요청이 실패했습니다.");
            else if (connected && loggedIn)
            {
                requestId = lastRequestId = result;
                queryTimer.Start();
            }
        }
        finally
        {
            if (input != null)
                Array.Clear(input, 0, input.Length);
            if (inBlock.passwd != null)
                Array.Clear(inBlock.passwd, 0, inBlock.passwd.Length);
            accountPassword.Clear();
            submittingQuery = false;
            while (deferredQueryEvents.Count > 0)
                deferredQueryEvents.Dequeue()();
        }
    }

    private static d8311.InBlock CreateInput(string account, string password, string issue, int market)
    {
        if (market < 0 || market > 2)
            throw new InvalidOperationException("거래소를 선택하세요.");

        byte[] attr = { (byte)' ' };
        d8311.InBlock inBlock = new d8311.InBlock();
        inBlock.accno = EncodeField(account, 11, "계좌번호");
        inBlock.expcode = EncodeField(issue, 12, "종목번호");
        inBlock.cts_expcode = EncodeField("", 12, "연속 종목번호");
        inBlock.exchange = new[] { (byte)('1' + market) };
        inBlock._accno = inBlock._passwd = inBlock._expcode = inBlock._cts_expcode = inBlock._exchange = attr;
        inBlock.passwd = EncodeField(password, 8, "계좌 비밀번호");
        return inBlock;
    }

    private static byte[] EncodeField(string value, int width, string label)
    {
        int length = InputEncoding.GetByteCount(value);
        if (value.IndexOf('\0') >= 0 || length > width)
            throw new InvalidOperationException(label + " 입력은 " + width + "바이트 이하여야 합니다.");

        byte[] field = new byte[width];
        InputEncoding.GetBytes(value, 0, value.Length, field, 0);
        for (int i = length; i < width; i++)
            field[i] = (byte)' ';
        return field;
    }


    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && id != requestId))
            return;

        // 이벤트가 끝나면 DLL이 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        int recordsOffset = Marshal.SizeOf(typeof(d8311.OutBlock)) + CountSize;
        byte[] payload = bytes != null && bytes.Length == length && length >= recordsOffset &&
            length <= recordsOffset + 99999 * Marshal.SizeOf(typeof(d8311.OutBlock1)) ? (byte[])bytes.Clone() : null;
        DispatchQueryEvent(delegate { ReceiveD8311(id, code, block, payload); });
    }

    private void ReceiveD8311(int id, string code, string block, byte[] payload)
    {
        if (requestId < 0 || id != requestId)
            return;
        if (code != d8311.TRCode || !string.IsNullOrEmpty(block))
        {
            WriteResult("요청한 d8311 비블록 응답과 서비스 코드 또는 블록명이 다릅니다.");
            return;
        }

        string cursorValue;
        ListViewItem[] rows;
        if (!TryReadBody(payload, out cursorValue, out rows))
        {
            FinishQuery();
            WriteResult("d8311 응답 길이 또는 5바이트 반복 건수가 올바르지 않습니다.");
            return;
        }

        fixedCursor.Text = cursor.Text = cursorValue;
        quoteList.BeginUpdate();
        try
        {
            quoteList.Items.Clear();
            quoteList.Items.AddRange(rows);
            rowCount.Text = "d8311OutBlock1 — 레코드 수: " + rows.Length;
        }
        finally
        {
            quoteList.EndUpdate();
        }
        FinishQuery();
        WriteResult("주식잔고 조회 결과를 수신했습니다. 요청 ID " + id);
    }

    private static bool TryReadBody(byte[] payload, out string cursorValue, out ListViewItem[] rows)
    {
        cursorValue = null;
        rows = null;
        int fixedSize = Marshal.SizeOf(typeof(d8311.OutBlock));
        int recordsOffset = fixedSize + CountSize;
        if (payload == null || payload.Length < recordsOffset)
            return false;

        // 고정 블록 직후의 ASCII 건수 5바이트와 전체 길이를 검사합니다.
        string countText = Encoding.ASCII.GetString(payload, fixedSize, CountSize).Trim(' ');
        if (countText.Length == 0)
            return false;
        int count = 0;
        foreach (char c in countText)
        {
            if (c < '0' || c > '9')
                return false;
            count = count * 10 + c - '0';
        }
        int recordSize = Marshal.SizeOf(typeof(d8311.OutBlock1));
        if (payload.Length != recordsOffset + count * recordSize)
            return false;

        byte[] fixedData = new byte[fixedSize];
        Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
        var outBlock = (d8311.OutBlock)Helper.ByteToObject(fixedData, typeof(d8311.OutBlock));
        cursorValue = ReadField(outBlock.cts_expcode);

        rows = new ListViewItem[count];
        byte[] recordData = new byte[recordSize];
        for (int i = 0; i < count; i++)
        {
            Buffer.BlockCopy(payload, recordsOffset + i * recordSize, recordData, 0, recordSize);
            var record = (d8311.OutBlock1)Helper.ByteToObject(recordData, typeof(d8311.OutBlock1));
            // WinAPI Sample의 화면에 표시되는 필드와 순서입니다.
            rows[i] = new ListViewItem(new[] {
                (i + 1).ToString(),
                ReadField(record.expcode),
                ReadField(record.janqty),
                ReadField(record.mdposqt),
                ReadField(record.pamt),
                ReadField(record.price),
                ReadField(record.sunikrt)
            });
        }
        return true;
    }

    private static string ReadField(byte[] field)
    {
        return Korean.GetString(field).TrimEnd(' ', '\0').TrimStart(' ');
    }


    private void OnReceiveMsgData(int id, string code, string message)
    {
        DispatchQueryEvent(delegate
        {
            // 메시지 이벤트에는 오류 구분과 요청 종료 정보가 없습니다.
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
        // RequestData 안에서 받은 이벤트는 요청 ID가 정해진 뒤 처리합니다.
        if (submittingQuery)
            deferredQueryEvents.Enqueue(response);
        else
            response();
    }

    private void QueryTimeout(object sender, EventArgs e)
    {
        FinishQuery();
        WriteResult("조회 결과 대기 시간이 초과되었습니다. 다시 조회할 수 있습니다.");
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
        FinishQuery();
        accountPassword.Clear();
        ClearRows();
    }

    private void ClearRows()
    {
        cursor.Clear();
        fixedCursor.Clear();
        quoteList.Items.Clear();
        rowCount.Text = "d8311OutBlock1 — 레코드 수: 0";
    }
}
