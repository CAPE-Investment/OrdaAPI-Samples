partial class MainForm
{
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
    private System.Windows.Forms.Label label_focode;
    private System.Windows.Forms.TextBox input_focode;
    private System.Windows.Forms.ColumnHeader quoteList_hname;
    private System.Windows.Forms.ColumnHeader quoteList_price;
    private System.Windows.Forms.ColumnHeader quoteList_sign;
    private System.Windows.Forms.ColumnHeader quoteList_change;
    private System.Windows.Forms.ColumnHeader quoteList_jnilclose;
    private System.Windows.Forms.ColumnHeader quoteList_diff;
    private System.Windows.Forms.ColumnHeader quoteList_volume;
    private System.Windows.Forms.ColumnHeader quoteList_value;
    private System.Windows.Forms.ColumnHeader quoteList_mgjv;
    private System.Windows.Forms.ColumnHeader quoteList_mgjvdiff;
    private System.Windows.Forms.ColumnHeader quoteList_open;
    private System.Windows.Forms.ColumnHeader quoteList_high;
    private System.Windows.Forms.ColumnHeader quoteList_low;
    private System.Windows.Forms.ColumnHeader quoteList_high52w;
    private System.Windows.Forms.ColumnHeader quoteList_low52w;
    private System.Windows.Forms.ColumnHeader quoteList_basis;
    private System.Windows.Forms.ColumnHeader quoteList_recprice;
    private System.Windows.Forms.ColumnHeader quoteList_theoryprice;
    private System.Windows.Forms.ColumnHeader quoteList_glyl;
    private System.Windows.Forms.ColumnHeader quoteList_lastmonth;
    private System.Windows.Forms.ColumnHeader quoteList_jandatecnt;
    private System.Windows.Forms.ColumnHeader quoteList_pricejisu;
    private System.Windows.Forms.ColumnHeader quoteList_jisusign;
    private System.Windows.Forms.ColumnHeader quoteList_jisuchange;
    private System.Windows.Forms.ColumnHeader quoteList_jisudiff;
    private System.Windows.Forms.ColumnHeader quoteList_kospijisu;
    private System.Windows.Forms.ColumnHeader quoteList_kospisign;
    private System.Windows.Forms.ColumnHeader quoteList_kospichange;
    private System.Windows.Forms.ColumnHeader quoteList_kospidiff;
    private System.Windows.Forms.ColumnHeader quoteList_listhprice;
    private System.Windows.Forms.ColumnHeader quoteList_listlprice;
    private System.Windows.Forms.ColumnHeader quoteList_delt;
    private System.Windows.Forms.ColumnHeader quoteList_gama;
    private System.Windows.Forms.ColumnHeader quoteList_ceta;
    private System.Windows.Forms.ColumnHeader quoteList_vega;
    private System.Windows.Forms.ColumnHeader quoteList_rhox;
    private System.Windows.Forms.ColumnHeader quoteList_gmprice;
    private System.Windows.Forms.ColumnHeader quoteList_gmsign;
    private System.Windows.Forms.ColumnHeader quoteList_gmchange;
    private System.Windows.Forms.ColumnHeader quoteList_gmdiff;
    private System.Windows.Forms.ColumnHeader quoteList_theorypriceg;
    private System.Windows.Forms.ColumnHeader quoteList_histimpv;
    private System.Windows.Forms.ColumnHeader quoteList_impv;
    private System.Windows.Forms.ColumnHeader quoteList_sbasis;
    private System.Windows.Forms.ColumnHeader quoteList_ibasis;
    private System.Windows.Forms.ColumnHeader quoteList_gmfutcode;
    private System.Windows.Forms.ColumnHeader quoteList_actprice;
    private System.Windows.Forms.ColumnHeader quoteList_realupdnyn;
    private System.Windows.Forms.ColumnHeader quoteList_realuplmtprice;
    private System.Windows.Forms.ColumnHeader quoteList_realdnlmtprice;
    private System.Windows.Forms.ColumnHeader quoteList_uplmtpricestep;
    private System.Windows.Forms.ColumnHeader quoteList_uplmtprice1;
    private System.Windows.Forms.ColumnHeader quoteList_uplmtprice2;
    private System.Windows.Forms.ColumnHeader quoteList_uplmtprice3;
    private System.Windows.Forms.ColumnHeader quoteList_dnlmtpricestep;
    private System.Windows.Forms.ColumnHeader quoteList_dnlmtprice1;
    private System.Windows.Forms.ColumnHeader quoteList_dnlmtprice2;
    private System.Windows.Forms.ColumnHeader quoteList_dnlmtprice3;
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
        this.label_focode = new System.Windows.Forms.Label();
        this.input_focode = new System.Windows.Forms.TextBox();
        this.quoteList_hname = new System.Windows.Forms.ColumnHeader();
        this.quoteList_price = new System.Windows.Forms.ColumnHeader();
        this.quoteList_sign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_change = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jnilclose = new System.Windows.Forms.ColumnHeader();
        this.quoteList_diff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_volume = new System.Windows.Forms.ColumnHeader();
        this.quoteList_value = new System.Windows.Forms.ColumnHeader();
        this.quoteList_mgjv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_mgjvdiff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_open = new System.Windows.Forms.ColumnHeader();
        this.quoteList_high = new System.Windows.Forms.ColumnHeader();
        this.quoteList_low = new System.Windows.Forms.ColumnHeader();
        this.quoteList_high52w = new System.Windows.Forms.ColumnHeader();
        this.quoteList_low52w = new System.Windows.Forms.ColumnHeader();
        this.quoteList_basis = new System.Windows.Forms.ColumnHeader();
        this.quoteList_recprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_theoryprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_glyl = new System.Windows.Forms.ColumnHeader();
        this.quoteList_lastmonth = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jandatecnt = new System.Windows.Forms.ColumnHeader();
        this.quoteList_pricejisu = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jisusign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jisuchange = new System.Windows.Forms.ColumnHeader();
        this.quoteList_jisudiff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_kospijisu = new System.Windows.Forms.ColumnHeader();
        this.quoteList_kospisign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_kospichange = new System.Windows.Forms.ColumnHeader();
        this.quoteList_kospidiff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_listhprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_listlprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_delt = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gama = new System.Windows.Forms.ColumnHeader();
        this.quoteList_ceta = new System.Windows.Forms.ColumnHeader();
        this.quoteList_vega = new System.Windows.Forms.ColumnHeader();
        this.quoteList_rhox = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gmprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gmsign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gmchange = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gmdiff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_theorypriceg = new System.Windows.Forms.ColumnHeader();
        this.quoteList_histimpv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_impv = new System.Windows.Forms.ColumnHeader();
        this.quoteList_sbasis = new System.Windows.Forms.ColumnHeader();
        this.quoteList_ibasis = new System.Windows.Forms.ColumnHeader();
        this.quoteList_gmfutcode = new System.Windows.Forms.ColumnHeader();
        this.quoteList_actprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_realupdnyn = new System.Windows.Forms.ColumnHeader();
        this.quoteList_realuplmtprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_realdnlmtprice = new System.Windows.Forms.ColumnHeader();
        this.quoteList_uplmtpricestep = new System.Windows.Forms.ColumnHeader();
        this.quoteList_uplmtprice1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_uplmtprice2 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_uplmtprice3 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_dnlmtpricestep = new System.Windows.Forms.ColumnHeader();
        this.quoteList_dnlmtprice1 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_dnlmtprice2 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_dnlmtprice3 = new System.Windows.Forms.ColumnHeader();
        this.queryTitle = new System.Windows.Forms.Label();
        this.queryButton = new System.Windows.Forms.Button();
        this.rowCount = new System.Windows.Forms.Label();
        this.quoteList = new System.Windows.Forms.ListView();
        this.queryTimer = new System.Windows.Forms.Timer(this.components);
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
        this.queryTitle.Text = "선물/옵션 현재가 (t3001)";

        this.queryButton.Location = new System.Drawing.Point(1033, 47);
        this.queryButton.Name = "queryButton";
        this.queryButton.Size = new System.Drawing.Size(119, 30);
        this.queryButton.TabIndex = 26;
        this.queryButton.Text = "처음 조회";
        this.queryButton.Enabled = false;

        this.rowCount.Location = new System.Drawing.Point(650, 256);
        this.rowCount.Name = "rowCount";
        this.rowCount.Size = new System.Drawing.Size(502, 22);
        this.rowCount.TabIndex = 27;
        this.rowCount.Text = "수신 레코드 수: 0";

        this.quoteList.Location = new System.Drawing.Point(650, 280);
        this.quoteList.Name = "quoteList";
        this.quoteList.Size = new System.Drawing.Size(502, 282);
        this.quoteList.TabIndex = 28;
        this.quoteList.View = System.Windows.Forms.View.Details;
        this.quoteList.FullRowSelect = true;
        this.quoteList.MultiSelect = false;
        this.quoteList.Scrollable = true;
        this.quoteList.UseCompatibleStateImageBehavior = false;











        this.label_focode.Location = new System.Drawing.Point(650, 87);
        this.label_focode.Size = new System.Drawing.Size(142, 23);
        this.label_focode.Text = "선물·옵션 단축코드";
        this.input_focode.Location = new System.Drawing.Point(792, 84);
        this.input_focode.Name = "input_focode";
        this.input_focode.Size = new System.Drawing.Size(108, 23);
        this.input_focode.TabIndex = 30;
        this.input_focode.MaxLength = 8;
        this.quoteList_hname.Text = "한글명";
        this.quoteList_hname.Width = 125;
        this.quoteList_price.Text = "현재가";
        this.quoteList_price.Width = 125;
        this.quoteList_sign.Text = "전일대비구분";
        this.quoteList_sign.Width = 125;
        this.quoteList_change.Text = "전일대비";
        this.quoteList_change.Width = 125;
        this.quoteList_jnilclose.Text = "전일종가";
        this.quoteList_jnilclose.Width = 125;
        this.quoteList_diff.Text = "등락율";
        this.quoteList_diff.Width = 125;
        this.quoteList_volume.Text = "거래량";
        this.quoteList_volume.Width = 125;
        this.quoteList_value.Text = "거래대금";
        this.quoteList_value.Width = 125;
        this.quoteList_mgjv.Text = "미결제량";
        this.quoteList_mgjv.Width = 125;
        this.quoteList_mgjvdiff.Text = "미결제증감";
        this.quoteList_mgjvdiff.Width = 125;
        this.quoteList_open.Text = "시가";
        this.quoteList_open.Width = 125;
        this.quoteList_high.Text = "고가";
        this.quoteList_high.Width = 125;
        this.quoteList_low.Text = "저가";
        this.quoteList_low.Width = 125;
        this.quoteList_high52w.Text = "52최고가";
        this.quoteList_high52w.Width = 125;
        this.quoteList_low52w.Text = "52최저가";
        this.quoteList_low52w.Width = 125;
        this.quoteList_basis.Text = "베이시스";
        this.quoteList_basis.Width = 125;
        this.quoteList_recprice.Text = "기준가";
        this.quoteList_recprice.Width = 125;
        this.quoteList_theoryprice.Text = "이론가";
        this.quoteList_theoryprice.Width = 125;
        this.quoteList_glyl.Text = "괴리율";
        this.quoteList_glyl.Width = 125;
        this.quoteList_lastmonth.Text = "만기일";
        this.quoteList_lastmonth.Width = 125;
        this.quoteList_jandatecnt.Text = "잔여일";
        this.quoteList_jandatecnt.Width = 125;
        this.quoteList_pricejisu.Text = "종합지수";
        this.quoteList_pricejisu.Width = 125;
        this.quoteList_jisusign.Text = "종합지수전일대비구분";
        this.quoteList_jisusign.Width = 125;
        this.quoteList_jisuchange.Text = "종합지수전일대비";
        this.quoteList_jisuchange.Width = 125;
        this.quoteList_jisudiff.Text = "종합지수등락율";
        this.quoteList_jisudiff.Width = 125;
        this.quoteList_kospijisu.Text = "KOSPI200지수";
        this.quoteList_kospijisu.Width = 125;
        this.quoteList_kospisign.Text = "KOSPI200전일대비구분";
        this.quoteList_kospisign.Width = 125;
        this.quoteList_kospichange.Text = "KOSPI200전일대비";
        this.quoteList_kospichange.Width = 125;
        this.quoteList_kospidiff.Text = "KOSPI200등락율";
        this.quoteList_kospidiff.Width = 125;
        this.quoteList_listhprice.Text = "상장최고가";
        this.quoteList_listhprice.Width = 125;
        this.quoteList_listlprice.Text = "상장최저가";
        this.quoteList_listlprice.Width = 125;
        this.quoteList_delt.Text = "델타";
        this.quoteList_delt.Width = 125;
        this.quoteList_gama.Text = "감마";
        this.quoteList_gama.Width = 125;
        this.quoteList_ceta.Text = "세타";
        this.quoteList_ceta.Width = 125;
        this.quoteList_vega.Text = "베가";
        this.quoteList_vega.Width = 125;
        this.quoteList_rhox.Text = "로우";
        this.quoteList_rhox.Width = 125;
        this.quoteList_gmprice.Text = "근월물현재가";
        this.quoteList_gmprice.Width = 125;
        this.quoteList_gmsign.Text = "근월물전일대비구분";
        this.quoteList_gmsign.Width = 125;
        this.quoteList_gmchange.Text = "근월물전일대비";
        this.quoteList_gmchange.Width = 125;
        this.quoteList_gmdiff.Text = "근월물등락율";
        this.quoteList_gmdiff.Width = 125;
        this.quoteList_theorypriceg.Text = "이론가";
        this.quoteList_theorypriceg.Width = 125;
        this.quoteList_histimpv.Text = "역사적변동성";
        this.quoteList_histimpv.Width = 125;
        this.quoteList_impv.Text = "내재변동성";
        this.quoteList_impv.Width = 125;
        this.quoteList_sbasis.Text = "시장BASIS";
        this.quoteList_sbasis.Width = 125;
        this.quoteList_ibasis.Text = "이론BASIS";
        this.quoteList_ibasis.Width = 125;
        this.quoteList_gmfutcode.Text = "근월물종목코드";
        this.quoteList_gmfutcode.Width = 125;
        this.quoteList_actprice.Text = "행사가";
        this.quoteList_actprice.Width = 125;
        this.quoteList_realupdnyn.Text = "실시간상/하한가적용여부";
        this.quoteList_realupdnyn.Width = 125;
        this.quoteList_realuplmtprice.Text = "실시간상한가";
        this.quoteList_realuplmtprice.Width = 125;
        this.quoteList_realdnlmtprice.Text = "실시간하한가";
        this.quoteList_realdnlmtprice.Width = 125;
        this.quoteList_uplmtpricestep.Text = "상한가적용단계";
        this.quoteList_uplmtpricestep.Width = 125;
        this.quoteList_uplmtprice1.Text = "상한가1";
        this.quoteList_uplmtprice1.Width = 125;
        this.quoteList_uplmtprice2.Text = "상한가2";
        this.quoteList_uplmtprice2.Width = 125;
        this.quoteList_uplmtprice3.Text = "상한가3";
        this.quoteList_uplmtprice3.Width = 125;
        this.quoteList_dnlmtpricestep.Text = "하한가적용단계";
        this.quoteList_dnlmtpricestep.Width = 125;
        this.quoteList_dnlmtprice1.Text = "하한가1";
        this.quoteList_dnlmtprice1.Width = 125;
        this.quoteList_dnlmtprice2.Text = "하한가2";
        this.quoteList_dnlmtprice2.Width = 125;
        this.quoteList_dnlmtprice3.Text = "하한가3";
        this.quoteList_dnlmtprice3.Width = 125;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.quoteList_hname,
            this.quoteList_price,
            this.quoteList_sign,
            this.quoteList_change,
            this.quoteList_jnilclose,
            this.quoteList_diff,
            this.quoteList_volume,
            this.quoteList_value,
            this.quoteList_mgjv,
            this.quoteList_mgjvdiff,
            this.quoteList_open,
            this.quoteList_high,
            this.quoteList_low,
            this.quoteList_high52w,
            this.quoteList_low52w,
            this.quoteList_basis,
            this.quoteList_recprice,
            this.quoteList_theoryprice,
            this.quoteList_glyl,
            this.quoteList_lastmonth,
            this.quoteList_jandatecnt,
            this.quoteList_pricejisu,
            this.quoteList_jisusign,
            this.quoteList_jisuchange,
            this.quoteList_jisudiff,
            this.quoteList_kospijisu,
            this.quoteList_kospisign,
            this.quoteList_kospichange,
            this.quoteList_kospidiff,
            this.quoteList_listhprice,
            this.quoteList_listlprice,
            this.quoteList_delt,
            this.quoteList_gama,
            this.quoteList_ceta,
            this.quoteList_vega,
            this.quoteList_rhox,
            this.quoteList_gmprice,
            this.quoteList_gmsign,
            this.quoteList_gmchange,
            this.quoteList_gmdiff,
            this.quoteList_theorypriceg,
            this.quoteList_histimpv,
            this.quoteList_impv,
            this.quoteList_sbasis,
            this.quoteList_ibasis,
            this.quoteList_gmfutcode,
            this.quoteList_actprice,
            this.quoteList_realupdnyn,
            this.quoteList_realuplmtprice,
            this.quoteList_realdnlmtprice,
            this.quoteList_uplmtpricestep,
            this.quoteList_uplmtprice1,
            this.quoteList_uplmtprice2,
            this.quoteList_uplmtprice3,
            this.quoteList_dnlmtpricestep,
            this.quoteList_dnlmtprice1,
            this.quoteList_dnlmtprice2,
            this.quoteList_dnlmtprice3 });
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
            this.label_focode, this.input_focode,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 선물/옵션 현재가 (t3001)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
