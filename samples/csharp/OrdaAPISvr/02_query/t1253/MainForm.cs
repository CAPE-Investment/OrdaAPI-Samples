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

            loginPending = true;
            try
            {
                int result = Report("Login 요청", api.Login(id, password.Text, certificate.Text));
                if (result == Success && connected && loginPending)
                {
                    sessionTimer.Interval = 60000;
                    sessionTimer.Start();
                }
                else
                {
                    if (loginResult.HasValue)
                        Report("OnLogin", loginResult.Value);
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

        // COM 이벤트가 Login 호출 안에서 들어올 수 있습니다.
        if (!busy)
            BeginInvoke(new Action(CompleteLogin));
    }

    private void CompleteLogin()
    {
        if (busy || closing || !loginPending || !loginResult.HasValue)
            return;

        int result = Report("OnLogin", loginResult.Value);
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
        catch (SystemException error) { WriteResult(error is InvalidOperationException ? error.Message : "오류: " + error.GetType().Name); }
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
        input_upcode.Enabled = !busy && requestId < 0;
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
    private bool outBlockReceived, displayedBlocks;
    private const int MaximumRows = 10000;

    private void QueryClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (!initialized || !connected || !loggedIn || logoutPending ||
                requestId >= 0 || submittingQuery)
                return;

            if (api.IsLogin() != Success || !connected || !loggedIn)
            {
                loggedIn = false;
                ResetQuery();
                accountList.Items.Clear();
                WriteResult("로그인이 필요합니다.");
                return;
            }

            t1253.InBlock inBlock = new t1253.InBlock();
            byte[] input = null;
            try
            {
                byte[] attr = { (byte)' ' };
                inBlock.upcode = EncodeCode(input_upcode.Text, 3, false, true, "업종코드");
                inBlock._upcode = attr;
                int size = Marshal.SizeOf(inBlock);
                input = Helper.objectToByte(inBlock);
                ClearRows();
                lastRequestId = -1;
                submittingQuery = true;
                // 빈 NextKey는 최초 조회를 요청합니다.
                int result = api.RequestData(t1253.TRCode, ref input[0], size, "");
                Report("RequestData(t1253)", result);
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
                submittingQuery = false;
                while (deferredQueryEvents.Count > 0)
                    deferredQueryEvents.Dequeue()();
            }
        });
    }

    private static byte[] EncodeCode(string value, int width, bool optional, bool digitsOnly, string label)
    {
        if (optional && value.Length == 0)
            return Encoding.ASCII.GetBytes(new string(' ', width));
        if (value.Length != width)
            throw new InvalidOperationException(label + " 입력의 자릿수를 확인하세요.");
        foreach (char character in value)
        {
            bool digit = character >= '0' && character <= '9';
            bool letter = character >= 'A' && character <= 'Z';
            if (!digit && (digitsOnly || !letter))
                throw new InvalidOperationException(label + " 입력의 코드 형식을 확인하세요.");
        }
        return Encoding.ASCII.GetBytes(value);
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || code != t1253.TRCode ||
            (!submittingQuery && (lastRequestId < 0 || id != lastRequestId)))
            return;

        int recordSize;
        switch (block)
        {
            case "t1253OutBlock":
                recordSize = Marshal.SizeOf(typeof(t1253.OutBlock));
                break;
            default:
                return;
        }

        bool validLength = length >= 0 && length % recordSize == 0 && length / recordSize <= MaximumRows;
        // 콜백 반환 후 해제되는 SAFEARRAY는 유효한 바이트 배열일 때만 복사합니다.
        byte[] payload = null;
        if (validLength && data != null && data.GetType() == typeof(byte[]) && data.Length == length)
            payload = (byte[])data.Clone();
        else if (validLength && data == null && length == 0)
            payload = new byte[0];

        DispatchQueryEvent(delegate
        {
            if (id != lastRequestId || (requestId < 0 && !displayedBlocks))
                return;

            if ((block == "t1253OutBlock" && outBlockReceived))
            {
                WriteResult("같은 블록의 추가 콜백을 받았습니다. 먼저 받은 블록만 표시합니다.");
                return;
            }
            if (payload == null)
            {
                ClearRows();
                FinishQuery();
                WriteResult("수신 배열 형식 또는 데이터 길이 오류.");
                return;
            }

            int count = payload.Length / recordSize;
            byte[] recordData = new byte[recordSize];
            if (block == "t1253OutBlock")
            {
                var rows = new ListViewItem[count];
                for (int i = 0; i < count; i++)
                {
                    Buffer.BlockCopy(payload, i * recordSize, recordData, 0, recordSize);
                    var record = (t1253.OutBlock)Helper.ByteToObject(recordData, typeof(t1253.OutBlock));
                    rows[i] = new ListViewItem(new[] {
                        ReadField(record.gubun),
                        ReadField(record.hname),
                        ReadField(record.pricejisu),
                        ReadField(record.jniljisu),
                        ReadField(record.sign),
                        ReadField(record.change),
                        ReadField(record.diffjisu),
                        ReadField(record.jnilvolume),
                        ReadField(record.volume),
                        ReadField(record.volumechange),
                        ReadField(record.volumerate),
                        ReadField(record.jnilvalue),
                        ReadField(record.value),
                        ReadField(record.valuechange),
                        ReadField(record.valuerate),
                        ReadField(record.openjisu),
                        ReadField(record.opendiff),
                        ReadField(record.opentime),
                        ReadField(record.highjisu),
                        ReadField(record.highdiff),
                        ReadField(record.hightime),
                        ReadField(record.lowjisu),
                        ReadField(record.lowdiff),
                        ReadField(record.lowtime),
                        ReadField(record.whjisu),
                        ReadField(record.whchange),
                        ReadField(record.whjday),
                        ReadField(record.wljisu),
                        ReadField(record.wlchange),
                        ReadField(record.wljday),
                        ReadField(record.yhjisu),
                        ReadField(record.yhchange),
                        ReadField(record.yhjday),
                        ReadField(record.yljisu),
                        ReadField(record.ylchange),
                        ReadField(record.yljday),
                        ReadField(record.firstjcode),
                        ReadField(record.firstjname),
                        ReadField(record.firstjisu),
                        ReadField(record.firsign),
                        ReadField(record.firchange),
                        ReadField(record.firdiff),
                        ReadField(record.secondjcode),
                        ReadField(record.secondjname),
                        ReadField(record.secondjisu),
                        ReadField(record.secsign),
                        ReadField(record.secchange),
                        ReadField(record.secdiff),
                        ReadField(record.thirdjcode),
                        ReadField(record.thirdjname),
                        ReadField(record.thirdjisu),
                        ReadField(record.thrsign),
                        ReadField(record.thrchange),
                        ReadField(record.thrdiff),
                        ReadField(record.fourthjcode),
                        ReadField(record.fourthjname),
                        ReadField(record.fourthjisu),
                        ReadField(record.forsign),
                        ReadField(record.forchange),
                        ReadField(record.fordiff),
                        ReadField(record.highjo),
                        ReadField(record.upjo),
                        ReadField(record.unchgjo),
                        ReadField(record.lowjo),
                        ReadField(record.downjo)
                    });
                }
                quoteList.Items.AddRange(rows);
                rowCount.Text = "t1253OutBlock 수신 건수: " + count;
                outBlockReceived = true;
            }

            // 이 시점은 표시할 블록을 받은 상태입니다. COM에는 전문 완료 통지가 없습니다.
            if (outBlockReceived)
            {
                displayedBlocks = true;
                FinishQuery();
                WriteResult("수신 블록을 표시했습니다.");
            }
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
                WriteResult("서버 메시지를 받았습니다.");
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
        outBlockReceived = displayedBlocks = false;
        quoteList.Items.Clear();
        rowCount.Text = "수신 레코드 수: 0";
    }
}
