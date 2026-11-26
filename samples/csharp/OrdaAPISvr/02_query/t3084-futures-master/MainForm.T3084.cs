using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal partial class MainForm
{
    private const string ServiceCode = "t3084";
    private const string OutputBlock = "t3084OutBlock";
    private static readonly Encoding Korean = Encoding.GetEncoding(949);

    // t3084.h와 같은 고정 바이트 배열, 속성 바이트, 1바이트 정렬입니다.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct T3084InBlock
    {
        public fixed byte focode[8];
        public byte _focode;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct T3084OutBlock
    {
        public fixed byte shcode[8];
        public byte _shcode;
        public fixed byte expcode[12];
        public byte _expcode;
        public fixed byte hname[30];
        public byte _hname;
    }

    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(RequestT3084);
    }

    private void RequestT3084()
    {
        if (api.IsLogin() != Success)
        {
            loggedIn = false;
            ResetQuery();
            accountList.Items.Clear();
            WriteResult("로그인이 필요합니다.");
            return;
        }

        byte[] input = CreateInput(focode.Text);
        ClearRows();
        lastRequestId = -1;
        submittingQuery = true;
        try
        {
            // 입력 본문의 첫 주소와 길이를 전달합니다. 빈 키는 최초 조회입니다.
            int result = api.RequestData(ServiceCode, ref input[0], input.Length, "");
            Report("RequestData(t3084)", result);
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

    private static unsafe byte[] CreateInput(string code)
    {
        CheckLength(code, 8, "단축코드");
        byte[] encoded = Ansi.GetBytes(code);
        T3084InBlock input = new T3084InBlock();
        for (int i = 0; i < 8; i++)
            input.focode[i] = i < encoded.Length ? encoded[i] : (byte)' ';
        input._focode = (byte)' ';

        var bytes = new byte[sizeof(T3084InBlock)];
        Marshal.Copy(new IntPtr(&input), bytes, 0, bytes.Length);
        return bytes;
    }

    private unsafe void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && id != requestId))
            return;

        // COM 이벤트가 반환되면 DLL이 원본 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        byte[] payload = null;
        if (length >= 0 && length % sizeof(T3084OutBlock) == 0)
        {
            if (bytes != null && bytes.Length == length)
                payload = (byte[])bytes.Clone();
            else if (length == 0 && data == null)
                payload = new byte[0];
        }
        DispatchQueryEvent(delegate { ReceiveT3084(id, code, block, payload); });
    }

    private void ReceiveT3084(int id, string code, string block, byte[] payload)
    {
        if (requestId < 0 || id != requestId)
            return;
        if (code != ServiceCode || block != OutputBlock)
        {
            WriteResult("요청한 t3084 서비스 또는 출력 블록과 다른 응답입니다.");
            return;
        }

        FinishQuery();
        if (payload == null)
        {
            WriteResult("t3084 응답 길이가 53바이트 레코드 구조와 맞지 않습니다.");
            return;
        }

        ListViewItem[] rows = ReadRows(payload);
        quoteList.BeginUpdate();
        try
        {
            quoteList.Items.Clear();
            quoteList.Items.AddRange(rows);
            rowCount.Text = "레코드 수: " + rows.Length;
        }
        finally
        {
            quoteList.EndUpdate();
        }
        WriteResult("선물마스터 조회 결과를 수신했습니다. 요청 ID " + id);
    }

    private static unsafe ListViewItem[] ReadRows(byte[] payload)
    {
        // 본문 첫 바이트부터 레코드가 이어집니다. 별도 건수 필드는 없습니다.
        var rows = new ListViewItem[payload.Length / sizeof(T3084OutBlock)];
        fixed (byte* data = payload)
        {
            var records = (T3084OutBlock*)data;
            for (int i = 0; i < rows.Length; i++)
            {
                T3084OutBlock* record = records + i;
                rows[i] = new ListViewItem(new[] {
                    (i + 1).ToString(),
                    ReadField(payload, (int)(record->shcode - data), 8),
                    ReadField(payload, (int)(record->expcode - data), 12),
                    ReadField(payload, (int)(record->hname - data), 30)
                });
            }
        }
        return rows;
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
        // RequestData 반환 전에 들어온 이벤트도 요청 ID가 확정된 뒤 처리합니다.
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
        ClearRows();
    }

    private void ClearRows()
    {
        quoteList.Items.Clear();
        rowCount.Text = "레코드 수: 0";
    }
}
