partial class MainForm
{
    private System.Windows.Forms.TextBox fixedResult;
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.RadioButton development;
    private System.Windows.Forms.RadioButton production;
    private System.Windows.Forms.TextBox host;
    private System.Windows.Forms.TextBox port;
    private System.Windows.Forms.Button connectButton;
    private System.Windows.Forms.Button disconnectButton;
    private System.Windows.Forms.TextBox loginId;
    private System.Windows.Forms.TextBox password;
    private System.Windows.Forms.TextBox certificate;
    private System.Windows.Forms.Button loginButton;
    private System.Windows.Forms.Button logoutButton;
    private System.Windows.Forms.Label connectionStatus;
    private System.Windows.Forms.Label loginStatus;
    private System.Windows.Forms.ListView accountList;
    private System.Windows.Forms.TextBox resultLog;
    private System.Windows.Forms.Label serverLabel;
    private System.Windows.Forms.Label hostLabel;
    private System.Windows.Forms.Label portLabel;
    private System.Windows.Forms.Label idLabel;
    private System.Windows.Forms.Label passwordLabel;
    private System.Windows.Forms.Label certificateLabel;
    private System.Windows.Forms.Label connectionLabel;
    private System.Windows.Forms.Label loginLabel;
    private System.Windows.Forms.Label accountsLabel;
    private System.Windows.Forms.Label resultsLabel;
    private System.Windows.Forms.ColumnHeader accountNumber;
    private System.Windows.Forms.ColumnHeader accountName;
    private System.Windows.Forms.Label label_yyyymm;
    private System.Windows.Forms.TextBox input_yyyymm;
    private System.Windows.Forms.ListView secondList;
    private System.Windows.Forms.ColumnHeader quoteList_actprice;
    private System.Windows.Forms.ColumnHeader quoteList_optcode;
    private System.Windows.Forms.ColumnHeader quoteList_price;
    private System.Windows.Forms.ColumnHeader quoteList_sign;
    private System.Windows.Forms.ColumnHeader quoteList_change;
    private System.Windows.Forms.ColumnHeader quoteList_diff;
    private System.Windows.Forms.ColumnHeader quoteList_volume;
    private System.Windows.Forms.ColumnHeader quoteList_iv;
    private System.Windows.Forms.ColumnHeader quoteList_mgjv;
    private System.Windows.Forms.ColumnHeader quoteList_mgjvupdn;
    private System.Windows.Forms.ColumnHeader quoteList_offerho1;
    private System.Windows.Forms.ColumnHeader quoteList_bidho1;
    private System.Windows.Forms.ColumnHeader quoteList_cvolume;
    private System.Windows.Forms.ColumnHeader quoteList_delt;
    private System.Windows.Forms.ColumnHeader quoteList_gama;
    private System.Windows.Forms.ColumnHeader quoteList_vega;
    private System.Windows.Forms.ColumnHeader quoteList_ceta;
    private System.Windows.Forms.ColumnHeader quoteList_rhox;
    private System.Windows.Forms.ColumnHeader quoteList_theoryprice;
    private System.Windows.Forms.ColumnHeader quoteList_impv;
    private System.Windows.Forms.ColumnHeader quoteList_timevl;
    private System.Windows.Forms.ColumnHeader quoteList_jvolume;
    private System.Windows.Forms.ColumnHeader quoteList_parpl;
    private System.Windows.Forms.ColumnHeader quoteList_jngo;
    private System.Windows.Forms.ColumnHeader quoteList_offerrem1;
    private System.Windows.Forms.ColumnHeader quoteList_bidrem1;
    private System.Windows.Forms.ColumnHeader quoteList_open;
    private System.Windows.Forms.ColumnHeader quoteList_high;
    private System.Windows.Forms.ColumnHeader quoteList_low;
    private System.Windows.Forms.ColumnHeader quoteList_atmgubun;
    private System.Windows.Forms.ColumnHeader quoteList_jisuconv;
    private System.Windows.Forms.ColumnHeader quoteList_value;
    private System.Windows.Forms.ColumnHeader quoteList_yeprice;
    private System.Windows.Forms.ColumnHeader quoteList_yechange;
    private System.Windows.Forms.ColumnHeader quoteList_yediff;
    private System.Windows.Forms.ColumnHeader quoteList_yevolume;
    private System.Windows.Forms.ColumnHeader secondList_actprice;
    private System.Windows.Forms.ColumnHeader secondList_optcode;
    private System.Windows.Forms.ColumnHeader secondList_price;
    private System.Windows.Forms.ColumnHeader secondList_sign;
    private System.Windows.Forms.ColumnHeader secondList_change;
    private System.Windows.Forms.ColumnHeader secondList_diff;
    private System.Windows.Forms.ColumnHeader secondList_volume;
    private System.Windows.Forms.ColumnHeader secondList_iv;
    private System.Windows.Forms.ColumnHeader secondList_mgjv;
    private System.Windows.Forms.ColumnHeader secondList_mgjvupdn;
    private System.Windows.Forms.ColumnHeader secondList_offerho1;
    private System.Windows.Forms.ColumnHeader secondList_bidho1;
    private System.Windows.Forms.ColumnHeader secondList_cvolume;
    private System.Windows.Forms.ColumnHeader secondList_delt;
    private System.Windows.Forms.ColumnHeader secondList_gama;
    private System.Windows.Forms.ColumnHeader secondList_vega;
    private System.Windows.Forms.ColumnHeader secondList_ceta;
    private System.Windows.Forms.ColumnHeader secondList_rhox;
    private System.Windows.Forms.ColumnHeader secondList_theoryprice;
    private System.Windows.Forms.ColumnHeader secondList_impv;
    private System.Windows.Forms.ColumnHeader secondList_timevl;
    private System.Windows.Forms.ColumnHeader secondList_jvolume;
    private System.Windows.Forms.ColumnHeader secondList_parpl;
    private System.Windows.Forms.ColumnHeader secondList_jngo;
    private System.Windows.Forms.ColumnHeader secondList_offerrem1;
    private System.Windows.Forms.ColumnHeader secondList_bidrem1;
    private System.Windows.Forms.ColumnHeader secondList_open;
    private System.Windows.Forms.ColumnHeader secondList_high;
    private System.Windows.Forms.ColumnHeader secondList_low;
    private System.Windows.Forms.ColumnHeader secondList_atmgubun;
    private System.Windows.Forms.ColumnHeader secondList_jisuconv;
    private System.Windows.Forms.ColumnHeader secondList_value;
    private System.Windows.Forms.ColumnHeader secondList_yeprice;
    private System.Windows.Forms.ColumnHeader secondList_yechange;
    private System.Windows.Forms.ColumnHeader secondList_yediff;
    private System.Windows.Forms.ColumnHeader secondList_yevolume;
    private System.Windows.Forms.Label queryTitle;
    private System.Windows.Forms.Button queryButton;
    private System.Windows.Forms.Label rowCount;
    private System.Windows.Forms.ListView quoteList;
    private System.Windows.Forms.Timer queryTimer;
    private System.Windows.Forms.Timer sessionTimer;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.serverLabel = new System.Windows.Forms.Label();
        this.development = new System.Windows.Forms.RadioButton();
        this.production = new System.Windows.Forms.RadioButton();
        this.hostLabel = new System.Windows.Forms.Label();
        this.host = new System.Windows.Forms.TextBox();
        this.portLabel = new System.Windows.Forms.Label();
        this.port = new System.Windows.Forms.TextBox();
        this.connectButton = new System.Windows.Forms.Button();
        this.disconnectButton = new System.Windows.Forms.Button();
        this.idLabel = new System.Windows.Forms.Label();
        this.loginId = new System.Windows.Forms.TextBox();
        this.passwordLabel = new System.Windows.Forms.Label();
        this.password = new System.Windows.Forms.TextBox();
        this.certificateLabel = new System.Windows.Forms.Label();
        this.certificate = new System.Windows.Forms.TextBox();
        this.loginButton = new System.Windows.Forms.Button();
        this.logoutButton = new System.Windows.Forms.Button();
        this.connectionLabel = new System.Windows.Forms.Label();
        this.connectionStatus = new System.Windows.Forms.Label();
        this.loginLabel = new System.Windows.Forms.Label();
        this.loginStatus = new System.Windows.Forms.Label();
        this.accountsLabel = new System.Windows.Forms.Label();
        this.accountList = new System.Windows.Forms.ListView();
        this.resultsLabel = new System.Windows.Forms.Label();
        this.resultLog = new System.Windows.Forms.TextBox();
        this.accountNumber = new System.Windows.Forms.ColumnHeader();
        this.accountName = new System.Windows.Forms.ColumnHeader();
        this.sessionTimer = new System.Windows.Forms.Timer(this.components);
        this.label_yyyymm = new System.Windows.Forms.Label();
        this.input_yyyymm = new System.Windows.Forms.TextBox();
        this.secondList = new System.Windows.Forms.ListView();
        this.quoteList_actprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_optcode = new System.Windows.Forms.ColumnHeader();
        this.quoteList_price = new System.Windows.Forms.ColumnHeader();
        this.quoteList_sign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_change = new System.Windows.Forms.ColumnHeader();
        this.quoteList_diff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_volume = new System.Windows.Forms.ColumnHeader();
        this.quoteList_iv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_mgjv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_mgjvupdn = new System.Windows.Forms.ColumnHeader();
        this.quoteList_offerho1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_bidho1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_cvolume = new System.Windows.Forms.ColumnHeader();
        this.quoteList_delt = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gama = new System.Windows.Forms.ColumnHeader();
        this.quoteList_vega = new System.Windows.Forms.ColumnHeader();
        this.quoteList_ceta = new System.Windows.Forms.ColumnHeader();
        this.quoteList_rhox = new System.Windows.Forms.ColumnHeader();
        this.quoteList_theoryprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_impv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_timevl = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jvolume = new System.Windows.Forms.ColumnHeader();
        this.quoteList_parpl = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jngo = new System.Windows.Forms.ColumnHeader();
        this.quoteList_offerrem1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_bidrem1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_open = new System.Windows.Forms.ColumnHeader();
        this.quoteList_high = new System.Windows.Forms.ColumnHeader();
        this.quoteList_low = new System.Windows.Forms.ColumnHeader();
        this.quoteList_atmgubun = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jisuconv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_value = new System.Windows.Forms.ColumnHeader();
        this.quoteList_yeprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_yechange = new System.Windows.Forms.ColumnHeader();
        this.quoteList_yediff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_yevolume = new System.Windows.Forms.ColumnHeader();
        this.secondList_actprice = new System.Windows.Forms.ColumnHeader();
        this.secondList_optcode = new System.Windows.Forms.ColumnHeader();
        this.secondList_price = new System.Windows.Forms.ColumnHeader();
        this.secondList_sign = new System.Windows.Forms.ColumnHeader();
        this.secondList_change = new System.Windows.Forms.ColumnHeader();
        this.secondList_diff = new System.Windows.Forms.ColumnHeader();
        this.secondList_volume = new System.Windows.Forms.ColumnHeader();
        this.secondList_iv = new System.Windows.Forms.ColumnHeader();
        this.secondList_mgjv = new System.Windows.Forms.ColumnHeader();
        this.secondList_mgjvupdn = new System.Windows.Forms.ColumnHeader();
        this.secondList_offerho1 = new System.Windows.Forms.ColumnHeader();
        this.secondList_bidho1 = new System.Windows.Forms.ColumnHeader();
        this.secondList_cvolume = new System.Windows.Forms.ColumnHeader();
        this.secondList_delt = new System.Windows.Forms.ColumnHeader();
        this.secondList_gama = new System.Windows.Forms.ColumnHeader();
        this.secondList_vega = new System.Windows.Forms.ColumnHeader();
        this.secondList_ceta = new System.Windows.Forms.ColumnHeader();
        this.secondList_rhox = new System.Windows.Forms.ColumnHeader();
        this.secondList_theoryprice = new System.Windows.Forms.ColumnHeader();
        this.secondList_impv = new System.Windows.Forms.ColumnHeader();
        this.secondList_timevl = new System.Windows.Forms.ColumnHeader();
        this.secondList_jvolume = new System.Windows.Forms.ColumnHeader();
        this.secondList_parpl = new System.Windows.Forms.ColumnHeader();
        this.secondList_jngo = new System.Windows.Forms.ColumnHeader();
        this.secondList_offerrem1 = new System.Windows.Forms.ColumnHeader();
        this.secondList_bidrem1 = new System.Windows.Forms.ColumnHeader();
        this.secondList_open = new System.Windows.Forms.ColumnHeader();
        this.secondList_high = new System.Windows.Forms.ColumnHeader();
        this.secondList_low = new System.Windows.Forms.ColumnHeader();
        this.secondList_atmgubun = new System.Windows.Forms.ColumnHeader();
        this.secondList_jisuconv = new System.Windows.Forms.ColumnHeader();
        this.secondList_value = new System.Windows.Forms.ColumnHeader();
        this.secondList_yeprice = new System.Windows.Forms.ColumnHeader();
        this.secondList_yechange = new System.Windows.Forms.ColumnHeader();
        this.secondList_yediff = new System.Windows.Forms.ColumnHeader();
        this.secondList_yevolume = new System.Windows.Forms.ColumnHeader();
        this.queryTitle = new System.Windows.Forms.Label();
        this.queryButton = new System.Windows.Forms.Button();
        this.rowCount = new System.Windows.Forms.Label();
        this.quoteList = new System.Windows.Forms.ListView();
        this.queryTimer = new System.Windows.Forms.Timer(this.components);
        this.fixedResult = new System.Windows.Forms.TextBox();
        this.SuspendLayout();

        this.serverLabel.Location = new System.Drawing.Point(18, 18);
        this.serverLabel.Name = "serverLabel";
        this.serverLabel.Size = new System.Drawing.Size(130, 22);
        this.serverLabel.TabIndex = 0;
        this.serverLabel.Text = "서버 구분";

        this.development.Location = new System.Drawing.Point(165, 15);
        this.development.Name = "development";
        this.development.Size = new System.Drawing.Size(110, 25);
        this.development.TabIndex = 1;
        this.development.Text = "개발서버";
        this.development.Checked = true;

        this.production.Location = new System.Drawing.Point(284, 15);
        this.production.Name = "production";
        this.production.Size = new System.Drawing.Size(110, 25);
        this.production.TabIndex = 2;
        this.production.Text = "운영서버";

        this.hostLabel.Location = new System.Drawing.Point(18, 52);
        this.hostLabel.Name = "hostLabel";
        this.hostLabel.Size = new System.Drawing.Size(130, 22);
        this.hostLabel.TabIndex = 3;
        this.hostLabel.Text = "서버 주소";

        this.host.Location = new System.Drawing.Point(165, 49);
        this.host.Name = "host";
        this.host.Size = new System.Drawing.Size(315, 23);
        this.host.TabIndex = 4;
        this.host.Text = "api-dev.capefn.com";

        this.portLabel.Location = new System.Drawing.Point(493, 52);
        this.portLabel.Name = "portLabel";
        this.portLabel.Size = new System.Drawing.Size(39, 22);
        this.portLabel.TabIndex = 5;
        this.portLabel.Text = "포트";

        this.port.Location = new System.Drawing.Point(535, 49);
        this.port.Name = "port";
        this.port.Size = new System.Drawing.Size(79, 23);
        this.port.TabIndex = 6;
        this.port.Text = "8080";
        this.port.MaxLength = 5;

        this.connectButton.Location = new System.Drawing.Point(395, 81);
        this.connectButton.Name = "connectButton";
        this.connectButton.Size = new System.Drawing.Size(105, 29);
        this.connectButton.TabIndex = 7;
        this.connectButton.Text = "접속";

        this.disconnectButton.Location = new System.Drawing.Point(509, 81);
        this.disconnectButton.Name = "disconnectButton";
        this.disconnectButton.Size = new System.Drawing.Size(105, 29);
        this.disconnectButton.TabIndex = 8;
        this.disconnectButton.Text = "접속 해제";

        this.idLabel.Location = new System.Drawing.Point(18, 126);
        this.idLabel.Name = "idLabel";
        this.idLabel.Size = new System.Drawing.Size(145, 22);
        this.idLabel.TabIndex = 9;
        this.idLabel.Text = "로그인 ID";

        this.loginId.Location = new System.Drawing.Point(165, 123);
        this.loginId.Name = "loginId";
        this.loginId.Size = new System.Drawing.Size(449, 23);
        this.loginId.TabIndex = 10;
        this.loginId.MaxLength = 15;

        this.passwordLabel.Location = new System.Drawing.Point(18, 158);
        this.passwordLabel.Name = "passwordLabel";
        this.passwordLabel.Size = new System.Drawing.Size(145, 22);
        this.passwordLabel.TabIndex = 11;
        this.passwordLabel.Text = "로그인 비밀번호";

        this.password.Location = new System.Drawing.Point(165, 155);
        this.password.Name = "password";
        this.password.Size = new System.Drawing.Size(449, 23);
        this.password.TabIndex = 12;
        this.password.MaxLength = 15;
        this.password.UseSystemPasswordChar = true;

        this.certificateLabel.Location = new System.Drawing.Point(18, 190);
        this.certificateLabel.Name = "certificateLabel";
        this.certificateLabel.Size = new System.Drawing.Size(145, 22);
        this.certificateLabel.TabIndex = 13;
        this.certificateLabel.Text = "공동인증서 비밀번호";

        this.certificate.Location = new System.Drawing.Point(165, 187);
        this.certificate.Name = "certificate";
        this.certificate.Size = new System.Drawing.Size(449, 23);
        this.certificate.TabIndex = 14;
        this.certificate.MaxLength = 15;
        this.certificate.UseSystemPasswordChar = true;

        this.loginButton.Location = new System.Drawing.Point(395, 219);
        this.loginButton.Name = "loginButton";
        this.loginButton.Size = new System.Drawing.Size(105, 29);
        this.loginButton.TabIndex = 15;
        this.loginButton.Text = "로그인";

        this.logoutButton.Location = new System.Drawing.Point(509, 219);
        this.logoutButton.Name = "logoutButton";
        this.logoutButton.Size = new System.Drawing.Size(105, 29);
        this.logoutButton.TabIndex = 16;
        this.logoutButton.Text = "로그아웃";

        this.connectionLabel.Location = new System.Drawing.Point(18, 264);
        this.connectionLabel.Name = "connectionLabel";
        this.connectionLabel.Size = new System.Drawing.Size(130, 22);
        this.connectionLabel.TabIndex = 17;
        this.connectionLabel.Text = "접속 상태";

        this.connectionStatus.Location = new System.Drawing.Point(165, 264);
        this.connectionStatus.Name = "connectionStatus";
        this.connectionStatus.Size = new System.Drawing.Size(120, 22);
        this.connectionStatus.TabIndex = 18;
        this.connectionStatus.Text = "미접속";

        this.loginLabel.Location = new System.Drawing.Point(303, 264);
        this.loginLabel.Name = "loginLabel";
        this.loginLabel.Size = new System.Drawing.Size(88, 22);
        this.loginLabel.TabIndex = 19;
        this.loginLabel.Text = "로그인 상태";

        this.loginStatus.Location = new System.Drawing.Point(395, 264);
        this.loginStatus.Name = "loginStatus";
        this.loginStatus.Size = new System.Drawing.Size(219, 22);
        this.loginStatus.TabIndex = 20;
        this.loginStatus.Text = "로그인 전";

        this.accountsLabel.Location = new System.Drawing.Point(18, 298);
        this.accountsLabel.Name = "accountsLabel";
        this.accountsLabel.Size = new System.Drawing.Size(130, 22);
        this.accountsLabel.TabIndex = 21;
        this.accountsLabel.Text = "계좌 목록";

        this.accountList.Location = new System.Drawing.Point(18, 322);
        this.accountList.Name = "accountList";
        this.accountList.Size = new System.Drawing.Size(596, 84);
        this.accountList.TabIndex = 22;
        this.accountList.View = System.Windows.Forms.View.Details;
        this.accountList.FullRowSelect = true;
        this.accountList.MultiSelect = false;
        this.accountList.Scrollable = true;
        this.accountList.UseCompatibleStateImageBehavior = false;

        this.resultsLabel.Location = new System.Drawing.Point(650, 570);
        this.resultsLabel.Name = "resultsLabel";
        this.resultsLabel.Size = new System.Drawing.Size(130, 22);
        this.resultsLabel.TabIndex = 23;
        this.resultsLabel.Text = "결과 메시지";

        this.resultLog.Location = new System.Drawing.Point(650, 594);
        this.resultLog.Name = "resultLog";
        this.resultLog.Size = new System.Drawing.Size(502, 72);
        this.resultLog.TabIndex = 24;
        this.resultLog.Multiline = true;
        this.resultLog.ReadOnly = true;
        this.resultLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.resultLog.TabStop = false;
        this.accountNumber.Text = "계좌번호";
        this.accountNumber.Width = 210;
        this.accountName.Text = "계좌명";
        this.accountName.Width = 360;
        this.accountList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.accountNumber, this.accountName });
        this.development.CheckedChanged += new System.EventHandler(this.ChangeServer);
        this.production.CheckedChanged += new System.EventHandler(this.ChangeServer);
        this.connectButton.Click += new System.EventHandler(this.ConnectClick);
        this.disconnectButton.Click += new System.EventHandler(this.DisconnectClick);
        this.loginButton.Click += new System.EventHandler(this.LoginClick);
        this.logoutButton.Click += new System.EventHandler(this.LogoutClick);
        this.sessionTimer.Tick += new System.EventHandler(this.SessionTimeout);

        this.queryTitle.Location = new System.Drawing.Point(650, 18);
        this.queryTitle.Name = "queryTitle";
        this.queryTitle.Size = new System.Drawing.Size(502, 22);
        this.queryTitle.TabIndex = 25;
        this.queryTitle.Text = "옵션전광판 (t3043)";

        this.queryButton.Location = new System.Drawing.Point(1033, 47);
        this.queryButton.Name = "queryButton";
        this.queryButton.Size = new System.Drawing.Size(119, 30);
        this.queryButton.TabIndex = 26;
        this.queryButton.Text = "처음 조회";
        this.queryButton.Enabled = false;

        this.rowCount.Location = new System.Drawing.Point(650, 352);
        this.rowCount.Name = "rowCount";
        this.rowCount.Size = new System.Drawing.Size(502, 22);
        this.rowCount.TabIndex = 27;
        this.rowCount.Text = "수신 레코드 수: 0";

        this.quoteList.Location = new System.Drawing.Point(650, 376);
        this.quoteList.Name = "quoteList";
        this.quoteList.Size = new System.Drawing.Size(248, 186);
        this.quoteList.TabIndex = 28;
        this.quoteList.View = System.Windows.Forms.View.Details;
        this.quoteList.FullRowSelect = true;
        this.quoteList.MultiSelect = false;
        this.quoteList.Scrollable = true;
        this.quoteList.UseCompatibleStateImageBehavior = false;










        this.fixedResult.Location = new System.Drawing.Point(650, 256);
        this.fixedResult.Name = "fixedResult";
        this.fixedResult.Size = new System.Drawing.Size(502, 88);
        this.fixedResult.Multiline = true;
        this.fixedResult.ReadOnly = true;
        this.fixedResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.fixedResult.TabStop = false;

        this.label_yyyymm.Location = new System.Drawing.Point(650, 87);
        this.label_yyyymm.Size = new System.Drawing.Size(142, 23);
        this.label_yyyymm.Text = "월물 YYYYMM";
        this.input_yyyymm.Location = new System.Drawing.Point(792, 84);
        this.input_yyyymm.Name = "input_yyyymm";
        this.input_yyyymm.Size = new System.Drawing.Size(108, 23);
        this.input_yyyymm.TabIndex = 30;
        this.input_yyyymm.MaxLength = 6;
        this.secondList.Location = new System.Drawing.Point(904, 376);
        this.secondList.Size = new System.Drawing.Size(248, 186);
        this.secondList.View = System.Windows.Forms.View.Details;
        this.secondList.FullRowSelect = true;
        this.quoteList_actprice.Text = "행사가";
        this.quoteList_actprice.Width = 125;
        this.quoteList_optcode.Text = "콜옵션코드";
        this.quoteList_optcode.Width = 125;
        this.quoteList_price.Text = "현재가";
        this.quoteList_price.Width = 125;
        this.quoteList_sign.Text = "전일대비구분";
        this.quoteList_sign.Width = 125;
        this.quoteList_change.Text = "전일대비";
        this.quoteList_change.Width = 125;
        this.quoteList_diff.Text = "등락율";
        this.quoteList_diff.Width = 125;
        this.quoteList_volume.Text = "거래량";
        this.quoteList_volume.Width = 125;
        this.quoteList_iv.Text = "IV";
        this.quoteList_iv.Width = 125;
        this.quoteList_mgjv.Text = "미결제약정";
        this.quoteList_mgjv.Width = 125;
        this.quoteList_mgjvupdn.Text = "미결제약정증감";
        this.quoteList_mgjvupdn.Width = 125;
        this.quoteList_offerho1.Text = "매도호가";
        this.quoteList_offerho1.Width = 125;
        this.quoteList_bidho1.Text = "매수호가";
        this.quoteList_bidho1.Width = 125;
        this.quoteList_cvolume.Text = "체결량";
        this.quoteList_cvolume.Width = 125;
        this.quoteList_delt.Text = "델타";
        this.quoteList_delt.Width = 125;
        this.quoteList_gama.Text = "감마";
        this.quoteList_gama.Width = 125;
        this.quoteList_vega.Text = "베가";
        this.quoteList_vega.Width = 125;
        this.quoteList_ceta.Text = "쎄타";
        this.quoteList_ceta.Width = 125;
        this.quoteList_rhox.Text = "로우";
        this.quoteList_rhox.Width = 125;
        this.quoteList_theoryprice.Text = "이론가";
        this.quoteList_theoryprice.Width = 125;
        this.quoteList_impv.Text = "내재가치";
        this.quoteList_impv.Width = 125;
        this.quoteList_timevl.Text = "시간가치";
        this.quoteList_timevl.Width = 125;
        this.quoteList_jvolume.Text = "잔고수량";
        this.quoteList_jvolume.Width = 125;
        this.quoteList_parpl.Text = "평가손익";
        this.quoteList_parpl.Width = 125;
        this.quoteList_jngo.Text = "청산가능수량";
        this.quoteList_jngo.Width = 125;
        this.quoteList_offerrem1.Text = "매도잔량";
        this.quoteList_offerrem1.Width = 125;
        this.quoteList_bidrem1.Text = "매수잔량";
        this.quoteList_bidrem1.Width = 125;
        this.quoteList_open.Text = "시가";
        this.quoteList_open.Width = 125;
        this.quoteList_high.Text = "고가";
        this.quoteList_high.Width = 125;
        this.quoteList_low.Text = "저가";
        this.quoteList_low.Width = 125;
        this.quoteList_atmgubun.Text = "ATM구분";
        this.quoteList_atmgubun.Width = 125;
        this.quoteList_jisuconv.Text = "지수환산";
        this.quoteList_jisuconv.Width = 125;
        this.quoteList_value.Text = "거래대금";
        this.quoteList_value.Width = 125;
        this.quoteList_yeprice.Text = "예상체결가";
        this.quoteList_yeprice.Width = 125;
        this.quoteList_yechange.Text = "예상전일비";
        this.quoteList_yechange.Width = 125;
        this.quoteList_yediff.Text = "예상등락율";
        this.quoteList_yediff.Width = 125;
        this.quoteList_yevolume.Text = "예상체결량";
        this.quoteList_yevolume.Width = 125;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.quoteList_actprice,
            this.quoteList_optcode,
            this.quoteList_price,
            this.quoteList_sign,
            this.quoteList_change,
            this.quoteList_diff,
            this.quoteList_volume,
            this.quoteList_iv,
            this.quoteList_mgjv,
            this.quoteList_mgjvupdn,
            this.quoteList_offerho1,
            this.quoteList_bidho1,
            this.quoteList_cvolume,
            this.quoteList_delt,
            this.quoteList_gama,
            this.quoteList_vega,
            this.quoteList_ceta,
            this.quoteList_rhox,
            this.quoteList_theoryprice,
            this.quoteList_impv,
            this.quoteList_timevl,
            this.quoteList_jvolume,
            this.quoteList_parpl,
            this.quoteList_jngo,
            this.quoteList_offerrem1,
            this.quoteList_bidrem1,
            this.quoteList_open,
            this.quoteList_high,
            this.quoteList_low,
            this.quoteList_atmgubun,
            this.quoteList_jisuconv,
            this.quoteList_value,
            this.quoteList_yeprice,
            this.quoteList_yechange,
            this.quoteList_yediff,
            this.quoteList_yevolume });
        this.secondList_actprice.Text = "행사가";
        this.secondList_actprice.Width = 125;
        this.secondList_optcode.Text = "풋옵션코드";
        this.secondList_optcode.Width = 125;
        this.secondList_price.Text = "현재가";
        this.secondList_price.Width = 125;
        this.secondList_sign.Text = "전일대비구분";
        this.secondList_sign.Width = 125;
        this.secondList_change.Text = "전일대비";
        this.secondList_change.Width = 125;
        this.secondList_diff.Text = "등락율";
        this.secondList_diff.Width = 125;
        this.secondList_volume.Text = "거래량";
        this.secondList_volume.Width = 125;
        this.secondList_iv.Text = "IV";
        this.secondList_iv.Width = 125;
        this.secondList_mgjv.Text = "미결제약정";
        this.secondList_mgjv.Width = 125;
        this.secondList_mgjvupdn.Text = "미결제약정증감";
        this.secondList_mgjvupdn.Width = 125;
        this.secondList_offerho1.Text = "매도호가";
        this.secondList_offerho1.Width = 125;
        this.secondList_bidho1.Text = "매수호가";
        this.secondList_bidho1.Width = 125;
        this.secondList_cvolume.Text = "체결량";
        this.secondList_cvolume.Width = 125;
        this.secondList_delt.Text = "델타";
        this.secondList_delt.Width = 125;
        this.secondList_gama.Text = "감마";
        this.secondList_gama.Width = 125;
        this.secondList_vega.Text = "베가";
        this.secondList_vega.Width = 125;
        this.secondList_ceta.Text = "쎄타";
        this.secondList_ceta.Width = 125;
        this.secondList_rhox.Text = "로우";
        this.secondList_rhox.Width = 125;
        this.secondList_theoryprice.Text = "이론가";
        this.secondList_theoryprice.Width = 125;
        this.secondList_impv.Text = "내재가치";
        this.secondList_impv.Width = 125;
        this.secondList_timevl.Text = "시간가치";
        this.secondList_timevl.Width = 125;
        this.secondList_jvolume.Text = "잔고수량";
        this.secondList_jvolume.Width = 125;
        this.secondList_parpl.Text = "평가손익";
        this.secondList_parpl.Width = 125;
        this.secondList_jngo.Text = "청산가능수량";
        this.secondList_jngo.Width = 125;
        this.secondList_offerrem1.Text = "매도잔량";
        this.secondList_offerrem1.Width = 125;
        this.secondList_bidrem1.Text = "매수잔량";
        this.secondList_bidrem1.Width = 125;
        this.secondList_open.Text = "시가";
        this.secondList_open.Width = 125;
        this.secondList_high.Text = "고가";
        this.secondList_high.Width = 125;
        this.secondList_low.Text = "저가";
        this.secondList_low.Width = 125;
        this.secondList_atmgubun.Text = "ATM구분";
        this.secondList_atmgubun.Width = 125;
        this.secondList_jisuconv.Text = "지수환산";
        this.secondList_jisuconv.Width = 125;
        this.secondList_value.Text = "거래대금";
        this.secondList_value.Width = 125;
        this.secondList_yeprice.Text = "예상체결가";
        this.secondList_yeprice.Width = 125;
        this.secondList_yechange.Text = "예상전일비";
        this.secondList_yechange.Width = 125;
        this.secondList_yediff.Text = "예상등락율";
        this.secondList_yediff.Width = 125;
        this.secondList_yevolume.Text = "예상체결량";
        this.secondList_yevolume.Width = 125;
        this.secondList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.secondList_actprice,
            this.secondList_optcode,
            this.secondList_price,
            this.secondList_sign,
            this.secondList_change,
            this.secondList_diff,
            this.secondList_volume,
            this.secondList_iv,
            this.secondList_mgjv,
            this.secondList_mgjvupdn,
            this.secondList_offerho1,
            this.secondList_bidho1,
            this.secondList_cvolume,
            this.secondList_delt,
            this.secondList_gama,
            this.secondList_vega,
            this.secondList_ceta,
            this.secondList_rhox,
            this.secondList_theoryprice,
            this.secondList_impv,
            this.secondList_timevl,
            this.secondList_jvolume,
            this.secondList_parpl,
            this.secondList_jngo,
            this.secondList_offerrem1,
            this.secondList_bidrem1,
            this.secondList_open,
            this.secondList_high,
            this.secondList_low,
            this.secondList_atmgubun,
            this.secondList_jisuconv,
            this.secondList_value,
            this.secondList_yeprice,
            this.secondList_yechange,
            this.secondList_yediff,
            this.secondList_yevolume });
        this.queryButton.Click += new System.EventHandler(this.QueryClick);
        this.queryTimer.Interval = 30000;
        this.queryTimer.Tick += new System.EventHandler(this.QueryTimeout);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoScroll = true;
        this.ClientSize = new System.Drawing.Size(1170, 682);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.serverLabel, this.development, this.production, this.hostLabel,
            this.host, this.portLabel, this.port, this.connectButton,
            this.disconnectButton, this.idLabel, this.loginId, this.passwordLabel,
            this.password, this.certificateLabel, this.certificate, this.loginButton,
            this.logoutButton, this.connectionLabel, this.connectionStatus, this.loginLabel,
            this.loginStatus, this.accountsLabel, this.accountList, this.resultsLabel,
            this.resultLog,
            this.fixedResult,
            this.label_yyyymm, this.input_yyyymm,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.secondList,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 옵션전광판 (t3043)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
