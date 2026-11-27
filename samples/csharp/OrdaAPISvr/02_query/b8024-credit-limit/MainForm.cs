using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using OrdaAPISvrLib;
using APISVR_CS.Packet;

internal partial class MainForm : Form
{
    private const int Success = 1;
    private static readonly Encoding Ansi = Encoding.GetEncoding(
        Encoding.Default.CodePage, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

    private readonly string[] args;
    private OrdaAPI api;
    private bool initialized, connected, loggedIn, busy, closing, closeRequested;
    private bool loginPending, loginTimedOut, logoutPending, disconnectNotified;
    private int? connectResult, loginResult;
    private string loginMessage;
    private string[] loginInputs;

    public MainForm() : this(new string[0]) { }

    internal MainForm(string[] args)
    {
        this.args = args;
        InitializeComponent();
        UpdateControls();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Execute(delegate
        {
            string sdkBin = Program.FindSdkBin(args);
            CheckSdkRegistration(sdkBin);
            api = new OrdaAPI();
            api.OnConnect += OnConnect;
            api.OnLogin += OnLogin;
            api.OnLogout += OnLogout;
            api.OnDisconnect += OnDisconnect;
            api.OnReceiveData += OnReceiveData;
            api.OnReceiveMsgData += OnReceiveMsgData;
            api.OnTimeOut += OnTimeOut;
            initialized = Report("Initialize", api.Initialize(sdkBin)) == Success;
        });
    }

    private void ChangeServer(object sender, EventArgs e)
    {
        var radio = (RadioButton)sender;
        if (!radio.Checked)
            return;
        host.Text = radio == development ? "api-dev.capefn.com" : "api.capefn.com";
        port.Text = "8080";
        loginId.Clear();
        password.Clear();
        certificate.Clear();
    }

    private void ConnectClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            string server = host.Text.Trim();
            int serverPort;
            if (server.Length == 0 || !int.TryParse(port.Text, out serverPort) ||
                serverPort < 1 || serverPort > 65535)
                throw new InvalidOperationException("서버 주소와 포트(1~65535)를 확인하세요.");
            CheckLength(server, 127, "서버 주소");

            connectResult = null;
            disconnectNotified = false;
            int result = Report("Connect", api.Connect(server, serverPort));
            int state = Report("IsConnected", api.IsConnected());
            connected = state == Success && !disconnectNotified;
            if (result != Success || connectResult != Success || !connected)
                WriteResult("서버 접속 결과를 확인하세요.");
        });
    }

    private void LoginClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            string id = loginId.Text.Trim();
            if (id.Length == 0)
                throw new InvalidOperationException("로그인 ID를 입력하세요.");
            CheckLength(id, 15, "로그인 ID");
            CheckLength(password.Text, 15, "로그인 비밀번호");
            CheckLength(certificate.Text, 15, "공동인증서 비밀번호");

            loginInputs = new[] { id, password.Text, certificate.Text };
            loginPending = true;
            try
            {
                int result = Report("Login 요청", api.Login(loginInputs[0], loginInputs[1], loginInputs[2]));
                if (result == Success && connected && loginPending)
                {
                    sessionTimer.Interval = 60000;
                    sessionTimer.Start();
                }
                else
                {
                    if (loginResult.HasValue)
                        Report("OnLogin", loginResult.Value, loginMessage);
                    ClearLoginRequest();
                }
            }
            catch (COMException)
            {
                ClearLoginRequest();
                throw;
            }
            finally
            {
                password.Clear();
                certificate.Clear();
            }
        });
    }

    private void LogoutClick(object sender, EventArgs e)
    {
        Execute(Logout);
    }

    private void Logout()
    {
        logoutPending = true;
        try
        {
            int result = Report("Logout", api.Logout());
            loggedIn = api.IsLogin() == Success;
            if (!loggedIn)
                accountList.Items.Clear();
            if (result == Success && logoutPending && !closing)
            {
                sessionTimer.Interval = 1000;
                sessionTimer.Start();
            }
            else
                logoutPending = false;
        }
        catch (COMException)
        {
            logoutPending = false;
            throw;
        }
    }

    private void DisconnectClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (api.IsLogin() == Success)
                TryCall(Logout);
            Disconnect();
        });
    }

    private void Disconnect()
    {
        Report("Disconnect", api.Disconnect());
        if (api.IsConnected() != Success)
            ResetSession();
    }

    private void OnConnect(int result)
    {
        connectResult = result;
        Report("OnConnect", result);
    }

    private void OnLogin(int result, string message)
    {
        if (closing || !loginPending || loginResult.HasValue)
            return;

        loginResult = result;
        loginMessage = message ?? "";
        foreach (string value in loginInputs)
            if (value.Length > 0)
                loginMessage = loginMessage.Replace(value, "***");

        // COM 이벤트가 Login 호출 안에서 들어올 수 있습니다.
        if (!busy)
            BeginInvoke(new Action(CompleteLogin));
    }

    private void CompleteLogin()
    {
        if (busy || closing || !loginPending || !loginResult.HasValue)
            return;

        int result = Report("OnLogin", loginResult.Value, loginMessage);
        ClearLoginRequest();
        Execute(delegate
        {
            loggedIn = result == Success && Report("IsLogin", api.IsLogin()) == Success && connected;
            if (loggedIn)
                GetAccountList();
        });
    }

    private void OnLogout()
    {
        WriteResult("OnLogout");
        ResetQuery();
        logoutPending = false;
        sessionTimer.Stop();
        loggedIn = false;
        accountList.Items.Clear();
        UpdateControls();
    }

    private void OnDisconnect()
    {
        WriteResult("OnDisconnect");
        disconnectNotified = true;
        ResetSession();
        UpdateControls();
    }

    private void SessionTimeout(object sender, EventArgs e)
    {
        sessionTimer.Stop();
        if (loginPending)
        {
            WriteResult("로그인 결과 대기 시간이 초과되었습니다. 접속 해제 후 다시 접속하세요.");
            ClearLoginRequest();
            loginTimedOut = true;
        }
        else if (logoutPending)
        {
            WriteResult("OnLogout 대기 시간이 초과되었습니다.");
            logoutPending = false;
        }
        UpdateControls();
    }

    private void ClearLoginRequest()
    {
        sessionTimer.Stop();
        loginPending = false;
        loginResult = null;
        loginMessage = null;
        loginInputs = null;
    }

    private void ResetSession()
    {
        ResetQuery();
        ClearLoginRequest();
        connected = loggedIn = loginTimedOut = logoutPending = false;
        accountList.Items.Clear();
    }

    private void GetAccountList()
    {
        accountList.Items.Clear();
        int count = Report("GetAccountCount", api.GetAccountCount());
        for (int index = 0; index < count && loggedIn; index++)
        {
            object number = null, name = null;
            api.GetAccountNoName(index, ref number, ref name);
            // 계좌 조회 성공 여부는 채워진 VARIANT로 확인합니다.
            if (loggedIn && number is string && name is string)
                accountList.Items.Add(new ListViewItem(new[] { (string)number, (string)name }));
            else if (loggedIn)
                WriteResult("계좌 인덱스 " + index + " 조회 실패");
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel || closing)
            return;
        if (busy)
        {
            closeRequested = true;
            e.Cancel = true;
            return;
        }

        closing = true;
        ResetSession();
        if (api == null)
            return;

        try
        {
            if (initialized)
            {
                TryCall(delegate { if (api.IsLogin() == Success) Logout(); });
                TryCall(delegate { if (api.IsConnected() == Success) Disconnect(); });
            }
            TryCall(delegate { Report("Finalize", api.Finalize()); });
            TryCall(delegate { api.OnConnect -= OnConnect; });
            TryCall(delegate { api.OnLogin -= OnLogin; });
            TryCall(delegate { api.OnLogout -= OnLogout; });
            TryCall(delegate { api.OnDisconnect -= OnDisconnect; });
            TryCall(delegate { api.OnReceiveData -= OnReceiveData; });
            TryCall(delegate { api.OnReceiveMsgData -= OnReceiveMsgData; });
            TryCall(delegate { api.OnTimeOut -= OnTimeOut; });
        }
        finally
        {
            Marshal.FinalReleaseComObject(api);
            api = null;
        }
    }

    private void Execute(Action action)
    {
        if (busy || closing)
            return;

        busy = true;
        UpdateControls();
        try
        {
            TryCall(action);
        }
        finally
        {
            busy = false;
            UpdateControls();
            if (closeRequested)
                BeginInvoke(new Action(Close));
            else if (loginPending && loginResult.HasValue)
                BeginInvoke(new Action(CompleteLogin));
        }
    }

    private void TryCall(Action action)
    {
        try { action(); }
        catch (COMException error) { WriteResult("COM 오류 (HRESULT 0x" + error.ErrorCode.ToString("X8") + ")"); }
        catch (SystemException error) { WriteResult(error.Message); }
    }

    private void UpdateControls()
    {
        bool ready = initialized && !busy && !closing;
        development.Enabled = production.Enabled = host.Enabled = port.Enabled = !busy && !connected;
        connectButton.Enabled = ready && !connected;
        disconnectButton.Enabled = ready && connected;
        loginId.Enabled = password.Enabled = certificate.Enabled =
            !busy && !loginPending && !loginTimedOut && !loggedIn && !logoutPending;
        loginButton.Enabled = ready && connected && loginId.Enabled;
        logoutButton.Enabled = ready && loggedIn && !logoutPending;
        queryButton.Enabled = ready && connected && loggedIn && !logoutPending &&
            requestId < 0 && !submittingQuery;
        connectionStatus.Text = connected ? "접속됨" : "미접속";
        loginStatus.Text = loginPending ? "로그인 결과 대기" :
            logoutPending ? "로그아웃 결과 대기" :
            loginTimedOut ? "로그인 시간 초과" : loggedIn ? "로그인됨" : "로그인 전";
    }

    private int Report(string operation, int result, string message = null)
    {
        WriteResult(operation + " = " + result + (string.IsNullOrEmpty(message) ? "" : "  " + message));
        return result;
    }

    private void WriteResult(string message)
    {
        resultLog.AppendText(message + Environment.NewLine);
    }

    private static void CheckLength(string value, int maxBytes, string label)
    {
        if (value.IndexOf('\0') >= 0 || Ansi.GetByteCount(value) > maxBytes)
            throw new InvalidOperationException(label + " 입력은 Windows ANSI 기준 " + maxBytes + "바이트 이하여야 합니다.");
    }

    private static void CheckSdkRegistration(string sdkBin)
    {
        string expected = Path.Combine(sdkBin, "OrdaAPISvr.dll");
        CheckLength(Path.Combine(sdkBin, "OrdaAPI.dll"), 259, "SDK 경로");
        string key = @"CLSID\" + typeof(OrdaAPIClass).GUID.ToString("B") + @"\InprocServer32";
        using (RegistryKey registration = Registry.ClassesRoot.OpenSubKey(key))
        {
            string path = registration == null ? null : registration.GetValue(null) as string;
            if (!string.Equals(path == null ? null : path.Trim('"'), expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("32비트 COM 등록이 선택한 SDK DLL을 가리켜야 합니다. README의 등록 절차를 확인하세요.");
        }
    }

    private static readonly Encoding Korean = Encoding.GetEncoding(949);

    private const int CountSize = 5;

    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(delegate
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
            b8024.InBlock inBlock = new b8024.InBlock();
            inBlock.reccnt = Helper.EncodeField(recordCount.Text, 5, "레코드갯수", Ansi);
            inBlock.lmtclasscd = Helper.EncodeField(limitClass.SelectedIndex == 0 ? "A4" : "A5", 2, "한도분류코드", Ansi);
            inBlock.expcode = Helper.EncodeField(issueCode.Text, 12, "종목번호", Ansi);
            inBlock.AcntNo = Helper.EncodeField(accountNumberInput.Text, 20, "계좌번호", Ansi);
            inBlock.jolmtgb = Helper.EncodeField(stockLimitType.Text, 1, "종목한도구분", Ansi);
            inBlock.lmtvaluegb = Helper.EncodeField(limitValue.SelectedIndex == 0 ? "1" : "2", 1, "한도값구분", Ansi);
            int size = Marshal.SizeOf(inBlock);
            byte[] input = Helper.objectToByte(inBlock);
            ClearRows();
            lastRequestId = -1;
            submittingQuery = true;
            try
            {
                // 입력 본문의 첫 주소와 길이를 전달합니다. 빈 키는 최초 조회입니다.
                int result = api.RequestData(b8024.TRCode, ref input[0], size, "");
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
        });
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && id != requestId))
            return;

        // COM 이벤트가 반환되면 DLL이 원본 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        byte[] payload = bytes != null && bytes.Length == length ? (byte[])bytes.Clone() : null;
        DispatchQueryEvent(delegate
        {
            if (requestId < 0 || id != requestId)
                return;
            // Type B 비블록 응답에는 블록명이 없습니다.
            if (code != b8024.TRCode || !string.IsNullOrEmpty(block))
            {
                WriteResult("요청한 b8024 비블록 응답과 서비스 코드 또는 블록명이 다릅니다.");
                return;
            }

            FinishQuery();
            int fixedSize = Marshal.SizeOf(typeof(b8024.OutBlock));
            int recordSize = Marshal.SizeOf(typeof(b8024.OutBlock1));
            int recordsOffset = fixedSize + CountSize;
            if (payload == null || payload.Length < recordsOffset)
            {
                WriteResult("b8024 응답 길이 또는 5바이트 반복 건수가 올바르지 않습니다.");
                return;
            }

            // 고정 블록의 reccnt와 별개로, 바로 뒤에 ASCII 건수 5바이트가 있습니다.
            string countText = Encoding.ASCII.GetString(payload, fixedSize, CountSize).Trim(' ');
            int count = 0;
            foreach (char c in countText)
            {
                if (c < '0' || c > '9')
                {
                    count = -1;
                    break;
                }
                count = count * 10 + c - '0';
            }
            if (countText.Length == 0 || count < 0 || payload.Length != recordsOffset + count * recordSize)
            {
                WriteResult("b8024 응답 길이 또는 5바이트 반복 건수가 올바르지 않습니다.");
                return;
            }

            byte[] fixedData = new byte[fixedSize];
            Buffer.BlockCopy(payload, 0, fixedData, 0, fixedData.Length);
            var outBlock = (b8024.OutBlock)Helper.ByteToObject(fixedData, typeof(b8024.OutBlock));
            var fixedRow = new ListViewItem(new[] {
                ReadField(outBlock.reccnt),
                ReadField(outBlock.lmtclasscd),
                ReadField(outBlock.expcode),
                ReadField(outBlock.AcntNo),
                ReadField(outBlock.jolmtgb),
                ReadField(outBlock.lmtvaluegb)
            });

            var rows = new ListViewItem[count];
            byte[] recordData = new byte[recordSize];
            for (int i = 0; i < rows.Length; i++)
            {
                Buffer.BlockCopy(payload, recordsOffset + i * recordSize, recordData, 0, recordSize);
                var record = (b8024.OutBlock1)Helper.ByteToObject(recordData, typeof(b8024.OutBlock1));
                rows[i] = new ListViewItem(new[] {
                    (i + 1).ToString(),
                    ReadField(record.lmtclassnm),
                    ReadField(record.hname),
                    ReadField(record.lmtgbnm),
                    ReadField(record.lmtval),
                    ReadField(record.loanjanval),
                    ReadField(record.useablelmtamt)
                });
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
        });
    }

    private static string ReadField(byte[] field)
    {
        return Korean.GetString(field).TrimEnd(' ', '\0').TrimStart(' ');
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
