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
        input_memegb.SelectedIndex = 1;
        input_hogagb.SelectedIndex = 0;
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
            {
                ResetOrder();
                accountList.Items.Clear();
            }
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
        ResetOrder();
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
        ResetOrder();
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
        bool orderIdle = !busy && !closing && requestId < 0 && !sendingOrder;
        orderInputs.Enabled = orderIdle;
        orderButton.Enabled = orderIdle && ready && connected && loggedIn && !logoutPending && orderArmed;
        prepareButton.Enabled = orderIdle && !orderArmed;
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
    private readonly Queue<Action> deferredOrderEvents = new Queue<Action>();
    private int requestId = -1;
    private bool orderArmed = true, sendingOrder, submissionInterrupted;
    private string orderSecret;

    private void OrderClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (!initialized || !connected || !loggedIn || logoutPending ||
                requestId >= 0 || !orderArmed || api.IsLogin() != Success)
                return;

            b8000.InBlock inBlock = new b8000.InBlock();
            byte[] input = null;
            try
            {
                int sideIndex = input_memegb.SelectedIndex;
                int typeIndex = input_hogagb.SelectedIndex;
                string[] quoteTypes = { "00", "03", "06", "07" };
                if (sideIndex < 0 || sideIndex > 1 || typeIndex < 0 || typeIndex >= quoteTypes.Length)
                    throw new InvalidOperationException("매매구분과 호가유형코드를 선택하십시오.");
                if (string.IsNullOrWhiteSpace(input_accno.Text) || string.IsNullOrWhiteSpace(input_expcode.Text))
                    throw new InvalidOperationException("계좌번호와 종목번호를 입력하십시오.");
                string side = sideIndex == 0 ? "1" : "2";
                string quoteType = quoteTypes[typeIndex];
                CheckLength(input_passwd.Text, 8, "계좌비밀번호");

                // 비밀번호를 제외한 필드를 먼저 검증하고, 전송될 값으로 확인창을 표시합니다.
                inBlock.reccnt = Helper.EncodeField(input_reccnt.Text, 5, "레코드갯수", Ansi);
                inBlock.accno = Helper.EncodeField(input_accno.Text, 20, "계좌번호", Ansi);
                inBlock.expcode = Helper.EncodeField(input_expcode.Text, 12, "종목번호", Ansi);
                inBlock.qty = EncodeNumber(input_qty.Text, 16, false, false);
                inBlock.price = EncodeNumber(input_price.Text, 13, true, false);
                inBlock.memegb = Encoding.ASCII.GetBytes(side);
                inBlock.hogagb = Encoding.ASCII.GetBytes(quoteType);
                inBlock.pgmtype = Helper.EncodeField(input_pgmtype.Text, 2, "프로그램호가유형코드", Ansi);
                inBlock.gongtype = Helper.EncodeField(input_gongtype.Text, 1, "공매도가능여부", Ansi);
                inBlock.gonghoga = Helper.EncodeField(input_gonghoga.Text, 1, "공매도호가구분", Ansi);
                string commMedia = api.GetCommMedia();
                if (string.IsNullOrWhiteSpace(commMedia) || Ansi.GetByteCount(commMedia) != 2)
                    throw new InvalidOperationException("통신매체코드를 가져오지 못했거나 길이가 2바이트가 아닙니다.");
                inBlock.tongsingb = Helper.EncodeField(commMedia, 2, "통신매체코드", Ansi);
                inBlock.sinmemecode = Helper.EncodeField(input_sinmemecode.Text, 3, "신용거래코드", Ansi);
                inBlock.loandt = Helper.EncodeField(input_loandt.Text, 8, "대출일", Ansi);
                inBlock.memnumber = Helper.EncodeField(input_memnumber.Text, 3, "회원번호", Ansi);
                inBlock.ordcondgb = Helper.EncodeField(input_ordcondgb.Text, 1, "주문조건구분", Ansi);
                inBlock.stragb = Helper.EncodeField(input_stragb.Text, 6, "전략코드", Ansi);
                inBlock.groupid = Helper.EncodeField(input_groupid.Text, 20, "그룹ID", Ansi);
                inBlock.ordernum = Helper.EncodeField(input_ordernum.Text, 10, "주문회차", Ansi);
                inBlock.portnum = Helper.EncodeField(input_portnum.Text, 10, "포트폴리오번호", Ansi);
                inBlock.basketnum = Helper.EncodeField(input_basketnum.Text, 10, "바스켓번호", Ansi);
                inBlock.tranchnum = Helper.EncodeField(input_tranchnum.Text, 10, "트렌치번호", Ansi);
                inBlock.itemnum = Helper.EncodeField(input_itemnum.Text, 10, "아이템번호", Ansi);
                inBlock.operordnum = Helper.EncodeField(input_operordnum.Text, 12, "운용지시번호", Ansi);
                inBlock.flowsupgb = Helper.EncodeField(input_flowsupgb.Text, 1, "유동성공급자여부", Ansi);
                inBlock.oppbuygb = Helper.EncodeField(input_oppbuygb.Text, 1, "반대매매구분", Ansi);
                inBlock.TrgtOrdMktCode = Helper.EncodeField(input_TrgtOrdMktCode.Text, 2, "목표주문시장코드", Ansi);
                inBlock.TrsrstkStmtDocID = Helper.EncodeField(input_TrsrstkStmtDocID.Text, 5, "자사주신고서ID", Ansi);
                inBlock.CsgnFirmNo = Helper.EncodeField(input_CsgnFirmNo.Text, 5, "위탁사번호", Ansi);
                inBlock.AlgoStrtgCode = Helper.EncodeField(input_AlgoStrtgCode.Text, 1, "알고리즘전략구분코드", Ansi);
                inBlock.TrdrID = Helper.EncodeField(input_TrdrID.Text, 6, "거래자ID", Ansi);
                inBlock.OrdGrpNo = Helper.EncodeField(input_OrdGrpNo.Text, 2, "호가그룹번호", Ansi);
                inBlock.SmpCode = Helper.EncodeField(input_SmpCode.Text, 1, "자전거래방지코드", Ansi);
                inBlock.CfdInvstrClssCode = Helper.EncodeField(input_CfdInvstrClssCode.Text, 4, "CFD투자자분류코드", Ansi);
                inBlock.CndiPrc = EncodeNumber(input_CndiPrc.Text, 13, true, true);
                inBlock.StslID = Helper.EncodeField(input_StslID.Text, 10, "공매도ID", Ansi);
                inBlock.SorTrxMthd = Helper.EncodeField(input_SorTrxMthd.Text, 40, "SOR처리방법", Ansi);
                inBlock.PbArea = Helper.EncodeField(input_PbArea.Text, 50, "PowerBASE내부영역", Ansi);
                string summary = "현물매수주문 (b8000)" +
                    "\n계좌번호 (accno)=" + ReadField(inBlock.accno) +
                    "\n종목번호 (expcode)=" + ReadField(inBlock.expcode) +
                    "\n주문수량 (qty)=" + ReadField(inBlock.qty) +
                    "\n주문가 (price)=" + ReadField(inBlock.price) +
                    "\nmemegb=" + input_memegb.Text + "\nhogagb=" + input_hogagb.Text +
                    "\n입력 내용을 확인하고 주문하시겠습니까?";
                if (MessageBox.Show(this, summary, "주문 전송 확인", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes ||
                    closeRequested || !connected || !loggedIn)
                    return;
                if (api.IsLogin() != Success || closeRequested || !connected || !loggedIn)
                    return;

                orderSecret = input_passwd.Text.TrimEnd(' ');
                inBlock.passwd = Helper.EncodeField(input_passwd.Text, 8, "계좌비밀번호", Ansi);
                int size = Marshal.SizeOf(inBlock);
                input = Helper.objectToByte(inBlock);

                // 요청 ID가 정해질 때까지 재진입 통지를 보관합니다.
                orderArmed = false;
                submissionInterrupted = false;
                sendingOrder = true;
                int result = api.RequestData(b8000.TRCode, ref input[0], size, "");
                if (submissionInterrupted)
                    return;
                if (result < 0 || result > 255)
                    WriteOrder("주문 요청 실패 (API 반환값 " + result + ").");
                else
                {
                    requestId = result;
                    WriteOrder("주문 요청 전송 완료. 요청 ID " + result + ". 주문 응답 대기 중입니다.");
                    queryTimer.Start();
                }
            }
            catch (COMException)
            {
                if (sendingOrder && !submissionInterrupted)
                    WriteUnknown("주문 요청 호출 중 COM 오류");
                throw;
            }
            finally
            {
                if (input != null)
                    Array.Clear(input, 0, input.Length);
                if (inBlock.passwd != null)
                    Array.Clear(inBlock.passwd, 0, inBlock.passwd.Length);
                input_passwd.Clear();
                sendingOrder = false;
                while (deferredOrderEvents.Count > 0)
                    deferredOrderEvents.Dequeue()();
                if (requestId < 0)
                    orderSecret = null;
            }
        });
    }

    private void PrepareClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (orderArmed || requestId >= 0)
                return;
            if (MessageBox.Show(this,
                    "이전 주문의 실제 처리 결과를 확인했습니까?\n미확인 주문을 다시 전송하면 중복 주문이 발생할 수 있습니다.",
                    "새 주문 준비", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes && !closeRequested)
                orderArmed = true;
        });
    }

    private static byte[] EncodeNumber(string text, int width, bool price, bool condition)
    {
        string value = text.Trim(' ', '\t', '\r', '\n', '\v', '\f');
        if (condition && (value.Length == 0 || value == "0000000000.00"))
            value = "0";
        int integerWidth = price ? width - 3 : width;
        if (value.Length == 0 || value.Length > integerWidth)
            throw new InvalidOperationException("수량·가격은 공백을 제외한 숫자를 필드 길이 이내로 입력하십시오.");
        foreach (char c in value)
            if (c < '0' || c > '9')
                throw new InvalidOperationException("수량·가격은 음수나 기타 문자 없이 숫자로 입력하십시오.");
        return Encoding.ASCII.GetBytes(value.PadLeft(integerWidth, '0') + (price ? ".00" : ""));
    }

    private void OnReceiveData(int id, string code, string block, ref Array data, int length)
    {
        if (closing || (!sendingOrder && (requestId < 0 || id != requestId)))
            return;

        int fixedSize = Marshal.SizeOf(typeof(b8000.OutBlock));
        int resultSize = Marshal.SizeOf(typeof(b8000.OutBlock1));
        byte[] bytes = data as byte[];
        byte[] payload = bytes != null && length == fixedSize + resultSize && bytes.Length == length
            ? (byte[])bytes.Clone() : null;

        DispatchOrderEvent(delegate
        {
            try
            {
                if (requestId < 0 || id != requestId)
                    return;
                if (code != b8000.TRCode || !string.IsNullOrEmpty(block) || payload == null)
                {
                    // 동일 요청의 정상 응답이 뒤따를 수 있으므로 응답을 계속 기다립니다.
                    WriteUnknown("주문 응답의 서비스·블록명·길이 또는 자료형 오류");
                    return;
                }

                byte[] fixedData = new byte[fixedSize];
                b8000.OutBlock out1 = new b8000.OutBlock();
                try
                {
                    Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                    out1 = (b8000.OutBlock)Helper.ByteToObject(fixedData, typeof(b8000.OutBlock));
                }
                finally
                {
                    Array.Clear(fixedData, 0, fixedData.Length);
                    if (out1.passwd != null)
                        Array.Clear(out1.passwd, 0, out1.passwd.Length);
                }
                byte[] resultData = new byte[resultSize];
                Buffer.BlockCopy(payload, fixedSize, resultData, 0, resultSize);
                var out2 = (b8000.OutBlock1)Helper.ByteToObject(resultData, typeof(b8000.OutBlock1));
                var output = new StringBuilder();
                output.AppendLine("b8000OutBlock");
                output.Append("reccnt=").AppendLine(ReadField(out1.reccnt));
                output.Append("accno=").AppendLine(ReadField(out1.accno));
                output.Append("passwd=").AppendLine("[redacted]");
                output.Append("expcode=").AppendLine(ReadField(out1.expcode));
                output.Append("qty=").AppendLine(ReadField(out1.qty));
                output.Append("price=").AppendLine(ReadField(out1.price));
                output.Append("memegb=").AppendLine(ReadField(out1.memegb));
                output.Append("hogagb=").AppendLine(ReadField(out1.hogagb));
                output.Append("pgmtype=").AppendLine(ReadField(out1.pgmtype));
                output.Append("gongtype=").AppendLine(ReadField(out1.gongtype));
                output.Append("gonghoga=").AppendLine(ReadField(out1.gonghoga));
                output.Append("tongsingb=").AppendLine(ReadField(out1.tongsingb));
                output.Append("sinmemecode=").AppendLine(ReadField(out1.sinmemecode));
                output.Append("loandt=").AppendLine(ReadField(out1.loandt));
                output.Append("memnumber=").AppendLine(ReadField(out1.memnumber));
                output.Append("ordcondgb=").AppendLine(ReadField(out1.ordcondgb));
                output.Append("stragb=").AppendLine(ReadField(out1.stragb));
                output.Append("groupid=").AppendLine(ReadField(out1.groupid));
                output.Append("ordernum=").AppendLine(ReadField(out1.ordernum));
                output.Append("portnum=").AppendLine(ReadField(out1.portnum));
                output.Append("basketnum=").AppendLine(ReadField(out1.basketnum));
                output.Append("tranchnum=").AppendLine(ReadField(out1.tranchnum));
                output.Append("itemnum=").AppendLine(ReadField(out1.itemnum));
                output.Append("operordnum=").AppendLine(ReadField(out1.operordnum));
                output.Append("flowsupgb=").AppendLine(ReadField(out1.flowsupgb));
                output.Append("oppbuygb=").AppendLine(ReadField(out1.oppbuygb));
                output.Append("TrgtOrdMktCode=").AppendLine(ReadField(out1.TrgtOrdMktCode));
                output.Append("TrsrstkStmtDocID=").AppendLine(ReadField(out1.TrsrstkStmtDocID));
                output.Append("CsgnFirmNo=").AppendLine(ReadField(out1.CsgnFirmNo));
                output.Append("AlgoStrtgCode=").AppendLine(ReadField(out1.AlgoStrtgCode));
                output.Append("TrdrID=").AppendLine(ReadField(out1.TrdrID));
                output.Append("OrdGrpNo=").AppendLine(ReadField(out1.OrdGrpNo));
                output.Append("SmpCode=").AppendLine(ReadField(out1.SmpCode));
                output.Append("CfdInvstrClssCode=").AppendLine(ReadField(out1.CfdInvstrClssCode));
                output.Append("CndiPrc=").AppendLine(ReadField(out1.CndiPrc));
                output.Append("StslID=").AppendLine(ReadField(out1.StslID));
                output.Append("SorTrxMthd=").AppendLine(ReadField(out1.SorTrxMthd));
                output.Append("PbArea=").AppendLine(ReadField(out1.PbArea));
                output.AppendLine("b8000OutBlock1");
                output.Append("reccnt=").AppendLine(ReadField(out2.reccnt));
                output.Append("OrdMktCode0=").AppendLine(ReadField(out2.OrdMktCode0));
                output.Append("OrdNo0=").AppendLine(ReadField(out2.OrdNo0));
                output.Append("OrdMktCode1=").AppendLine(ReadField(out2.OrdMktCode1));
                output.Append("OrdNo1=").AppendLine(ReadField(out2.OrdNo1));
                output.Append("OrdMktCode2=").AppendLine(ReadField(out2.OrdMktCode2));
                output.Append("OrdNo2=").AppendLine(ReadField(out2.OrdNo2));
                output.Append("OrdMktCode3=").AppendLine(ReadField(out2.OrdMktCode3));
                output.Append("OrdNo3=").AppendLine(ReadField(out2.OrdNo3));
                output.Append("OrdMktCode4=").AppendLine(ReadField(out2.OrdMktCode4));
                output.Append("OrdNo4=").AppendLine(ReadField(out2.OrdNo4));
                output.Append("ordtime=").AppendLine(ReadField(out2.ordtime));
                output.Append("ordcode=").AppendLine(ReadField(out2.ordcode));
                output.Append("expcode=").AppendLine(ReadField(out2.expcode));
                output.Append("operno=").AppendLine(ReadField(out2.operno));
                output.Append("ordamt=").AppendLine(ReadField(out2.ordamt));
                output.Append("fillermemegb=").AppendLine(ReadField(out2.fillermemegb));
                output.Append("oppbuyseqno=").AppendLine(ReadField(out2.oppbuyseqno));
                output.Append("preeordno=").AppendLine(ReadField(out2.preeordno));
                output.Append("realordcnt=").AppendLine(ReadField(out2.realordcnt));
                output.Append("recoordcnt=").AppendLine(ReadField(out2.recoordcnt));
                output.Append("cashordamt=").AppendLine(ReadField(out2.cashordamt));
                output.Append("daeordamt=").AppendLine(ReadField(out2.daeordamt));
                output.Append("recordamt=").AppendLine(ReadField(out2.recordamt));
                output.Append("accno=").AppendLine(ReadField(out2.accno));
                output.Append("hname=").AppendLine(ReadField(out2.hname));
                WriteOrder("주문 결과 수신. 요청 ID " + id + ".");
                WriteOrder(output.ToString());

                if (HasOrderNumber(out2.OrdNo0) || HasOrderNumber(out2.OrdNo1) ||
                    HasOrderNumber(out2.OrdNo2) || HasOrderNumber(out2.OrdNo3) || HasOrderNumber(out2.OrdNo4))
                    WriteOrder("주문 접수 확인: 응답에 주문번호가 있습니다. 체결 여부는 주문 내역에서 확인하십시오.");
                else
                    WriteUnknown("유효한 주문번호 없음. 거부 또는 오류 여부는 서버 메시지와 주문 내역에서 확인하십시오");
                FinishOrder();
            }
            finally
            {
                if (payload != null)
                    Array.Clear(payload, 0, payload.Length);
            }
        });
    }

    private static bool HasOrderNumber(byte[] field)
    {
        string number = ReadField(field).TrimStart(' ');
        bool nonZero = false;
        foreach (char c in number)
        {
            if (c < '0' || c > '9')
                return false;
            nonZero |= c != '0';
        }
        return nonZero;
    }

    private static string ReadField(byte[] field)
    {
        char[] chars = Korean.GetString(field).TrimEnd(' ', '\0').ToCharArray();
        for (int i = 0; i < chars.Length; i++)
            if (chars[i] < ' ')
                chars[i] = '?';
        return new string(chars);
    }

    private void OnReceiveMsgData(int id, string code, string message)
    {
        if (closing || (!sendingOrder && (requestId < 0 || id != requestId)))
            return;
        string text = Redact("서버 메시지 [" + code + "] " + message);
        // COM은 MESSAGE_DATA와 SYSTEM_ERROR_DATA를 같은 이벤트로 전달합니다.
        DispatchOrderEvent(delegate
        {
            if (requestId >= 0 && id == requestId)
                WriteOrder(text);
        });
    }

    private void OnTimeOut(int id)
    {
        DispatchOrderEvent(delegate
        {
            if (requestId >= 0 && id == requestId)
                OrderTimeout(this, EventArgs.Empty);
        });
    }

    private void DispatchOrderEvent(Action callback)
    {
        if (sendingOrder)
            deferredOrderEvents.Enqueue(callback);
        else if (!closing)
            callback();
    }

    private void OrderTimeout(object sender, EventArgs e)
    {
        if (requestId < 0)
            return;
        WriteUnknown("주문 응답 시간 초과");
        FinishOrder();
    }

    private void ResetOrder()
    {
        if (requestId >= 0 || (sendingOrder && !submissionInterrupted))
            WriteUnknown("주문 처리 중 세션 또는 프로그램 종료");
        if (sendingOrder)
            submissionInterrupted = true;
        input_passwd.Clear();
        FinishOrder();
    }

    private void FinishOrder()
    {
        queryTimer.Stop();
        requestId = -1;
        orderSecret = null;
        UpdateControls();
    }

    private void WriteUnknown(string reason)
    {
        WriteOrder(reason + ". 주문 결과 미확정. 재주문 전에 실제 주문 내역을 확인하십시오.");
    }

    private string Redact(string message)
    {
        return string.IsNullOrEmpty(orderSecret) ? message : message.Replace(orderSecret, "[redacted]");
    }

    private void WriteOrder(string message)
    {
        if (orderLog.TextLength > 200000)
            orderLog.Clear();
        orderLog.AppendText(Redact(message) + Environment.NewLine);
    }
}
