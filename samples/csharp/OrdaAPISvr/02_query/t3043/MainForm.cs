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
        input_yyyymm.Enabled = !busy && requestId < 0;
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
    private bool receivedData;
    private int receivedRowBlocks;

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

            t3043.InBlock inBlock = new t3043.InBlock();
            byte[] input = null;
            try
            {
                byte[] attr = { (byte)' ' };
                inBlock.yyyymm = EncodeText(input_yyyymm.Text, 6, false, true, "월물 YYYYMM");
                inBlock._yyyymm = attr;
                DateTime month;
                if (!DateTime.TryParseExact(input_yyyymm.Text, "yyyyMM", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out month))
                    throw new InvalidOperationException("월물을 확인하세요.");
                int size = Marshal.SizeOf(inBlock);
                input = Helper.objectToByte(inBlock);
                ClearRows();
                lastRequestId = -1;
                submittingQuery = true;
                // 빈 NextKey는 최초 조회를 요청합니다.
                int result = api.RequestData(t3043.TRCode, ref input[0], size, "");
                Report("RequestData(t3043)", result);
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

    private static byte[] EncodeText(string value, int width, bool optional, bool digitsOnly, string label)
    {
        if (optional && value.Length == 0)
            return Encoding.ASCII.GetBytes(new string(' ', width));
        if (value.Length != width)
            throw new InvalidOperationException(label + " 입력 길이는 " + width + "자리여야 합니다.");
        foreach (char character in value)
        {
            bool digit = character >= '0' && character <= '9';
            bool upper = character >= 'A' && character <= 'Z';
            if (!digit && (digitsOnly || !upper))
                throw new InvalidOperationException(label + " 입력 형식이 올바르지 않습니다.");
        }
        return Encoding.ASCII.GetBytes(value);
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && (requestId < 0 || id != requestId)))
            return;

        // 제품 COM 서버는 콜백 반환 직후 SAFEARRAY를 해제합니다.
        byte[] bytes = data as byte[];
        byte[] payload = null;
        if (bytes != null && data.GetType() == typeof(byte[]) && bytes.Length == length)
            payload = (byte[])bytes.Clone();
        else if (data == null && length == 0)
            payload = new byte[0];

        DispatchQueryEvent(delegate
        {
            if (requestId < 0 || id != requestId)
                return;

            if (code != t3043.TRCode || (block != "t3043OutBlock" && block != "t3043OutBlock1" && block != "t3043OutBlock2"))
            {
                WriteResult("요청 서비스 또는 출력 블록과 다른 응답을 무시했습니다.");
                return;
            }
            if (payload == null)
            {
                RejectResponse("수신 배열 형식 또는 길이 오류. 이벤트 길이 " + length + "바이트.");
                return;
            }

            int fixedSize = Marshal.SizeOf(typeof(t3043.OutBlock));
            // A형 블록 모드에서는 고정 블록과 반복 블록이 이름별로 전달됩니다.
            if (block == "t3043OutBlock")
            {
                if (payload.Length != fixedSize)
                {
                    RejectResponse("고정 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (t3043.OutBlock)Helper.ByteToObject(fixedData, typeof(t3043.OutBlock));
                string[] fields = {
                    "역사적변동성 = " + ReadField(outBlock.histimpv),
                    "옵션잔존일 = " + ReadField(outBlock.jandatecnt),
                    "콜옵션대표IV = " + ReadField(outBlock.cimpv),
                    "풋옵션대표IV = " + ReadField(outBlock.pimpv),
                    "근월물현재가 = " + ReadField(outBlock.gmprice),
                    "근월물전일대비구분 = " + ReadField(outBlock.gmsign),
                    "근월물전일대비 = " + ReadField(outBlock.gmchange),
                    "근월물등락율 = " + ReadField(outBlock.gmdiff),
                    "근월물거래량 = " + ReadField(outBlock.gmvolume),
                    "근월물선물코드 = " + ReadField(outBlock.gmshcode)
                };
                if (fixedResult.TextLength > 0)
                    fixedResult.AppendText(Environment.NewLine + Environment.NewLine);
                fixedResult.AppendText(string.Join(Environment.NewLine, fields));
                receivedData = true;
                return;
            }

            if (block == "t3043OutBlock1")
            {
                int recordSize = Marshal.SizeOf(typeof(t3043.OutBlock1));
                if (payload.Length % recordSize != 0)
                {
                    RejectResponse("반복 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                int count = payload.Length / recordSize;
                var rows = new ListViewItem[count];
                byte[] recordData = new byte[recordSize];
                for (int i = 0; i < count; i++)
                {
                    Buffer.BlockCopy(payload, checked(i * recordSize), recordData, 0, recordSize);
                    var record = (t3043.OutBlock1)Helper.ByteToObject(recordData, typeof(t3043.OutBlock1));
                    rows[i] = new ListViewItem(new[] {
                        ReadField(record.actprice),
                        ReadField(record.optcode),
                        ReadField(record.price),
                        ReadField(record.sign),
                        ReadField(record.change),
                        ReadField(record.diff),
                        ReadField(record.volume),
                        ReadField(record.iv),
                        ReadField(record.mgjv),
                        ReadField(record.mgjvupdn),
                        ReadField(record.offerho1),
                        ReadField(record.bidho1),
                        ReadField(record.cvolume),
                        ReadField(record.delt),
                        ReadField(record.gama),
                        ReadField(record.vega),
                        ReadField(record.ceta),
                        ReadField(record.rhox),
                        ReadField(record.theoryprice),
                        ReadField(record.impv),
                        ReadField(record.timevl),
                        ReadField(record.jvolume),
                        ReadField(record.parpl),
                        ReadField(record.jngo),
                        ReadField(record.offerrem1),
                        ReadField(record.bidrem1),
                        ReadField(record.open),
                        ReadField(record.high),
                        ReadField(record.low),
                        ReadField(record.atmgubun),
                        ReadField(record.jisuconv),
                        ReadField(record.value),
                        ReadField(record.yeprice),
                        ReadField(record.yechange),
                        ReadField(record.yediff),
                        ReadField(record.yevolume)
                    });
                }

                quoteList.BeginUpdate();
                try
                {
                    // 반복 콜백별로 표시하고 서로 다른 콜백의 데이터를 병합하지 않습니다.
                    receivedRowBlocks++;
                    if (rows.Length > 0)
                    {
                        var group = new ListViewGroup("반복 블록 " + receivedRowBlocks);
                        quoteList.Groups.Add(group);
                        foreach (ListViewItem row in rows)
                            row.Group = group;
                        quoteList.Items.AddRange(rows);
                    }
                    rowCount.Text = "콜(왼쪽): " + quoteList.Items.Count + " / 풋(오른쪽): " + secondList.Items.Count +
                        " / 마지막 콜: " + rows.Length + "건";
                }
                finally
                {
                    quoteList.EndUpdate();
                }
            }
            else
            {
                int recordSize = Marshal.SizeOf(typeof(t3043.OutBlock2));
                if (payload.Length % recordSize != 0)
                {
                    RejectResponse("반복 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                int count = payload.Length / recordSize;
                var rows = new ListViewItem[count];
                byte[] recordData = new byte[recordSize];
                for (int i = 0; i < count; i++)
                {
                    Buffer.BlockCopy(payload, checked(i * recordSize), recordData, 0, recordSize);
                    var record = (t3043.OutBlock2)Helper.ByteToObject(recordData, typeof(t3043.OutBlock2));
                    rows[i] = new ListViewItem(new[] {
                        ReadField(record.actprice),
                        ReadField(record.optcode),
                        ReadField(record.price),
                        ReadField(record.sign),
                        ReadField(record.change),
                        ReadField(record.diff),
                        ReadField(record.volume),
                        ReadField(record.iv),
                        ReadField(record.mgjv),
                        ReadField(record.mgjvupdn),
                        ReadField(record.offerho1),
                        ReadField(record.bidho1),
                        ReadField(record.cvolume),
                        ReadField(record.delt),
                        ReadField(record.gama),
                        ReadField(record.vega),
                        ReadField(record.ceta),
                        ReadField(record.rhox),
                        ReadField(record.theoryprice),
                        ReadField(record.impv),
                        ReadField(record.timevl),
                        ReadField(record.jvolume),
                        ReadField(record.parpl),
                        ReadField(record.jngo),
                        ReadField(record.offerrem1),
                        ReadField(record.bidrem1),
                        ReadField(record.open),
                        ReadField(record.high),
                        ReadField(record.low),
                        ReadField(record.atmgubun),
                        ReadField(record.jisuconv),
                        ReadField(record.value),
                        ReadField(record.yeprice),
                        ReadField(record.yechange),
                        ReadField(record.yediff),
                        ReadField(record.yevolume)
                    });
                }

                secondList.BeginUpdate();
                try
                {
                    // 반복 콜백별로 표시하고 서로 다른 콜백의 데이터를 병합하지 않습니다.
                    receivedRowBlocks++;
                    if (rows.Length > 0)
                    {
                        var group = new ListViewGroup("반복 블록 " + receivedRowBlocks);
                        secondList.Groups.Add(group);
                        foreach (ListViewItem row in rows)
                            row.Group = group;
                        secondList.Items.AddRange(rows);
                    }
                    rowCount.Text = "콜(왼쪽): " + quoteList.Items.Count + " / 풋(오른쪽): " + secondList.Items.Count +
                        " / 마지막 풋: " + rows.Length + "건";
                }
                finally
                {
                    secondList.EndUpdate();
                }
            }
            receivedData = true;
        });
    }

    private void RejectResponse(string message)
    {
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
                WriteResult("서버 메시지 코드 [" + code + "]");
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
        // 공개 COM 이벤트에 요청 해제 통지가 없어 대기 종료와 데이터 수신 완료를 구분합니다.
        WriteResult(receivedData
            ? "조회 대기 시간이 끝났습니다. 수신된 블록을 표시합니다."
            : "조회 결과 대기 시간이 초과되었습니다. 다시 조회할 수 있습니다.");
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
        receivedData = false;
        receivedRowBlocks = 0;
        fixedResult.Clear();
        secondList.Items.Clear();
        secondList.Groups.Clear();
        quoteList.Items.Clear();
        quoteList.Groups.Clear();
        rowCount.Text = "수신 레코드 수: 0";
    }
}
