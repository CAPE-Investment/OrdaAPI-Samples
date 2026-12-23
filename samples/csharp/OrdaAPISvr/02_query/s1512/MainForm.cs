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
    private int receivedBlocks;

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

            s1512.InBlock inBlock = new s1512.InBlock();
            byte[] input = null;
            try
            {
                inBlock.shcode = EncodeText(input_shcode.Text, 6, false, false, "ELW 단축코드");
                inBlock._shcode = new byte[] { (byte)' ' };
                int size = Marshal.SizeOf(inBlock);
                input = Helper.objectToByte(inBlock);
                ClearRows();
                lastRequestId = -1;
                submittingQuery = true;
                // 빈 NextKey는 최초 조회를 요청합니다.
                int result = api.RequestData(s1512.TRCode, ref input[0], size, "");
                Report("RequestData(s1512)", result);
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

            if (code != s1512.TRCode || (block != "s1512OutBlock" && block != "s1512OutBlock1" && block != "s1512OutBlock2" && block != "s1512OutBlock3"))
            {
                WriteResult("요청 서비스 또는 출력 블록과 다른 응답을 무시했습니다.");
                return;
            }
            if (payload == null)
            {
                RejectResponse("수신 배열 형식 또는 길이 오류. 이벤트 길이 " + length + "바이트.");
                return;
            }

            // 고정 블록은 도착한 이름별로 변환합니다. 다른 블록의 도착 여부는 추정하지 않습니다.
            if (block == "s1512OutBlock")
            {
                int fixedSize = Marshal.SizeOf(typeof(s1512.OutBlock));
                if (payload.Length != fixedSize)
                {
                    RejectResponse(block + " 고정 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (s1512.OutBlock)Helper.ByteToObject(fixedData, typeof(s1512.OutBlock));
                string[] fields = {
                    "[" + block + " #" + (++receivedBlocks) + "]",
                    "표준코드 = " + ReadField(outBlock.stdcode),
                    "단축코드 = " + ReadField(outBlock.shcode),
                    "한글명 = " + ReadField(outBlock.hname),
                    "체결시간 = " + ReadField(outBlock.chetime),
                    "현재가 = " + ReadField(outBlock.price),
                    "전일대비구분 = " + ReadField(outBlock.sign),
                    "전일대비 = " + ReadField(outBlock.change),
                    "등락율 = " + ReadField(outBlock.diff),
                    "체결량 = " + ReadField(outBlock.cvolume),
                    "누적거래량 = " + ReadField(outBlock.volume),
                    "기준가 = " + ReadField(outBlock.recprice),
                    "가중평균 = " + ReadField(outBlock.avg),
                    "전일거래량 = " + ReadField(outBlock.jnilvolume),
                    "전일동시간거래량 = " + ReadField(outBlock.jvolume),
                    "전일종가 = " + ReadField(outBlock.jnilclose),
                    "거래량차 = " + ReadField(outBlock.volumechg),
                    "거래량차등락율 = " + ReadField(outBlock.volumediff),
                    "시가 = " + ReadField(outBlock.open),
                    "시가등락율 = " + ReadField(outBlock.odiff),
                    "시가시간 = " + ReadField(outBlock.opentime),
                    "고가 = " + ReadField(outBlock.high),
                    "고가등락율 = " + ReadField(outBlock.hdiff),
                    "고가시간 = " + ReadField(outBlock.hightime),
                    "저가 = " + ReadField(outBlock.low),
                    "저가등락율 = " + ReadField(outBlock.ldiff),
                    "저가시간 = " + ReadField(outBlock.lowtime),
                    "52최고가 = " + ReadField(outBlock.high52w),
                    "52최고가등락율 = " + ReadField(outBlock.high52wdiff),
                    "52최고가일 = " + ReadField(outBlock.high52wdate),
                    "52최저가 = " + ReadField(outBlock.low52w),
                    "52최저가등락율 = " + ReadField(outBlock.low52wdiff),
                    "52최저가일 = " + ReadField(outBlock.low52wdate),
                    "소진율 = " + ReadField(outBlock.exhratio),
                    "상장주식수(천) = " + ReadField(outBlock.listing),
                    "수량단위 = " + ReadField(outBlock.memedan),
                    "회전율 = " + ReadField(outBlock.vol),
                    "패리티 = " + ReadField(outBlock.parity),
                    "손익분기 = " + ReadField(outBlock.berate),
                    "기어링 = " + ReadField(outBlock.gearing),
                    "행사가 = " + ReadField(outBlock.elwexec),
                    "발행가 = " + ReadField(outBlock.issueprice),
                    "전환비율 = " + ReadField(outBlock.convrate),
                    "최종거래일 = " + ReadField(outBlock.lastdate),
                    "자본지지 = " + ReadField(outBlock.capt),
                    "e.기어링 = " + ReadField(outBlock.egearing),
                    "프리미엄 = " + ReadField(outBlock.premium),
                    "스프레드 = " + ReadField(outBlock.spread),
                    "최대스프레드 = " + ReadField(outBlock.espread),
                    "이론가 = " + ReadField(outBlock.theoryprice),
                    "내재변동성 = " + ReadField(outBlock.impv),
                    "상태 = " + ReadField(outBlock.moneyness),
                    "델타 = " + ReadField(outBlock.delt),
                    "감마 = " + ReadField(outBlock.gama),
                    "베가 = " + ReadField(outBlock.vega),
                    "쎄타 = " + ReadField(outBlock.ceta),
                    "로 = " + ReadField(outBlock.rhox),
                    "잔존일수 = " + ReadField(outBlock.bjandatecnt),
                    "행사개시일 = " + ReadField(outBlock.mmsdate),
                    "행사종료일 = " + ReadField(outBlock.mmedate),
                    "지급일 = " + ReadField(outBlock.payday),
                    "발행일 = " + ReadField(outBlock.listdate),
                    "LP회원사 = " + ReadField(outBlock.lpmem),
                    "LP보유수량 = " + ReadField(outBlock.lp_holdvol),
                    "기초자산코드 = " + ReadField(outBlock.bcode),
                    "기초자산구분 = " + ReadField(outBlock.bgubun),
                    "기초자산현재가 = " + ReadField(outBlock.bprice),
                    "기초자산전일비구분 = " + ReadField(outBlock.bsign),
                    "기초자산전일비 = " + ReadField(outBlock.bchange),
                    "기초자산등락율 = " + ReadField(outBlock.bdiff),
                    "기초자산거래량 = " + ReadField(outBlock.bvolume),
                    "락구분 = " + ReadField(outBlock.info1),
                    "관리/급등구분 = " + ReadField(outBlock.info2),
                    "정지/연장구분 = " + ReadField(outBlock.info3),
                    "투자/불성실구분 = " + ReadField(outBlock.info4),
                    "장구분 = " + ReadField(outBlock.janginfo),
                    "바스켓구분 = " + ReadField(outBlock.basketgb),
                    "바스켓갯수 = " + ReadField(outBlock.basketcnt),
                    "ELW권리행사방식 = " + ReadField(outBlock.elwtype),
                    "ELW결제방법 = " + ReadField(outBlock.settletype),
                    "LP사주문가능여부 = " + ReadField(outBlock.lpord),
                    "권리내용 = " + ReadField(outBlock.elwdetail),
                    "만기평가가격방식 = " + ReadField(outBlock.valuation),
                    "배분정보구분 = " + ReadField(outBlock.info5)
                };
                if (fixedResult.TextLength > 0)
                    fixedResult.AppendText(Environment.NewLine + Environment.NewLine);
                fixedResult.AppendText(string.Join(Environment.NewLine, fields));
                receivedData = true;
                return;
            }

            if (block == "s1512OutBlock1")
            {
                int fixedSize = Marshal.SizeOf(typeof(s1512.OutBlock1));
                if (payload.Length != fixedSize)
                {
                    RejectResponse(block + " 고정 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (s1512.OutBlock1)Helper.ByteToObject(fixedData, typeof(s1512.OutBlock1));
                string[] fields = {
                    "[" + block + " #" + (++receivedBlocks) + "]",
                    "한글명 = " + ReadField(outBlock.hname),
                    "현재가 = " + ReadField(outBlock.price),
                    "전일대비구분 = " + ReadField(outBlock.sign),
                    "전일대비 = " + ReadField(outBlock.change),
                    "등락율 = " + ReadField(outBlock.diff),
                    "누적거래량 = " + ReadField(outBlock.volume),
                    "전일종가 = " + ReadField(outBlock.jnilclose),
                    "매도호가1 = " + ReadField(outBlock.offerho1),
                    "매수호가1 = " + ReadField(outBlock.bidho1),
                    "매도호가수량1 = " + ReadField(outBlock.offerrem1),
                    "LP매도호가수량1 = " + ReadField(outBlock.lp_offerrem1),
                    "매수호가수량1 = " + ReadField(outBlock.bidrem1),
                    "LP매수호가수량1 = " + ReadField(outBlock.lp_bidrem1),
                    "직전매도대비수량1 = " + ReadField(outBlock.preoffercha1),
                    "직전매수대비수량1 = " + ReadField(outBlock.prebidcha1),
                    "매도호가2 = " + ReadField(outBlock.offerho2),
                    "매수호가2 = " + ReadField(outBlock.bidho2),
                    "매도호가수량2 = " + ReadField(outBlock.offerrem2),
                    "LP매도호가수량2 = " + ReadField(outBlock.lp_offerrem2),
                    "매수호가수량2 = " + ReadField(outBlock.bidrem2),
                    "LP매수호가수량2 = " + ReadField(outBlock.lp_bidrem2),
                    "직전매도대비수량2 = " + ReadField(outBlock.preoffercha2),
                    "직전매수대비수량2 = " + ReadField(outBlock.prebidcha2),
                    "매도호가3 = " + ReadField(outBlock.offerho3),
                    "매수호가3 = " + ReadField(outBlock.bidho3),
                    "매도호가수량3 = " + ReadField(outBlock.offerrem3),
                    "LP매도호가수량3 = " + ReadField(outBlock.lp_offerrem3),
                    "매수호가수량3 = " + ReadField(outBlock.bidrem3),
                    "LP매수호가수량3 = " + ReadField(outBlock.lp_bidrem3),
                    "직전매도대비수량3 = " + ReadField(outBlock.preoffercha3),
                    "직전매수대비수량3 = " + ReadField(outBlock.prebidcha3),
                    "매도호가4 = " + ReadField(outBlock.offerho4),
                    "매수호가4 = " + ReadField(outBlock.bidho4),
                    "매도호가수량4 = " + ReadField(outBlock.offerrem4),
                    "LP매도호가수량4 = " + ReadField(outBlock.lp_offerrem4),
                    "매수호가수량4 = " + ReadField(outBlock.bidrem4),
                    "LP매수호가수량4 = " + ReadField(outBlock.lp_bidrem4),
                    "직전매도대비수량4 = " + ReadField(outBlock.preoffercha4),
                    "직전매수대비수량4 = " + ReadField(outBlock.prebidcha4),
                    "매도호가5 = " + ReadField(outBlock.offerho5),
                    "매수호가5 = " + ReadField(outBlock.bidho5),
                    "매도호가수량5 = " + ReadField(outBlock.offerrem5),
                    "LP매도호가수량5 = " + ReadField(outBlock.lp_offerrem5),
                    "매수호가수량5 = " + ReadField(outBlock.bidrem5),
                    "LP매수호가수량5 = " + ReadField(outBlock.lp_bidrem5),
                    "직전매도대비수량5 = " + ReadField(outBlock.preoffercha5),
                    "직전매수대비수량5 = " + ReadField(outBlock.prebidcha5),
                    "매도호가6 = " + ReadField(outBlock.offerho6),
                    "매수호가6 = " + ReadField(outBlock.bidho6),
                    "매도호가수량6 = " + ReadField(outBlock.offerrem6),
                    "LP매도호가수량6 = " + ReadField(outBlock.lp_offerrem6),
                    "매수호가수량6 = " + ReadField(outBlock.bidrem6),
                    "LP매수호가수량6 = " + ReadField(outBlock.lp_bidrem6),
                    "직전매도대비수량6 = " + ReadField(outBlock.preoffercha6),
                    "직전매수대비수량6 = " + ReadField(outBlock.prebidcha6),
                    "매도호가7 = " + ReadField(outBlock.offerho7),
                    "매수호가7 = " + ReadField(outBlock.bidho7),
                    "매도호가수량7 = " + ReadField(outBlock.offerrem7),
                    "LP매도호가수량7 = " + ReadField(outBlock.lp_offerrem7),
                    "매수호가수량7 = " + ReadField(outBlock.bidrem7),
                    "LP매수호가수량7 = " + ReadField(outBlock.lp_bidrem7),
                    "직전매도대비수량7 = " + ReadField(outBlock.preoffercha7),
                    "직전매수대비수량7 = " + ReadField(outBlock.prebidcha7),
                    "매도호가8 = " + ReadField(outBlock.offerho8),
                    "매수호가8 = " + ReadField(outBlock.bidho8),
                    "매도호가수량8 = " + ReadField(outBlock.offerrem8),
                    "LP매도호가수량8 = " + ReadField(outBlock.lp_offerrem8),
                    "매수호가수량8 = " + ReadField(outBlock.bidrem8),
                    "LP매수호가수량8 = " + ReadField(outBlock.lp_bidrem8),
                    "직전매도대비수량8 = " + ReadField(outBlock.preoffercha8),
                    "직전매수대비수량8 = " + ReadField(outBlock.prebidcha8),
                    "매도호가9 = " + ReadField(outBlock.offerho9),
                    "매수호가9 = " + ReadField(outBlock.bidho9),
                    "매도호가수량9 = " + ReadField(outBlock.offerrem9),
                    "LP매도호가수량9 = " + ReadField(outBlock.lp_offerrem9),
                    "매수호가수량9 = " + ReadField(outBlock.bidrem9),
                    "LP매수호가수량9 = " + ReadField(outBlock.lp_bidrem9),
                    "직전매도대비수량9 = " + ReadField(outBlock.preoffercha9),
                    "직전매수대비수량9 = " + ReadField(outBlock.prebidcha9),
                    "매도호가10 = " + ReadField(outBlock.offerho10),
                    "매수호가10 = " + ReadField(outBlock.bidho10),
                    "매도호가수량10 = " + ReadField(outBlock.offerrem10),
                    "LP매도호가수량10 = " + ReadField(outBlock.lp_offerrem10),
                    "매수호가수량10 = " + ReadField(outBlock.bidrem10),
                    "LP매수호가수량10 = " + ReadField(outBlock.lp_bidrem10),
                    "직전매도대비수량10 = " + ReadField(outBlock.preoffercha10),
                    "직전매수대비수량10 = " + ReadField(outBlock.prebidcha10),
                    "매도호가수량합 = " + ReadField(outBlock.offer),
                    "매수호가수량합 = " + ReadField(outBlock.bid),
                    "직전매도대비수량합 = " + ReadField(outBlock.preoffercha),
                    "직전매수대비수량합 = " + ReadField(outBlock.prebidcha),
                    "수신시간 = " + ReadField(outBlock.hotime),
                    "예상체결가격 = " + ReadField(outBlock.yeprice),
                    "예상체결수량 = " + ReadField(outBlock.yevolume),
                    "예상체결전일구분 = " + ReadField(outBlock.yesign),
                    "예상체결전일대비 = " + ReadField(outBlock.yechange),
                    "예상체결등락율 = " + ReadField(outBlock.yediff),
                    "시간외매도잔량 = " + ReadField(outBlock.tmoffer),
                    "시간외매수잔량 = " + ReadField(outBlock.tmbid),
                    "동시구분 = " + ReadField(outBlock.ho_status),
                    "시가 = " + ReadField(outBlock.open),
                    "고가 = " + ReadField(outBlock.high),
                    "저가 = " + ReadField(outBlock.low)
                };
                if (fixedResult.TextLength > 0)
                    fixedResult.AppendText(Environment.NewLine + Environment.NewLine);
                fixedResult.AppendText(string.Join(Environment.NewLine, fields));
                receivedData = true;
                return;
            }

            if (block == "s1512OutBlock2")
            {
                int fixedSize = Marshal.SizeOf(typeof(s1512.OutBlock2));
                if (payload.Length != fixedSize)
                {
                    RejectResponse(block + " 고정 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (s1512.OutBlock2)Helper.ByteToObject(fixedData, typeof(s1512.OutBlock2));
                string[] fields = {
                    "[" + block + " #" + (++receivedBlocks) + "]",
                    "기초자산표준코드 = " + ReadField(outBlock.bskstdcode),
                    "기초자산코드 = " + ReadField(outBlock.bskcode),
                    "기초자산비율 = " + ReadField(outBlock.bskbno),
                    "기초자산현재가 = " + ReadField(outBlock.bskprice),
                    "기초자산전일비구분 = " + ReadField(outBlock.bsksign),
                    "기초자산전일비 = " + ReadField(outBlock.bskchange),
                    "기초자산등락율 = " + ReadField(outBlock.bskdiff),
                    "기초자산거래량 = " + ReadField(outBlock.bskvolume),
                    "기초자산전일종가 = " + ReadField(outBlock.bskjnilclose)
                };
                if (fixedResult.TextLength > 0)
                    fixedResult.AppendText(Environment.NewLine + Environment.NewLine);
                fixedResult.AppendText(string.Join(Environment.NewLine, fields));
                receivedData = true;
                return;
            }

            if (block == "s1512OutBlock3")
            {
                int fixedSize = Marshal.SizeOf(typeof(s1512.OutBlock3));
                if (payload.Length != fixedSize)
                {
                    RejectResponse(block + " 고정 블록 길이 오류. 수신 " + payload.Length + "바이트.");
                    return;
                }
                byte[] fixedData = new byte[fixedSize];
                Buffer.BlockCopy(payload, 0, fixedData, 0, fixedSize);
                var outBlock = (s1512.OutBlock3)Helper.ByteToObject(fixedData, typeof(s1512.OutBlock3));
                string[] fields = {
                    "[" + block + " #" + (++receivedBlocks) + "]",
                    "한글명 = " + ReadField(outBlock.hname),
                    "현재가 = " + ReadField(outBlock.price),
                    "전일대비구분 = " + ReadField(outBlock.sign),
                    "전일대비 = " + ReadField(outBlock.change),
                    "등락율 = " + ReadField(outBlock.diff),
                    "누적거래량 = " + ReadField(outBlock.volume),
                    "전일종가 = " + ReadField(outBlock.jnilclose),
                    "매도호가1 = " + ReadField(outBlock.offerho1),
                    "매수호가1 = " + ReadField(outBlock.bidho1),
                    "매도호가수량1 = " + ReadField(outBlock.offerrem1),
                    "매수호가수량1 = " + ReadField(outBlock.bidrem1),
                    "직전매도대비수량1 = " + ReadField(outBlock.preoffercha1),
                    "직전매수대비수량1 = " + ReadField(outBlock.prebidcha1),
                    "매도호가2 = " + ReadField(outBlock.offerho2),
                    "매수호가2 = " + ReadField(outBlock.bidho2),
                    "매도호가수량2 = " + ReadField(outBlock.offerrem2),
                    "매수호가수량2 = " + ReadField(outBlock.bidrem2),
                    "직전매도대비수량2 = " + ReadField(outBlock.preoffercha2),
                    "직전매수대비수량2 = " + ReadField(outBlock.prebidcha2),
                    "매도호가3 = " + ReadField(outBlock.offerho3),
                    "매수호가3 = " + ReadField(outBlock.bidho3),
                    "매도호가수량3 = " + ReadField(outBlock.offerrem3),
                    "매수호가수량3 = " + ReadField(outBlock.bidrem3),
                    "직전매도대비수량3 = " + ReadField(outBlock.preoffercha3),
                    "직전매수대비수량3 = " + ReadField(outBlock.prebidcha3),
                    "매도호가4 = " + ReadField(outBlock.offerho4),
                    "매수호가4 = " + ReadField(outBlock.bidho4),
                    "매도호가수량4 = " + ReadField(outBlock.offerrem4),
                    "매수호가수량4 = " + ReadField(outBlock.bidrem4),
                    "직전매도대비수량4 = " + ReadField(outBlock.preoffercha4),
                    "직전매수대비수량4 = " + ReadField(outBlock.prebidcha4),
                    "매도호가5 = " + ReadField(outBlock.offerho5),
                    "매수호가5 = " + ReadField(outBlock.bidho5),
                    "매도호가수량5 = " + ReadField(outBlock.offerrem5),
                    "매수호가수량5 = " + ReadField(outBlock.bidrem5),
                    "직전매도대비수량5 = " + ReadField(outBlock.preoffercha5),
                    "직전매수대비수량5 = " + ReadField(outBlock.prebidcha5),
                    "매도호가6 = " + ReadField(outBlock.offerho6),
                    "매수호가6 = " + ReadField(outBlock.bidho6),
                    "매도호가수량6 = " + ReadField(outBlock.offerrem6),
                    "매수호가수량6 = " + ReadField(outBlock.bidrem6),
                    "직전매도대비수량6 = " + ReadField(outBlock.preoffercha6),
                    "직전매수대비수량6 = " + ReadField(outBlock.prebidcha6),
                    "매도호가7 = " + ReadField(outBlock.offerho7),
                    "매수호가7 = " + ReadField(outBlock.bidho7),
                    "매도호가수량7 = " + ReadField(outBlock.offerrem7),
                    "매수호가수량7 = " + ReadField(outBlock.bidrem7),
                    "직전매도대비수량7 = " + ReadField(outBlock.preoffercha7),
                    "직전매수대비수량7 = " + ReadField(outBlock.prebidcha7),
                    "매도호가8 = " + ReadField(outBlock.offerho8),
                    "매수호가8 = " + ReadField(outBlock.bidho8),
                    "매도호가수량8 = " + ReadField(outBlock.offerrem8),
                    "매수호가수량8 = " + ReadField(outBlock.bidrem8),
                    "직전매도대비수량8 = " + ReadField(outBlock.preoffercha8),
                    "직전매수대비수량8 = " + ReadField(outBlock.prebidcha8),
                    "매도호가9 = " + ReadField(outBlock.offerho9),
                    "매수호가9 = " + ReadField(outBlock.bidho9),
                    "매도호가수량9 = " + ReadField(outBlock.offerrem9),
                    "매수호가수량9 = " + ReadField(outBlock.bidrem9),
                    "직전매도대비수량9 = " + ReadField(outBlock.preoffercha9),
                    "직전매수대비수량9 = " + ReadField(outBlock.prebidcha9),
                    "매도호가10 = " + ReadField(outBlock.offerho10),
                    "매수호가10 = " + ReadField(outBlock.bidho10),
                    "매도호가수량10 = " + ReadField(outBlock.offerrem10),
                    "매수호가수량10 = " + ReadField(outBlock.bidrem10),
                    "직전매도대비수량10 = " + ReadField(outBlock.preoffercha10),
                    "직전매수대비수량10 = " + ReadField(outBlock.prebidcha10),
                    "매도호가수량합 = " + ReadField(outBlock.offer),
                    "매수호가수량합 = " + ReadField(outBlock.bid),
                    "직전매도대비수량합 = " + ReadField(outBlock.preoffercha),
                    "직전매수대비수량합 = " + ReadField(outBlock.prebidcha),
                    "수신시간 = " + ReadField(outBlock.hotime),
                    "예상체결가격 = " + ReadField(outBlock.yeprice),
                    "예상체결수량 = " + ReadField(outBlock.yevolume),
                    "예상체결전일구분 = " + ReadField(outBlock.yesign),
                    "예상체결전일대비 = " + ReadField(outBlock.yechange),
                    "예상체결등락율 = " + ReadField(outBlock.yediff),
                    "시간외매도잔량 = " + ReadField(outBlock.tmoffer),
                    "시간외매수잔량 = " + ReadField(outBlock.tmbid),
                    "동시구분 = " + ReadField(outBlock.ho_status),
                    "단축코드 = " + ReadField(outBlock.shcode),
                    "상한가 = " + ReadField(outBlock.uplmtprice),
                    "하한가 = " + ReadField(outBlock.dnlmtprice),
                    "시가 = " + ReadField(outBlock.open),
                    "고가 = " + ReadField(outBlock.high),
                    "저가 = " + ReadField(outBlock.low)
                };
                if (fixedResult.TextLength > 0)
                    fixedResult.AppendText(Environment.NewLine + Environment.NewLine);
                fixedResult.AppendText(string.Join(Environment.NewLine, fields));
                receivedData = true;
                return;
            }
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
        receivedBlocks = 0;
        fixedResult.Clear();
    }
}
