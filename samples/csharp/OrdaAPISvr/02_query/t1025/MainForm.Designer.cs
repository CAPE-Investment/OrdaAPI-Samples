partial class MainForm
{
    private System.Windows.Forms.Label label_shcode;
    private System.Windows.Forms.TextBox input_shcode;
    private System.Windows.Forms.Label label_dwmcode;
    private System.Windows.Forms.ComboBox input_dwmcode;
    private System.Windows.Forms.Label label_date;
    private System.Windows.Forms.TextBox input_date;
    private System.Windows.Forms.Label label_cnt;
    private System.Windows.Forms.TextBox input_cnt;
    private System.Windows.Forms.Label label_exchange;
    private System.Windows.Forms.ComboBox input_exchange;
    private System.Windows.Forms.TextBox fixedResult;
    private System.Windows.Forms.ColumnHeader rowNumber;
    private System.Windows.Forms.ColumnHeader column_date;
    private System.Windows.Forms.ColumnHeader column_open;
    private System.Windows.Forms.ColumnHeader column_high;
    private System.Windows.Forms.ColumnHeader column_low;
    private System.Windows.Forms.ColumnHeader column_close;
    private System.Windows.Forms.ColumnHeader column_sign;
    private System.Windows.Forms.ColumnHeader column_change;
    private System.Windows.Forms.ColumnHeader column_diff;
    private System.Windows.Forms.ColumnHeader column_volume;
    private System.Windows.Forms.ColumnHeader column_diff_vol;
    private System.Windows.Forms.ColumnHeader column_chdegree;
    private System.Windows.Forms.ColumnHeader column_sojinrate;
    private System.Windows.Forms.ColumnHeader column_changerate;
    private System.Windows.Forms.ColumnHeader column_fpvolume;
    private System.Windows.Forms.ColumnHeader column_covolume;
    private System.Windows.Forms.ColumnHeader column_shcode;
    private System.Windows.Forms.ColumnHeader column_value;
    private System.Windows.Forms.ColumnHeader column_ppvolume;
    private System.Windows.Forms.ColumnHeader column_o_sign;
    private System.Windows.Forms.ColumnHeader column_o_change;
    private System.Windows.Forms.ColumnHeader column_o_diff;
    private System.Windows.Forms.ColumnHeader column_h_sign;
    private System.Windows.Forms.ColumnHeader column_h_change;
    private System.Windows.Forms.ColumnHeader column_h_diff;
    private System.Windows.Forms.ColumnHeader column_l_sign;
    private System.Windows.Forms.ColumnHeader column_l_change;
    private System.Windows.Forms.ColumnHeader column_l_diff;
    private System.Windows.Forms.ColumnHeader column_after_close;
    private System.Windows.Forms.ColumnHeader column_after_sign;
    private System.Windows.Forms.ColumnHeader column_after_change;
    private System.Windows.Forms.ColumnHeader column_after_diff;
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
        this.queryTitle = new System.Windows.Forms.Label();
        this.queryButton = new System.Windows.Forms.Button();
        this.rowCount = new System.Windows.Forms.Label();
        this.quoteList = new System.Windows.Forms.ListView();
        this.queryTimer = new System.Windows.Forms.Timer(this.components);
        this.label_shcode = new System.Windows.Forms.Label();
        this.input_shcode = new System.Windows.Forms.TextBox();
        this.label_dwmcode = new System.Windows.Forms.Label();
        this.input_dwmcode = new System.Windows.Forms.ComboBox();
        this.label_date = new System.Windows.Forms.Label();
        this.input_date = new System.Windows.Forms.TextBox();
        this.label_cnt = new System.Windows.Forms.Label();
        this.input_cnt = new System.Windows.Forms.TextBox();
        this.label_exchange = new System.Windows.Forms.Label();
        this.input_exchange = new System.Windows.Forms.ComboBox();
        this.fixedResult = new System.Windows.Forms.TextBox();
        this.rowNumber = new System.Windows.Forms.ColumnHeader();
        this.column_date = new System.Windows.Forms.ColumnHeader();
        this.column_open = new System.Windows.Forms.ColumnHeader();
        this.column_high = new System.Windows.Forms.ColumnHeader();
        this.column_low = new System.Windows.Forms.ColumnHeader();
        this.column_close = new System.Windows.Forms.ColumnHeader();
        this.column_sign = new System.Windows.Forms.ColumnHeader();
        this.column_change = new System.Windows.Forms.ColumnHeader();
        this.column_diff = new System.Windows.Forms.ColumnHeader();
        this.column_volume = new System.Windows.Forms.ColumnHeader();
        this.column_diff_vol = new System.Windows.Forms.ColumnHeader();
        this.column_chdegree = new System.Windows.Forms.ColumnHeader();
        this.column_sojinrate = new System.Windows.Forms.ColumnHeader();
        this.column_changerate = new System.Windows.Forms.ColumnHeader();
        this.column_fpvolume = new System.Windows.Forms.ColumnHeader();
        this.column_covolume = new System.Windows.Forms.ColumnHeader();
        this.column_shcode = new System.Windows.Forms.ColumnHeader();
        this.column_value = new System.Windows.Forms.ColumnHeader();
        this.column_ppvolume = new System.Windows.Forms.ColumnHeader();
        this.column_o_sign = new System.Windows.Forms.ColumnHeader();
        this.column_o_change = new System.Windows.Forms.ColumnHeader();
        this.column_o_diff = new System.Windows.Forms.ColumnHeader();
        this.column_h_sign = new System.Windows.Forms.ColumnHeader();
        this.column_h_change = new System.Windows.Forms.ColumnHeader();
        this.column_h_diff = new System.Windows.Forms.ColumnHeader();
        this.column_l_sign = new System.Windows.Forms.ColumnHeader();
        this.column_l_change = new System.Windows.Forms.ColumnHeader();
        this.column_l_diff = new System.Windows.Forms.ColumnHeader();
        this.column_after_close = new System.Windows.Forms.ColumnHeader();
        this.column_after_sign = new System.Windows.Forms.ColumnHeader();
        this.column_after_change = new System.Windows.Forms.ColumnHeader();
        this.column_after_diff = new System.Windows.Forms.ColumnHeader();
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

        this.resultsLabel.Location = new System.Drawing.Point(650, 517);
        this.resultsLabel.Name = "resultsLabel";
        this.resultsLabel.Size = new System.Drawing.Size(130, 22);
        this.resultsLabel.TabIndex = 23;
        this.resultsLabel.Text = "결과 메시지";

        this.resultLog.Location = new System.Drawing.Point(650, 541);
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
        this.queryTitle.Text = "기간별주가(t1025)";

        this.queryButton.Location = new System.Drawing.Point(1033, 47);
        this.queryButton.Name = "queryButton";
        this.queryButton.Size = new System.Drawing.Size(119, 30);
        this.queryButton.TabIndex = 26;
        this.queryButton.Text = "처음 조회";
        this.queryButton.Enabled = false;

        this.rowCount.Location = new System.Drawing.Point(650, 264);
        this.rowCount.Name = "rowCount";
        this.rowCount.Size = new System.Drawing.Size(502, 22);
        this.rowCount.TabIndex = 27;
        this.rowCount.Text = "수신 레코드 수: 0";

        this.quoteList.Location = new System.Drawing.Point(650, 288);
        this.quoteList.Name = "quoteList";
        this.quoteList.Size = new System.Drawing.Size(502, 221);
        this.quoteList.TabIndex = 28;
        this.quoteList.View = System.Windows.Forms.View.Details;
        this.quoteList.FullRowSelect = true;
        this.quoteList.MultiSelect = false;
        this.quoteList.Scrollable = true;
        this.quoteList.UseCompatibleStateImageBehavior = false;


        this.label_shcode.Location = new System.Drawing.Point(650, 51);
        this.label_shcode.Name = "label_shcode";
        this.label_shcode.Size = new System.Drawing.Size(180, 22);
        this.label_shcode.Text = "단축코드 (shcode)";
        this.input_shcode.Location = new System.Drawing.Point(835, 48);
        this.input_shcode.Name = "input_shcode";
        this.input_shcode.Size = new System.Drawing.Size(190, 23);
        this.input_shcode.TabIndex = 30;
        this.input_shcode.MaxLength = 6;

        this.label_dwmcode.Location = new System.Drawing.Point(650, 80);
        this.label_dwmcode.Name = "label_dwmcode";
        this.label_dwmcode.Size = new System.Drawing.Size(180, 22);
        this.label_dwmcode.Text = "일주월구분 (dwmcode)";
        this.input_dwmcode.Location = new System.Drawing.Point(835, 77);
        this.input_dwmcode.Name = "input_dwmcode";
        this.input_dwmcode.Size = new System.Drawing.Size(190, 23);
        this.input_dwmcode.TabIndex = 31;
        this.input_dwmcode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_dwmcode.Items.AddRange(new object[] { "1 일", "2 주", "3 월" });
        this.input_dwmcode.SelectedIndex = 0;

        this.label_date.Location = new System.Drawing.Point(650, 109);
        this.label_date.Name = "label_date";
        this.label_date.Size = new System.Drawing.Size(180, 22);
        this.label_date.Text = "날짜 (date)";
        this.input_date.Location = new System.Drawing.Point(835, 106);
        this.input_date.Name = "input_date";
        this.input_date.Size = new System.Drawing.Size(190, 23);
        this.input_date.TabIndex = 32;
        this.input_date.MaxLength = 8;
        this.input_date.Text = "        ";

        this.label_cnt.Location = new System.Drawing.Point(650, 138);
        this.label_cnt.Name = "label_cnt";
        this.label_cnt.Size = new System.Drawing.Size(180, 22);
        this.label_cnt.Text = "건수 (cnt)";
        this.input_cnt.Location = new System.Drawing.Point(835, 135);
        this.input_cnt.Name = "input_cnt";
        this.input_cnt.Size = new System.Drawing.Size(190, 23);
        this.input_cnt.TabIndex = 33;
        this.input_cnt.MaxLength = 4;
        this.input_cnt.Text = "0020";

        this.label_exchange.Location = new System.Drawing.Point(650, 167);
        this.label_exchange.Name = "label_exchange";
        this.label_exchange.Size = new System.Drawing.Size(180, 22);
        this.label_exchange.Text = "거래소구분 (exchange)";
        this.input_exchange.Location = new System.Drawing.Point(835, 164);
        this.input_exchange.Name = "input_exchange";
        this.input_exchange.Size = new System.Drawing.Size(190, 23);
        this.input_exchange.TabIndex = 34;
        this.input_exchange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_exchange.Items.AddRange(new object[] { "1 KRX", "2 NXT", "3 통합" });
        this.input_exchange.SelectedIndex = 2;

        this.fixedResult.Location = new System.Drawing.Point(650, 198);
        this.fixedResult.Name = "fixedResult";
        this.fixedResult.Size = new System.Drawing.Size(502, 58);
        this.fixedResult.Multiline = true;
        this.fixedResult.ReadOnly = true;
        this.fixedResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.fixedResult.TabStop = false;

        this.rowNumber.Text = "번호";
        this.rowNumber.Width = 55;
        this.column_date.Text = "날짜 (date)";
        this.column_date.Width = 125;
        this.column_open.Text = "시가 (open)";
        this.column_open.Width = 125;
        this.column_high.Text = "고가 (high)";
        this.column_high.Width = 125;
        this.column_low.Text = "저가 (low)";
        this.column_low.Width = 125;
        this.column_close.Text = "종가 (close)";
        this.column_close.Width = 125;
        this.column_sign.Text = "전일대비구분 (sign)";
        this.column_sign.Width = 142;
        this.column_change.Text = "전일대비 (change)";
        this.column_change.Width = 132;
        this.column_diff.Text = "등락율 (diff)";
        this.column_diff.Width = 125;
        this.column_volume.Text = "누적거래량 (volume)";
        this.column_volume.Width = 145;
        this.column_diff_vol.Text = "거래증가율 (diff_vol)";
        this.column_diff_vol.Width = 161;
        this.column_chdegree.Text = "체결강도 (chdegree)";
        this.column_chdegree.Width = 148;
        this.column_sojinrate.Text = "소진율 (sojinrate)";
        this.column_sojinrate.Width = 143;
        this.column_changerate.Text = "회전율 (changerate)";
        this.column_changerate.Width = 151;
        this.column_fpvolume.Text = "외인순매수 (fpvolume)";
        this.column_fpvolume.Width = 161;
        this.column_covolume.Text = "기관순매수 (covolume)";
        this.column_covolume.Width = 161;
        this.column_shcode.Text = "종목코드 (shcode)";
        this.column_shcode.Width = 132;
        this.column_value.Text = "누적거래대금 (value)";
        this.column_value.Width = 150;
        this.column_ppvolume.Text = "개인순매수 (ppvolume)";
        this.column_ppvolume.Width = 161;
        this.column_o_sign.Text = "시가대비구분 (o_sign)";
        this.column_o_sign.Width = 158;
        this.column_o_change.Text = "시가대비 (o_change)";
        this.column_o_change.Width = 148;
        this.column_o_diff.Text = "시가기준등락율 (o_diff)";
        this.column_o_diff.Width = 171;
        this.column_h_sign.Text = "고가대비구분 (h_sign)";
        this.column_h_sign.Width = 158;
        this.column_h_change.Text = "고가대비 (h_change)";
        this.column_h_change.Width = 148;
        this.column_h_diff.Text = "고가기준등락율 (h_diff)";
        this.column_h_diff.Width = 171;
        this.column_l_sign.Text = "저가대비구분 (l_sign)";
        this.column_l_sign.Width = 158;
        this.column_l_change.Text = "저가대비 (l_change)";
        this.column_l_change.Width = 148;
        this.column_l_diff.Text = "저가기준등락율 (l_diff)";
        this.column_l_diff.Width = 171;
        this.column_after_close.Text = "애프터종가 (after_close)";
        this.column_after_close.Width = 185;
        this.column_after_sign.Text = "애프터전일대비구분 (after_sign)";
        this.column_after_sign.Width = 229;
        this.column_after_change.Text = "애프터전일대비 (after_change)";
        this.column_after_change.Width = 219;
        this.column_after_diff.Text = "애프터등락율 (after_diff)";
        this.column_after_diff.Width = 190;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.rowNumber,
            this.column_date,
            this.column_open,
            this.column_high,
            this.column_low,
            this.column_close,
            this.column_sign,
            this.column_change,
            this.column_diff,
            this.column_volume,
            this.column_diff_vol,
            this.column_chdegree,
            this.column_sojinrate,
            this.column_changerate,
            this.column_fpvolume,
            this.column_covolume,
            this.column_shcode,
            this.column_value,
            this.column_ppvolume,
            this.column_o_sign,
            this.column_o_change,
            this.column_o_diff,
            this.column_h_sign,
            this.column_h_change,
            this.column_h_diff,
            this.column_l_sign,
            this.column_l_change,
            this.column_l_diff,
            this.column_after_close,
            this.column_after_sign,
            this.column_after_change,
            this.column_after_diff
        });
        this.queryButton.Click += new System.EventHandler(this.QueryClick);
        this.queryTimer.Interval = 30000;
        this.queryTimer.Tick += new System.EventHandler(this.QueryTimeout);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoScroll = true;
        this.ClientSize = new System.Drawing.Size(1170, 629);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.serverLabel, this.development, this.production, this.hostLabel,
            this.host, this.portLabel, this.port, this.connectButton,
            this.disconnectButton, this.idLabel, this.loginId, this.passwordLabel,
            this.password, this.certificateLabel, this.certificate, this.loginButton,
            this.logoutButton, this.connectionLabel, this.connectionStatus, this.loginLabel,
            this.loginStatus, this.accountsLabel, this.accountList, this.resultsLabel,
            this.resultLog,
            this.label_shcode,
            this.input_shcode,
            this.label_dwmcode,
            this.input_dwmcode,
            this.label_date,
            this.input_date,
            this.label_cnt,
            this.input_cnt,
            this.label_exchange,
            this.input_exchange,
            this.fixedResult,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 기간별주가(t1025)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
