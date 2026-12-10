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
        input_shcode.Enabled = !busy && requestId < 0;
        input_dwmcode.Enabled = !busy && requestId < 0;
        input_date.Enabled = !busy && requestId < 0;
        input_cnt.Enabled = !busy && requestId < 0;
        input_exchange.Enabled = !busy && requestId < 0;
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
    private readonly Queue<Action> deferredQueryEvents = new Queue<Action>();
    private int requestId = -1, lastRequestId = -1;
    private bool submittingQuery;
    private bool receivedFixed, receivedRows;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (!initialized || !connected || !loggedIn || logoutPending ||
                requestId >= 0 || submittingQuery)
                return;

            if (api.IsLogin() != Success)
            {
                loggedIn = false;
                ResetQuery();
                accountList.Items.Clear();
                WriteResult("로그인이 필요합니다.");
                return;
            }

            if (input_shcode.Text.Trim().Length == 0)
                throw new InvalidOperationException("단축코드를 입력하세요.");
            if (input_date.Text.Trim(' ').Length != 0 && !IsDigits(input_date.Text, 8))
                throw new InvalidOperationException("날짜는 공백 또는 숫자 8자리로 입력하세요.");
            if (!IsDigits(input_cnt.Text, 4) || input_cnt.Text == "0000")
                throw new InvalidOperationException("건수는 0001~9999로 입력하세요.");

            t1025.InBlock inBlock = new t1025.InBlock();
            byte[] attr = { (byte)' ' };
            inBlock.shcode = EncodeField(input_shcode.Text, 6, "단축코드");
            inBlock._shcode = attr;
            if (input_dwmcode.SelectedIndex < 0)
                throw new InvalidOperationException("일주월구분 항목을 선택하세요.");
            inBlock.dwmcode = new[] { (byte)input_dwmcode.Text[0] };
            inBlock._dwmcode = attr;
            inBlock.date = EncodeField(input_date.Text, 8, "날짜");
            inBlock._date = attr;
            inBlock.idx = Encoding.ASCII.GetBytes("    ");
            inBlock._idx = attr;
            inBlock.cnt = EncodeField(input_cnt.Text, 4, "건수");
            inBlock._cnt = attr;
            if (input_exchange.SelectedIndex < 0)
                throw new InvalidOperationException("거래소구분 항목을 선택하세요.");
            inBlock.exchange = new[] { (byte)input_exchange.Text[0] };
            inBlock._exchange = attr;
            int size = Marshal.SizeOf(inBlock);
            byte[] input = Helper.objectToByte(inBlock);
            ClearRows();
            lastRequestId = -1;
            submittingQuery = true;
            try
            {
                // 빈 NextKey를 전달하면 COM은 최초 조회를 요청합니다.
                int result = api.RequestData(t1025.TRCode, ref input[0], size, "");
                Report("RequestData(t1025)", result);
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
                submittingQuery = false;
                while (deferredQueryEvents.Count > 0)
                    deferredQueryEvents.Dequeue()();
            }
        });
    }

    private static byte[] EncodeField(string value, int width, string label)
    {
        int length = Ansi.GetByteCount(value);
        if (value.IndexOf('\0') >= 0 || length > width)
            throw new InvalidOperationException(label + " 입력은 " + width + "바이트 이하여야 합니다.");

        byte[] field = new byte[width];
        Ansi.GetBytes(value, 0, value.Length, field, 0);
        for (int i = length; i < width; i++)
            field[i] = (byte)' ';
        return field;
    }

    private static bool IsDigits(string value, int width)
    {
        if (value.Length != width)
            return false;
        foreach (char digit in value)
            if (digit < '0' || digit > '9')
                return false;
        return true;
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && (requestId < 0 || id != requestId)))
            return;

        // COM이 이벤트 반환 후 SAFEARRAY를 해제하므로 관리 배열로 복사합니다.
        byte[] bytes = data as byte[];
        byte[] payload = null;
        if (bytes != null && bytes.Length == length)
            payload = (byte[])bytes.Clone();
        else if (data == null && length == 0)
            payload = new byte[0];

        DispatchQueryEvent(delegate
        {
            if (requestId < 0 || id != requestId)
                return;

            bool expectedBlock = (block == "t1025OutBlock" || block == "t1025OutBlock1");
            if (code != t1025.TRCode || !expectedBlock)
            {
                WriteResult("요청한 서비스 또는 출력 블록과 다른 응답입니다.");
                return;
            }

            if (payload == null)
            {
                RejectResponse("수신 배열의 자료형 또는 길이가 잘못되었습니다.");
                return;
            }

            if (block == "t1025OutBlock")
            {
                int fixedSize = Marshal.SizeOf(typeof(t1025.OutBlock));
                if (payload.Length != fixedSize)
                {
                    RejectResponse("고정 블록의 길이가 맞지 않습니다.");
                    return;
                }

                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (t1025.OutBlock)Helper.ByteToObject(fixedData, typeof(t1025.OutBlock));
                fixedResult.Text = "CNT (cnt) = " + ReadField(outBlock.cnt) + Environment.NewLine +
                    "날짜 (date) = " + ReadField(outBlock.date) + Environment.NewLine +
                    "IDX (idx) = " + ReadField(outBlock.idx);
                receivedFixed = true;
                if (receivedRows)
                {
                    FinishQuery();
                    WriteResult("조회 결과를 수신했습니다. 요청 ID " + id);
                }
                return;
            }

            int recordsOffset = 0;
            int recordSize = Marshal.SizeOf(typeof(t1025.OutBlock1));
            if (payload.Length % recordSize != 0)
            {
                RejectResponse("반복 블록의 길이가 레코드 크기와 맞지 않습니다.");
                return;
            }
            int count = payload.Length / recordSize;
            var rows = new ListViewItem[count];
            byte[] recordData = new byte[recordSize];
            for (int i = 0; i < count; i++)
            {
                Buffer.BlockCopy(payload, recordsOffset + i * recordSize, recordData, 0, recordSize);
                var record = (t1025.OutBlock1)Helper.ByteToObject(recordData, typeof(t1025.OutBlock1));
                rows[i] = new ListViewItem(new[] {
                    (quoteList.Items.Count + i + 1).ToString(),
                    ReadField(record.date),
                    ReadField(record.open),
                    ReadField(record.high),
                    ReadField(record.low),
                    ReadField(record.close),
                    ReadField(record.sign),
                    ReadField(record.change),
                    ReadField(record.diff),
                    ReadField(record.volume),
                    ReadField(record.diff_vol),
                    ReadField(record.chdegree),
                    ReadField(record.sojinrate),
                    ReadField(record.changerate),
                    ReadField(record.fpvolume),
                    ReadField(record.covolume),
                    ReadField(record.shcode),
                    ReadField(record.value),
                    ReadField(record.ppvolume),
                    ReadField(record.o_sign),
                    ReadField(record.o_change),
                    ReadField(record.o_diff),
                    ReadField(record.h_sign),
                    ReadField(record.h_change),
                    ReadField(record.h_diff),
                    ReadField(record.l_sign),
                    ReadField(record.l_change),
                    ReadField(record.l_diff),
                    ReadField(record.after_close),
                    ReadField(record.after_sign),
                    ReadField(record.after_change),
                    ReadField(record.after_diff)
                });
            }

            quoteList.BeginUpdate();
            try
            {
                quoteList.Items.AddRange(rows);
                rowCount.Text = "수신 레코드 수: " + quoteList.Items.Count;
            }
            finally
            {
                quoteList.EndUpdate();
            }

            receivedRows = true;
            if (!receivedFixed)
                return;
            FinishQuery();
            WriteResult("조회 결과를 수신했습니다. 요청 ID " + id);
        });
    }

    private void RejectResponse(string message)
    {
        ClearRows();
        FinishQuery();
        WriteResult(message);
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
                ClearRows();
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
        ClearRows();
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
        receivedFixed = receivedRows = false;
        fixedResult.Clear();
        quoteList.Items.Clear();
        rowCount.Text = "수신 레코드 수: 0";
    }
}
