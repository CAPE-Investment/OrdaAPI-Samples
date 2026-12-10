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
        input_passwd.Clear();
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
        input_passwd.Clear();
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
        input_accno.Enabled = !busy && requestId < 0;
        input_passwd.Enabled = !busy && requestId < 0;
        input_expcode.Enabled = !busy && requestId < 0;
        input_chegb.Enabled = !busy && requestId < 0;
        input_medosu.Enabled = !busy && requestId < 0;
        input_sortgb.Enabled = !busy && requestId < 0;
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
    private static readonly Encoding InputEncoding = Encoding.GetEncoding(
        949, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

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

            if (input_accno.Text.Trim().Length == 0 || input_passwd.Text.Trim().Length == 0)
                throw new InvalidOperationException("계좌번호와 계좌 비밀번호를 입력하세요.");

            d8317.InBlock inBlock = new d8317.InBlock();
            byte[] input = null;
            try
            {
                byte[] attr = { (byte)' ' };
                inBlock.accno = EncodeField(input_accno.Text, 11, "계좌번호");
                inBlock._accno = attr;
                inBlock.expcode = EncodeField(input_expcode.Text, 12, "종목번호");
                inBlock._expcode = attr;
                if (input_chegb.SelectedIndex < 0)
                    throw new InvalidOperationException("체결구분 항목을 선택하세요.");
                inBlock.chegb = new[] { (byte)input_chegb.Text[0] };
                inBlock._chegb = attr;
                if (input_medosu.SelectedIndex < 0)
                    throw new InvalidOperationException("매매구분 항목을 선택하세요.");
                inBlock.medosu = new[] { (byte)input_medosu.Text[0] };
                inBlock._medosu = attr;
                if (input_sortgb.SelectedIndex < 0)
                    throw new InvalidOperationException("정렬순서 항목을 선택하세요.");
                inBlock.sortgb = new[] { (byte)input_sortgb.Text[0] };
                inBlock._sortgb = attr;
                inBlock.cts_ordno = Encoding.ASCII.GetBytes("          ");
                inBlock._cts_ordno = attr;
                if (input_exchange.SelectedIndex < 0)
                    throw new InvalidOperationException("거래소구분 항목을 선택하세요.");
                inBlock.exchange = new[] { (byte)input_exchange.Text[0] };
                inBlock._exchange = attr;
                inBlock.passwd = EncodeField(input_passwd.Text, 8, "비밀번호");
                inBlock._passwd = attr;
                int size = Marshal.SizeOf(inBlock);
                input = Helper.objectToByte(inBlock);
                ClearRows();
                lastRequestId = -1;
                submittingQuery = true;
                // 빈 NextKey를 전달하면 COM은 최초 조회를 요청합니다.
                int result = api.RequestData(d8317.TRCode, ref input[0], size, "");
                Report("RequestData(d8317)", result);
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
                input_passwd.Clear();
                submittingQuery = false;
                while (deferredQueryEvents.Count > 0)
                    deferredQueryEvents.Dequeue()();
            }
        });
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

    private const int D8317FixedSize = 163;
    private const int D8317CountSize = 5;
    private const int D8317RecordSize = 283;

    private static bool TryReadUnsignedDecimal(string value, out long number)
    {
        number = 0;
        if (value.Length == 0)
            return false;
        foreach (char digit in value)
            if (digit < '0' || digit > '9')
                return false;
        return long.TryParse(value, System.Globalization.NumberStyles.None,
            System.Globalization.CultureInfo.InvariantCulture, out number);
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!submittingQuery && (requestId < 0 || id != requestId)))
            return;

        // COM이 이벤트 반환 후 SAFEARRAY를 해제하므로 관리 배열로 복사합니다.
        byte[] bytes = data as byte[];
        int arrayLength = data == null ? 0 : data.Length;
        byte[] payload = null;
        if (bytes != null && bytes.Length == length)
            payload = (byte[])bytes.Clone();
        else if (data == null && length == 0)
            payload = new byte[0];

        DispatchQueryEvent(delegate
        {
            if (requestId < 0 || id != requestId)
                return;

            bool expectedBlock = string.IsNullOrEmpty(block);
            if (code != d8317.TRCode || !expectedBlock)
            {
                WriteResult("요청한 서비스 또는 출력 블록과 다른 응답입니다.");
                return;
            }

            if (payload == null)
            {
                RejectResponse("수신 배열의 자료형 또는 길이가 잘못되었습니다. 이벤트 길이 " +
                    length + "바이트, 배열 길이 " + arrayLength + "바이트.");
                return;
            }

            int fixedSize = Marshal.SizeOf(typeof(d8317.OutBlock));
            int recordSize = Marshal.SizeOf(typeof(d8317.OutBlock1));
            if (fixedSize != D8317FixedSize || recordSize != D8317RecordSize)
            {
                RejectResponse("d8317 구조체 크기 불일치. 고정 " + fixedSize +
                    "바이트, 레코드 " + recordSize + "바이트, 수신 " + payload.Length + "바이트.");
                return;
            }

            int recordsOffset = fixedSize + D8317CountSize;
            if (payload.Length < recordsOffset)
            {
                RejectResponse("고정 블록과 반복 건수 영역 부족. 필요 " + recordsOffset +
                    "바이트, 수신 " + payload.Length + "바이트.");
                return;
            }

            // Type D 비블록 전문의 5바이트 건수는 공백 패딩을 허용하는 십진수입니다.
            string countText = Encoding.ASCII.GetString(payload, fixedSize, D8317CountSize).Trim(' ');
            long parsedCount;
            if (!TryReadUnsignedDecimal(countText, out parsedCount) || parsedCount > 99999)
            {
                RejectResponse("반복 건수 형식 또는 범위 오류. 수신 " + payload.Length + "바이트.");
                return;
            }

            int count = (int)parsedCount;
            long expectedLength = recordsOffset + (long)count * recordSize;
            if (payload.Length < expectedLength)
            {
                RejectResponse("반복 데이터 부족. 건수 " + count + ", 필요 " + expectedLength +
                    "바이트, 수신 " + payload.Length + "바이트.");
                return;
            }
            if (payload.Length > expectedLength)
                WriteResult("여분 데이터 제외. 건수 " + count + ", 필요 " + expectedLength +
                    "바이트, 수신 " + payload.Length + "바이트.");

            byte[] fixedData = new byte[fixedSize];
            Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
            var outBlock = (d8317.OutBlock)Helper.ByteToObject(fixedData, typeof(d8317.OutBlock));

            // 전문 정의의 tqty는 총주문수량이며 레코드 수는 별도 건수 영역에 있습니다.
            long orderQuantity;
            if (!TryReadUnsignedDecimal(Encoding.ASCII.GetString(outBlock.tqty).Trim(' '), out orderQuantity))
                WriteResult("총주문수량(tqty)의 숫자 형식을 확인할 수 없습니다. 반복 건수 " +
                    count + ", 수신 " + payload.Length + "바이트.");
            else if (orderQuantity != count)
                WriteResult("총주문수량(tqty) " + orderQuantity + ", 별도 반복 건수 " +
                    count + ", 수신 " + payload.Length + "바이트.");

            fixedResult.Text = "총주문수량 (tqty) = " + ReadField(outBlock.tqty) + Environment.NewLine +
                "총체결수량 (tcheqty) = " + ReadField(outBlock.tcheqty) + Environment.NewLine +
                "총미체결수량 (tordrem) = " + ReadField(outBlock.tordrem) + Environment.NewLine +
                "추정수수료 (cmss) = " + ReadField(outBlock.cmss) + Environment.NewLine +
                "총주문금액 (tamt) = " + ReadField(outBlock.tamt) + Environment.NewLine +
                "총매도체결금액 (tmdamt) = " + ReadField(outBlock.tmdamt) + Environment.NewLine +
                "총매수체결금액 (tmsamt) = " + ReadField(outBlock.tmsamt) + Environment.NewLine +
                "추정제세금 (tax) = " + ReadField(outBlock.tax) + Environment.NewLine +
                "주문번호 (cts_ordno) = " + ReadField(outBlock.cts_ordno);
            var rows = new ListViewItem[count];
            byte[] recordData = new byte[recordSize];
            for (int i = 0; i < count; i++)
            {
                Buffer.BlockCopy(payload, recordsOffset + i * recordSize, recordData, 0, recordSize);
                var record = (d8317.OutBlock1)Helper.ByteToObject(recordData, typeof(d8317.OutBlock1));
                rows[i] = new ListViewItem(new[] {
                    (quoteList.Items.Count + i + 1).ToString(),
                    ReadField(record.ordno),
                    ReadField(record.expcode),
                    ReadField(record.marketgb),
                    ReadField(record.medosu),
                    ReadField(record.qty),
                    ReadField(record.price),
                    ReadField(record.cheqty),
                    ReadField(record.cheprice),
                    ReadField(record.ordrem),
                    ReadField(record.cfmqty),
                    ReadField(record.status),
                    ReadField(record.orgordno),
                    ReadField(record.ordgb),
                    ReadField(record.ordtime),
                    ReadField(record.ordermtd),
                    ReadField(record.sysprocseq),
                    ReadField(record.hogagb),
                    ReadField(record.price1),
                    ReadField(record.orggb),
                    ReadField(record.singb),
                    ReadField(record.loandt),
                    ReadField(record.hname),
                    ReadField(record.chetime),
                    ReadField(record.cndiprc),
                    ReadField(record.cfmtime_stopprc),
                    ReadField(record.diff)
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
                WriteResult("서버 메시지 코드 [" + code + "]");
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
        fixedResult.Clear();
        quoteList.Items.Clear();
        rowCount.Text = "수신 레코드 수: 0";
    }
}
