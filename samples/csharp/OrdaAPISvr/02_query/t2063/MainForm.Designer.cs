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
    private System.Windows.Forms.Label label_shcode;
    private System.Windows.Forms.TextBox input_shcode;
    private System.Windows.Forms.Label label_todt;
    private System.Windows.Forms.TextBox input_todt;
    private System.Windows.Forms.Label label_volvalgb;
    private System.Windows.Forms.ComboBox input_volvalgb;
    private System.Windows.Forms.Label label_msmdgb;
    private System.Windows.Forms.ComboBox input_msmdgb;
    private System.Windows.Forms.Label label_cumulgb;
    private System.Windows.Forms.TextBox input_cumulgb;
    private System.Windows.Forms.Label label_exchange;
    private System.Windows.Forms.ComboBox input_exchange;
    private System.Windows.Forms.ColumnHeader quoteList_date;
    private System.Windows.Forms.ColumnHeader quoteList_close;
    private System.Windows.Forms.ColumnHeader quoteList_sign;
    private System.Windows.Forms.ColumnHeader quoteList_change;
    private System.Windows.Forms.ColumnHeader quoteList_diff;
    private System.Windows.Forms.ColumnHeader quoteList_volume;
    private System.Windows.Forms.ColumnHeader quoteList_amt0008;
    private System.Windows.Forms.ColumnHeader quoteList_amt0009;
    private System.Windows.Forms.ColumnHeader quoteList_amt0018;
    private System.Windows.Forms.ColumnHeader quoteList_amt0001;
    private System.Windows.Forms.ColumnHeader quoteList_amt0002;
    private System.Windows.Forms.ColumnHeader quoteList_amt0003;
    private System.Windows.Forms.ColumnHeader quoteList_amt0004;
    private System.Windows.Forms.ColumnHeader quoteList_amt0005;
    private System.Windows.Forms.ColumnHeader quoteList_amt0006;
    private System.Windows.Forms.ColumnHeader quoteList_amt0007;
    private System.Windows.Forms.ColumnHeader quoteList_amt0010;
    private System.Windows.Forms.ColumnHeader quoteList_amt0000;
    private System.Windows.Forms.ColumnHeader quoteList_amt0011;
    private System.Windows.Forms.ColumnHeader quoteList_amt0088;
    private System.Windows.Forms.ColumnHeader quoteList_amt0099;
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
        this.label_shcode = new System.Windows.Forms.Label();
        this.input_shcode = new System.Windows.Forms.TextBox();
        this.label_todt = new System.Windows.Forms.Label();
        this.input_todt = new System.Windows.Forms.TextBox();
        this.label_volvalgb = new System.Windows.Forms.Label();
        this.input_volvalgb = new System.Windows.Forms.ComboBox();
        this.label_msmdgb = new System.Windows.Forms.Label();
        this.input_msmdgb = new System.Windows.Forms.ComboBox();
        this.label_cumulgb = new System.Windows.Forms.Label();
        this.input_cumulgb = new System.Windows.Forms.TextBox();
        this.label_exchange = new System.Windows.Forms.Label();
        this.input_exchange = new System.Windows.Forms.ComboBox();
        this.quoteList_date = new System.Windows.Forms.ColumnHeader();
        this.quoteList_close = new System.Windows.Forms.ColumnHeader();
        this.quoteList_sign = new System.Windows.Forms.ColumnHeader();
        this.quoteList_change = new System.Windows.Forms.ColumnHeader();
        this.quoteList_diff = new System.Windows.Forms.ColumnHeader();
        this.quoteList_volume = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0008 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0009 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0018 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0001 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0002 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0003 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0004 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0005 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0006 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0007 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0010 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0000 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0011 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0088 = new System.Windows.Forms.ColumnHeader();
        this.quoteList_amt0099 = new System.Windows.Forms.ColumnHeader();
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
        this.queryTitle.Text = "외인기관 종목별동향 (t2063)";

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
        this.quoteList.Size = new System.Drawing.Size(502, 186);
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

        this.label_shcode.Location = new System.Drawing.Point(650, 87);
        this.label_shcode.Size = new System.Drawing.Size(142, 23);
        this.label_shcode.Text = "종목코드";
        this.input_shcode.Location = new System.Drawing.Point(792, 84);
        this.input_shcode.Name = "input_shcode";
        this.input_shcode.Size = new System.Drawing.Size(108, 23);
        this.input_shcode.TabIndex = 30;
        this.input_shcode.MaxLength = 6;
        this.label_todt.Location = new System.Drawing.Point(650, 116);
        this.label_todt.Size = new System.Drawing.Size(142, 23);
        this.label_todt.Text = "시작일자 YYYYMMDD";
        this.input_todt.Location = new System.Drawing.Point(792, 113);
        this.input_todt.Name = "input_todt";
        this.input_todt.Size = new System.Drawing.Size(108, 23);
        this.input_todt.TabIndex = 31;
        this.input_todt.MaxLength = 8;
        this.label_volvalgb.Location = new System.Drawing.Point(650, 145);
        this.label_volvalgb.Size = new System.Drawing.Size(142, 23);
        this.label_volvalgb.Text = "금액수량구분";
        this.input_volvalgb.Location = new System.Drawing.Point(792, 142);
        this.input_volvalgb.Name = "input_volvalgb";
        this.input_volvalgb.Size = new System.Drawing.Size(108, 23);
        this.input_volvalgb.TabIndex = 32;
        this.input_volvalgb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_volvalgb.Items.AddRange(new object[] { "0 금액", "1 수량", "2 평균단가" });
        this.input_volvalgb.SelectedIndex = 2;
        this.label_msmdgb.Location = new System.Drawing.Point(650, 174);
        this.label_msmdgb.Size = new System.Drawing.Size(142, 23);
        this.label_msmdgb.Text = "매수매도구분";
        this.input_msmdgb.Location = new System.Drawing.Point(792, 171);
        this.input_msmdgb.Name = "input_msmdgb";
        this.input_msmdgb.Size = new System.Drawing.Size(108, 23);
        this.input_msmdgb.TabIndex = 33;
        this.input_msmdgb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_msmdgb.Items.AddRange(new object[] { "1 매수", "2 매도" });
        this.input_msmdgb.SelectedIndex = 0;
        this.label_cumulgb.Location = new System.Drawing.Point(902, 87);
        this.label_cumulgb.Size = new System.Drawing.Size(142, 23);
        this.label_cumulgb.Text = "누적구분";
        this.input_cumulgb.Location = new System.Drawing.Point(1044, 84);
        this.input_cumulgb.Name = "input_cumulgb";
        this.input_cumulgb.Size = new System.Drawing.Size(108, 23);
        this.input_cumulgb.TabIndex = 34;
        this.input_cumulgb.MaxLength = 1;
        this.label_exchange.Location = new System.Drawing.Point(902, 116);
        this.label_exchange.Size = new System.Drawing.Size(142, 23);
        this.label_exchange.Text = "거래소구분";
        this.input_exchange.Location = new System.Drawing.Point(1044, 113);
        this.input_exchange.Name = "input_exchange";
        this.input_exchange.Size = new System.Drawing.Size(108, 23);
        this.input_exchange.TabIndex = 35;
        this.input_exchange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_exchange.Items.AddRange(new object[] { "1 KRX", "2 NXT", "3 통합" });
        this.input_exchange.SelectedIndex = 2;
        this.quoteList_date.Text = "일자";
        this.quoteList_date.Width = 125;
        this.quoteList_close.Text = "종가";
        this.quoteList_close.Width = 125;
        this.quoteList_sign.Text = "전일대비구분";
        this.quoteList_sign.Width = 125;
        this.quoteList_change.Text = "전일대비";
        this.quoteList_change.Width = 125;
        this.quoteList_diff.Text = "등락율";
        this.quoteList_diff.Width = 125;
        this.quoteList_volume.Text = "거래량";
        this.quoteList_volume.Width = 125;
        this.quoteList_amt0008.Text = "개인";
        this.quoteList_amt0008.Width = 125;
        this.quoteList_amt0009.Text = "외국인";
        this.quoteList_amt0009.Width = 125;
        this.quoteList_amt0018.Text = "기관";
        this.quoteList_amt0018.Width = 125;
        this.quoteList_amt0001.Text = "증권";
        this.quoteList_amt0001.Width = 125;
        this.quoteList_amt0002.Text = "보험";
        this.quoteList_amt0002.Width = 125;
        this.quoteList_amt0003.Text = "투신";
        this.quoteList_amt0003.Width = 125;
        this.quoteList_amt0004.Text = "은행";
        this.quoteList_amt0004.Width = 125;
        this.quoteList_amt0005.Text = "종금";
        this.quoteList_amt0005.Width = 125;
        this.quoteList_amt0006.Text = "기금";
        this.quoteList_amt0006.Width = 125;
        this.quoteList_amt0007.Text = "기타법인";
        this.quoteList_amt0007.Width = 125;
        this.quoteList_amt0010.Text = "내외국인";
        this.quoteList_amt0010.Width = 125;
        this.quoteList_amt0000.Text = "사모펀드";
        this.quoteList_amt0000.Width = 125;
        this.quoteList_amt0011.Text = "국가외";
        this.quoteList_amt0011.Width = 125;
        this.quoteList_amt0088.Text = "외인계(등록+미등록)";
        this.quoteList_amt0088.Width = 125;
        this.quoteList_amt0099.Text = "기타계(기타+국가)";
        this.quoteList_amt0099.Width = 125;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.quoteList_date,
            this.quoteList_close,
            this.quoteList_sign,
            this.quoteList_change,
            this.quoteList_diff,
            this.quoteList_volume,
            this.quoteList_amt0008,
            this.quoteList_amt0009,
            this.quoteList_amt0018,
            this.quoteList_amt0001,
            this.quoteList_amt0002,
            this.quoteList_amt0003,
            this.quoteList_amt0004,
            this.quoteList_amt0005,
            this.quoteList_amt0006,
            this.quoteList_amt0007,
            this.quoteList_amt0010,
            this.quoteList_amt0000,
            this.quoteList_amt0011,
            this.quoteList_amt0088,
            this.quoteList_amt0099 });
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
            this.label_shcode, this.input_shcode,
            this.label_todt, this.input_todt,
            this.label_volvalgb, this.input_volvalgb,
            this.label_msmdgb, this.input_msmdgb,
            this.label_cumulgb, this.input_cumulgb,
            this.label_exchange, this.input_exchange,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 외인기관 종목별동향 (t2063)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
