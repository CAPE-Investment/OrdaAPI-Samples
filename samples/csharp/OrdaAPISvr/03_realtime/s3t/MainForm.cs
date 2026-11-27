using System;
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
            api.OnReceiveRealData += OnReceiveRealData;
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
        CleanupSubscription();
        if (!connected)
            return;
        logoutPending = true;
        try
        {
            int result = Report("Logout", api.Logout());
            loggedIn = api.IsLogin() == Success;
            if (!loggedIn)
            {
                ResetSubscription();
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
            {
                GetAccountList();
                if (loggedIn)
                    realStatus.Text = "종목코드를 입력하고 실시간 등록을 누르세요.";
            }
        });
    }

    private void OnLogout()
    {
        WriteResult("OnLogout");
        ResetSubscription();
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
        ResetSubscription();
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
        if (api == null)
            return;

        try
        {
            if (initialized)
            {
                TryCall(delegate { if (api.IsLogin() == Success) Logout(); });
                TryCall(delegate { if (api.IsConnected() == Success) Disconnect(); });
            }
            ResetSession();
            TryCall(delegate { Report("Finalize", api.Finalize()); });
            TryCall(delegate { api.OnConnect -= OnConnect; });
            TryCall(delegate { api.OnLogin -= OnLogin; });
            TryCall(delegate { api.OnLogout -= OnLogout; });
            TryCall(delegate { api.OnDisconnect -= OnDisconnect; });
            TryCall(delegate { api.OnReceiveRealData -= OnReceiveRealData; });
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
        bool realtimeReady = ready && connected && loggedIn && !logoutPending;
        symbol.Enabled = !busy && uncertainCode == null;
        adviseButton.Enabled = realtimeReady && uncertainCode == null;
        unadviseButton.Enabled = realtimeReady && registeredCode != null;
        registeredSymbol.Text = registeredCode ?? "(none)";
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
        if (resultLog.TextLength > 28000)
            resultLog.Text = "[이전 로그 지움]" + Environment.NewLine;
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

    private const int KeyLength = 6;
    private static readonly Encoding Korean = Encoding.GetEncoding(949);
    private readonly byte[] tickBuffer = new byte[Marshal.SizeOf(typeof(S3T.OutBlock))];
    private string registeredCode, uncertainCode;
    private ulong tickCount;

    private void AdviseClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (!initialized || !connected || !loggedIn || logoutPending || uncertainCode != null)
                return;
            string code = symbol.Text;
            if (code.Length != KeyLength)
                throw new InvalidOperationException("종목코드를 6자리로 입력하세요.");
            foreach (char c in code)
                if (!(c >= '0' && c <= '9' || c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z'))
                    throw new InvalidOperationException("종목코드는 ASCII 영문 또는 숫자만 입력하세요.");
            if (code == registeredCode)
            {
                WriteResult("이미 등록한 종목입니다.");
                return;
            }

            // 종목 변경 시 기존 종목 해제가 성공한 뒤 새 종목을 등록합니다.
            if (registeredCode != null)
            {
                int release = Report("UnadviseRealData(S3T)", api.UnadviseRealData(S3T.TRCode, registeredCode, KeyLength));
                if (!connected || !loggedIn)
                    return;
                if (release != Success)
                {
                    realStatus.Text = "기존 종목 해제 실패. 기존 등록 표시를 유지합니다.";
                    return;
                }
                ResetSubscription();
            }
            if (closeRequested)
                return;

            // 실패 반환 시 SDK의 로컬 등록 목록에 남아 있을 수 있어 해당 키를 정리합니다.
            uncertainCode = code;
            realStatus.Text = "등록 상태를 확인할 수 없습니다. 접속 해제 후 다시 접속하세요.";
            int result = Report("AdviseRealData(S3T)", api.AdviseRealData(S3T.TRCode, code, KeyLength));
            if (!connected || !loggedIn)
                return;
            if (result == Success)
            {
                uncertainCode = null;
                registeredCode = code;
                tickCount = 0;
                tickOutput.Clear();
                realStatus.Text = "등록 API 성공. 실시간 데이터 대기 중입니다.";
            }
            else
            {
                int cleanup = Report("등록 실패 키 해제", api.UnadviseRealData(S3T.TRCode, code, KeyLength));
                if (connected && loggedIn && cleanup == Success)
                {
                    ResetSubscription();
                    realStatus.Text = "등록 실패. 현재 등록 종목이 없습니다.";
                }
            }
        });
    }

    private void UnadviseClick(object sender, EventArgs e)
    {
        Execute(delegate
        {
            if (!connected || !loggedIn || logoutPending || registeredCode == null)
                return;
            // 입력 창의 값과 별개로, 등록에 성공했던 실제 키를 사용합니다.
            int result = Report("UnadviseRealData(S3T)", api.UnadviseRealData(S3T.TRCode, registeredCode, KeyLength));
            if (!connected || !loggedIn)
                return;
            if (result == Success)
            {
                ResetSubscription();
                realStatus.Text = "실시간 등록을 해제했습니다.";
            }
            else
                realStatus.Text = "해제 실패. 기존 등록 표시를 유지합니다.";
        });
    }

    private void OnReceiveRealData(string code, ref Array data, int length)
    {
        if (closing || busy || !loggedIn || registeredCode == null)
            return;
        if (code != S3T.TRCode)
        {
            WriteResult("S3T가 아닌 실시간 응답입니다.");
            return;
        }

        byte[] bytes = data as byte[];
        if (bytes == null || length != tickBuffer.Length || bytes.Length != length)
        {
            WriteResult("S3T 수신 자료형 또는 전문 길이가 올바르지 않습니다.");
            return;
        }

        // STA 콜백 안에서 복사하고 변환합니다. DLL 소유 SAFEARRAY는 보관하지 않습니다.
        Buffer.BlockCopy(bytes, 0, tickBuffer, 0, length);
        var outBlock = (S3T.OutBlock)Helper.ByteToObject(tickBuffer, typeof(S3T.OutBlock));
        if (Encoding.ASCII.GetString(outBlock.shcode) != registeredCode)
        {
            WriteResult("현재 등록 종목과 다른 실시간 응답입니다.");
            return;
        }

        var text = new StringBuilder(512);
        text.Append("shcode / short code: ").AppendLine(ReadField(outBlock.shcode));
        text.Append("chetime / trade time: ").AppendLine(ReadField(outBlock.chetime));
        text.Append("price / current price: ").AppendLine(ReadField(outBlock.price));
        text.Append("sign / change direction: ").AppendLine(ReadField(outBlock.sign));
        text.Append("change / price change: ").AppendLine(ReadField(outBlock.change));
        text.Append("drate / change rate: ").AppendLine(ReadField(outBlock.drate));
        text.Append("cgubun / trade category: ").AppendLine(ReadField(outBlock.cgubun));
        text.Append("cvolume / trade quantity: ").AppendLine(ReadField(outBlock.cvolume));
        text.Append("volume / cumulative quantity: ").AppendLine(ReadField(outBlock.volume));
        text.Append("value / cumulative value: ").AppendLine(ReadField(outBlock.value));
        text.Append("cpower / trade strength: ").AppendLine(ReadField(outBlock.cpower));
        text.Append("offerho / offer: ").AppendLine(ReadField(outBlock.offerho));
        text.Append("bidho / bid: ").AppendLine(ReadField(outBlock.bidho));
        text.Append("status / market status: ").AppendLine(ReadField(outBlock.status));
        text.Append("Validated notifications: ").AppendLine((++tickCount).ToString());
        tickOutput.Text = text.ToString();
    }

    private static string ReadField(byte[] field)
    {
        return Korean.GetString(field).TrimEnd(' ', '\0').TrimStart(' ');
    }

    private void CleanupSubscription()
    {
        string code = registeredCode ?? uncertainCode;
        if (!connected || !loggedIn || code == null)
            return;
        TryCall(delegate
        {
            if (Report("UnadviseRealData(S3T)", api.UnadviseRealData(S3T.TRCode, code, KeyLength)) == Success)
                ResetSubscription();
        });
    }

    private void ResetSubscription()
    {
        registeredCode = uncertainCode = null;
        tickCount = 0;
        tickOutput.Clear();
        realStatus.Text = "현재 등록 종목이 없습니다.";
    }
}
