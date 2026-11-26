using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal partial class MainForm
{
    private const string ServiceCode = "b8024";
    private static readonly Encoding Korean = Encoding.GetEncoding(949);

    private const int CountSize = 5;

    // b8024.h의 비블록 전문으로 각 필드 사이에 속성 바이트가 없습니다.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct B8024InBlock
    {
        public fixed byte reccnt[5];
        public fixed byte lmtclasscd[2];
        public fixed byte expcode[12];
        public fixed byte AcntNo[20];
        public fixed byte jolmtgb[1];
        public fixed byte lmtvaluegb[1];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct B8024OutBlock
    {
        public fixed byte reccnt[5];
        public fixed byte lmtclasscd[2];
        public fixed byte expcode[12];
        public fixed byte AcntNo[20];
        public fixed byte jolmtgb[1];
        public fixed byte lmtvaluegb[1];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private unsafe struct B8024OutBlock1
    {
        public fixed byte lmtclassnm[40];
        public fixed byte hname[40];
        public fixed byte lmtgbnm[40];
        public fixed byte lmtvalgbnm[40];
        public fixed byte lmtval[18];
        public fixed byte loanjanval[18];
        public fixed byte newordval[18];
        public fixed byte newcheval[18];
        public fixed byte sincheval[18];
        public fixed byte loandamt[16];
        public fixed byte useablelmtamt[16];
        public fixed byte lmtclasscode[2];
        public fixed byte expcode[12];
        public fixed byte jolmtclass[1];
        public fixed byte lmtvalgb[1];
        public fixed byte jogrplmtclass[1];
        public fixed byte gbnm1[40];
        public fixed byte jogrp[2];
        public fixed byte jogrpnm[40];
        public fixed byte zLoanInfoGrdCode[2];
        public fixed byte lLstdQty[16];
    }

    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(RequestB8024);
    }

    private void RequestB8024()
    {
        if (api.IsLogin() != Success)
        {
            loggedIn = false;
            ResetQuery();
            accountList.Items.Clear();
            WriteResult("로그인이 필요합니다.");
            return;
        }

        if (limitClass.SelectedIndex < 0 || limitValue.SelectedIndex < 0)
        {
            WriteResult("한도분류코드와 한도값구분을 선택하세요.");
            return;
        }
        byte[] input = CreateInput(recordCount.Text, limitClass.SelectedIndex == 0 ? "A4" : "A5",
            issueCode.Text, accountNumberInput.Text, stockLimitType.Text,
            limitValue.SelectedIndex == 0 ? "1" : "2");
        ClearRows();
        lastRequestId = -1;
        submittingQuery = true;
        try
        {
            // 입력 본문의 첫 주소와 길이를 전달합니다. 빈 키는 최초 조회입니다.
            int result = api.RequestData(ServiceCode, ref input[0], input.Length, "");
            Report("RequestData(b8024)", result);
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

    private static unsafe byte[] CreateInput(string count, string limitClassCode, string issue,
        string account, string stockLimit, string limitValueCode)
    {
        B8024InBlock input = new B8024InBlock();
        WriteField(input.reccnt, 5, count, "레코드갯수");
        WriteField(input.lmtclasscd, 2, limitClassCode, "한도분류코드");
        WriteField(input.expcode, 12, issue, "종목번호");
        WriteField(input.AcntNo, 20, account, "계좌번호");
        WriteField(input.jolmtgb, 1, stockLimit, "종목한도구분");
        WriteField(input.lmtvaluegb, 1, limitValueCode, "한도값구분");
        var bytes = new byte[sizeof(B8024InBlock)];
        Marshal.Copy(new IntPtr(&input), bytes, 0, bytes.Length);
        return bytes;
    }

    private static unsafe void WriteField(byte* field, int width, string value, string label)
    {
        CheckLength(value, width, label);
        byte[] encoded = Ansi.GetBytes(value);
        for (int i = 0; i < width; i++)
            field[i] = i < encoded.Length ? encoded[i] : (byte)' ';
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && id != requestId))
            return;

        // COM 이벤트가 반환되면 DLL이 원본 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        byte[] payload = bytes != null && bytes.Length == length ? (byte[])bytes.Clone() : null;
        DispatchQueryEvent(delegate { ReceiveB8024(id, code, block, payload); });
    }

    private void ReceiveB8024(int id, string code, string block, byte[] payload)
    {
        if (requestId < 0 || id != requestId)
            return;
        // Type B 비블록 응답에는 블록명이 없습니다.
        if (code != ServiceCode || !string.IsNullOrEmpty(block))
        {
            WriteResult("요청한 b8024 비블록 응답과 서비스 코드 또는 블록명이 다릅니다.");
            return;
        }

        FinishQuery();
        ListViewItem fixedRow;
        ListViewItem[] rows;
        if (!TryReadBody(payload, out fixedRow, out rows))
        {
            WriteResult("b8024 응답 길이 또는 5바이트 반복 건수가 올바르지 않습니다.");
            return;
        }

        fixedList.Items.Clear();
        fixedList.Items.Add(fixedRow);
        quoteList.BeginUpdate();
        try
        {
            quoteList.Items.Clear();
            quoteList.Items.AddRange(rows);
            rowCount.Text = "반복 레코드 수: " + rows.Length;
        }
        finally
        {
            quoteList.EndUpdate();
        }
        WriteResult("신용한도 조회 결과를 수신했습니다. 요청 ID " + id);
    }

    private static unsafe bool TryReadBody(byte[] payload, out ListViewItem fixedRow,
        out ListViewItem[] rows)
    {
        fixedRow = null;
        rows = null;
        int recordsOffset = sizeof(B8024OutBlock) + CountSize;
        if (payload == null || payload.Length < recordsOffset)
            return false;

        // 고정 블록의 reccnt와 별개로, 바로 뒤에 ASCII 건수 5바이트가 있습니다.
        string countText = Encoding.ASCII.GetString(payload, sizeof(B8024OutBlock), CountSize).Trim(' ');
        if (countText.Length == 0)
            return false;
        int count = 0;
        foreach (char c in countText)
        {
            if (c < '0' || c > '9')
                return false;
            count = count * 10 + c - '0';
        }
        if (payload.Length != recordsOffset + count * sizeof(B8024OutBlock1))
            return false;

        rows = new ListViewItem[count];
        fixed (byte* data = payload)
        {
            var header = (B8024OutBlock*)data;
            fixedRow = new ListViewItem(new[] {
                ReadField(payload, (int)(header->reccnt - data), 5),
                ReadField(payload, (int)(header->lmtclasscd - data), 2),
                ReadField(payload, (int)(header->expcode - data), 12),
                ReadField(payload, (int)(header->AcntNo - data), 20),
                ReadField(payload, (int)(header->jolmtgb - data), 1),
                ReadField(payload, (int)(header->lmtvaluegb - data), 1)
            });
            var records = (B8024OutBlock1*)(data + recordsOffset);
            for (int i = 0; i < count; i++)
            {
                B8024OutBlock1* record = records + i;
                rows[i] = new ListViewItem(new[] {
                    (i + 1).ToString(),
                    ReadField(payload, (int)(record->lmtclassnm - data), 40),
                    ReadField(payload, (int)(record->hname - data), 40),
                    ReadField(payload, (int)(record->lmtgbnm - data), 40),
                    ReadField(payload, (int)(record->lmtval - data), 18),
                    ReadField(payload, (int)(record->loanjanval - data), 18),
                    ReadField(payload, (int)(record->useablelmtamt - data), 16)
                });
            }
        }
        return true;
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
        fixedList.Items.Clear();
        rowCount.Text = "반복 레코드 수: 0";
    }
}
