partial class MainForm
{
    private System.Windows.Forms.Label label_gubun;
    private System.Windows.Forms.ComboBox input_gubun;
    private System.Windows.Forms.ColumnHeader column_0_upcode;
    private System.Windows.Forms.ColumnHeader column_0_hname;
    private System.Windows.Forms.ColumnHeader column_0_pricejisu;
    private System.Windows.Forms.ColumnHeader column_0_sign;
    private System.Windows.Forms.ColumnHeader column_0_change;
    private System.Windows.Forms.ColumnHeader column_0_diff;
    private System.Windows.Forms.ColumnHeader column_0_volume;
    private System.Windows.Forms.ColumnHeader column_0_value;
    private System.Windows.Forms.ColumnHeader column_1_hname;
    private System.Windows.Forms.ColumnHeader column_1_jisu;
    private System.Windows.Forms.ColumnHeader column_1_sign;
    private System.Windows.Forms.ColumnHeader column_1_change;
    private System.Windows.Forms.ColumnHeader column_1_diff;
    private System.Windows.Forms.ColumnHeader column_1_volume;
    private System.Windows.Forms.ColumnHeader column_1_date;
    private System.Windows.Forms.ColumnHeader column_2_hname;
    private System.Windows.Forms.ColumnHeader column_2_jisu;
    private System.Windows.Forms.ColumnHeader column_2_sign;
    private System.Windows.Forms.ColumnHeader column_2_change;
    private System.Windows.Forms.ColumnHeader column_2_hname1;
    private System.Windows.Forms.ColumnHeader column_2_jisu1;
    private System.Windows.Forms.ColumnHeader column_2_sign1;
    private System.Windows.Forms.ColumnHeader column_2_change1;
    private System.Windows.Forms.ColumnHeader column_3_hname;
    private System.Windows.Forms.ColumnHeader column_3_val18;
    private System.Windows.Forms.ColumnHeader column_3_val17;
    private System.Windows.Forms.ColumnHeader column_3_val8;
    private System.Windows.Forms.ColumnHeader column_4_date;
    private System.Windows.Forms.ColumnHeader column_4_hname;
    private System.Windows.Forms.ColumnHeader column_4_jkval1;
    private System.Windows.Forms.ColumnHeader column_4_hname1;
    private System.Windows.Forms.ColumnHeader column_4_jkval2;
    private System.Windows.Forms.TabControl resultsTabs;
    private System.Windows.Forms.TabPage resultsPage1;
    private System.Windows.Forms.TabPage resultsPage2;
    private System.Windows.Forms.ListView quoteList2;
    private System.Windows.Forms.TabPage resultsPage3;
    private System.Windows.Forms.ListView quoteList3;
    private System.Windows.Forms.TabPage resultsPage4;
    private System.Windows.Forms.ListView quoteList4;
    private System.Windows.Forms.TabPage resultsPage5;
    private System.Windows.Forms.ListView quoteList5;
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
        this.label_gubun = new System.Windows.Forms.Label();
        this.input_gubun = new System.Windows.Forms.ComboBox();
        this.column_0_upcode = new System.Windows.Forms.ColumnHeader();
        this.column_0_hname = new System.Windows.Forms.ColumnHeader();
        this.column_0_pricejisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_sign = new System.Windows.Forms.ColumnHeader();
        this.column_0_change = new System.Windows.Forms.ColumnHeader();
        this.column_0_diff = new System.Windows.Forms.ColumnHeader();
        this.column_0_volume = new System.Windows.Forms.ColumnHeader();
        this.column_0_value = new System.Windows.Forms.ColumnHeader();
        this.column_1_hname = new System.Windows.Forms.ColumnHeader();
        this.column_1_jisu = new System.Windows.Forms.ColumnHeader();
        this.column_1_sign = new System.Windows.Forms.ColumnHeader();
        this.column_1_change = new System.Windows.Forms.ColumnHeader();
        this.column_1_diff = new System.Windows.Forms.ColumnHeader();
        this.column_1_volume = new System.Windows.Forms.ColumnHeader();
        this.column_1_date = new System.Windows.Forms.ColumnHeader();
        this.column_2_hname = new System.Windows.Forms.ColumnHeader();
        this.column_2_jisu = new System.Windows.Forms.ColumnHeader();
        this.column_2_sign = new System.Windows.Forms.ColumnHeader();
        this.column_2_change = new System.Windows.Forms.ColumnHeader();
        this.column_2_hname1 = new System.Windows.Forms.ColumnHeader();
        this.column_2_jisu1 = new System.Windows.Forms.ColumnHeader();
        this.column_2_sign1 = new System.Windows.Forms.ColumnHeader();
        this.column_2_change1 = new System.Windows.Forms.ColumnHeader();
        this.column_3_hname = new System.Windows.Forms.ColumnHeader();
        this.column_3_val18 = new System.Windows.Forms.ColumnHeader();
        this.column_3_val17 = new System.Windows.Forms.ColumnHeader();
        this.column_3_val8 = new System.Windows.Forms.ColumnHeader();
        this.column_4_date = new System.Windows.Forms.ColumnHeader();
        this.column_4_hname = new System.Windows.Forms.ColumnHeader();
        this.column_4_jkval1 = new System.Windows.Forms.ColumnHeader();
        this.column_4_hname1 = new System.Windows.Forms.ColumnHeader();
        this.column_4_jkval2 = new System.Windows.Forms.ColumnHeader();
        this.resultsTabs = new System.Windows.Forms.TabControl();
        this.resultsPage1 = new System.Windows.Forms.TabPage();
        this.resultsPage2 = new System.Windows.Forms.TabPage();
        this.quoteList2 = new System.Windows.Forms.ListView();
        this.resultsPage3 = new System.Windows.Forms.TabPage();
        this.quoteList3 = new System.Windows.Forms.ListView();
        this.resultsPage4 = new System.Windows.Forms.TabPage();
        this.quoteList4 = new System.Windows.Forms.ListView();
        this.resultsPage5 = new System.Windows.Forms.TabPage();
        this.quoteList5 = new System.Windows.Forms.ListView();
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
        this.queryTitle.Text = "국내외금융시장동향(t1222)";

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


        this.label_gubun.Location = new System.Drawing.Point(650, 87);
        this.label_gubun.Size = new System.Drawing.Size(110, 22);
        this.label_gubun.Text = "금액수량구분";
        this.input_gubun.Location = new System.Drawing.Point(760, 84);
        this.input_gubun.Name = "input_gubun";
        this.input_gubun.Size = new System.Drawing.Size(130, 23);
        this.input_gubun.TabIndex = 30;
        this.input_gubun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_gubun.Items.AddRange(new object[] { "1 금액", "2 수량" });
        this.input_gubun.SelectedIndex = 0;

        this.column_0_upcode.Text = "지수코드";
        this.column_0_upcode.Width = 90;
        this.column_0_hname.Text = "지수명";
        this.column_0_hname.Width = 90;
        this.column_0_pricejisu.Text = "지수";
        this.column_0_pricejisu.Width = 90;
        this.column_0_sign.Text = "대비구분";
        this.column_0_sign.Width = 90;
        this.column_0_change.Text = "대비";
        this.column_0_change.Width = 90;
        this.column_0_diff.Text = "등락율";
        this.column_0_diff.Width = 90;
        this.column_0_volume.Text = "거래량";
        this.column_0_volume.Width = 90;
        this.column_0_value.Text = "거래대금";
        this.column_0_value.Width = 90;
        this.column_1_hname.Text = "지수명";
        this.column_1_hname.Width = 90;
        this.column_1_jisu.Text = "지수";
        this.column_1_jisu.Width = 90;
        this.column_1_sign.Text = "대비구분";
        this.column_1_sign.Width = 90;
        this.column_1_change.Text = "대비";
        this.column_1_change.Width = 90;
        this.column_1_diff.Text = "등락율";
        this.column_1_diff.Width = 90;
        this.column_1_volume.Text = "거래량";
        this.column_1_volume.Width = 90;
        this.column_1_date.Text = "일자";
        this.column_1_date.Width = 90;
        this.column_2_hname.Text = "환율명";
        this.column_2_hname.Width = 90;
        this.column_2_jisu.Text = "지수";
        this.column_2_jisu.Width = 90;
        this.column_2_sign.Text = "대비구분";
        this.column_2_sign.Width = 90;
        this.column_2_change.Text = "대비";
        this.column_2_change.Width = 90;
        this.column_2_hname1.Text = "환율명";
        this.column_2_hname1.Width = 90;
        this.column_2_jisu1.Text = "지수";
        this.column_2_jisu1.Width = 90;
        this.column_2_sign1.Text = "대비구분";
        this.column_2_sign1.Width = 90;
        this.column_2_change1.Text = "대비";
        this.column_2_change1.Width = 90;
        this.column_3_hname.Text = "투자주체명";
        this.column_3_hname.Width = 92;
        this.column_3_val18.Text = "외국인";
        this.column_3_val18.Width = 90;
        this.column_3_val17.Text = "기관계";
        this.column_3_val17.Width = 90;
        this.column_3_val8.Text = "개인";
        this.column_3_val8.Width = 90;
        this.column_4_date.Text = "일자";
        this.column_4_date.Width = 90;
        this.column_4_hname.Text = "증시명";
        this.column_4_hname.Width = 90;
        this.column_4_jkval1.Text = "수치1";
        this.column_4_jkval1.Width = 90;
        this.column_4_hname1.Text = "증시명";
        this.column_4_hname1.Width = 90;
        this.column_4_jkval2.Text = "수치2";
        this.column_4_jkval2.Width = 90;
        this.resultsTabs.Location = new System.Drawing.Point(650, 376);
        this.resultsTabs.Size = new System.Drawing.Size(502, 186);
        this.resultsPage1.Text = "국내 시장";
        this.quoteList.Dock = System.Windows.Forms.DockStyle.Fill;
        this.quoteList.View = System.Windows.Forms.View.Details;
        this.quoteList.UseCompatibleStateImageBehavior = false;
        this.resultsPage1.Controls.Add(this.quoteList);
        this.resultsTabs.TabPages.Add(this.resultsPage1);
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_0_upcode,
            this.column_0_hname,
            this.column_0_pricejisu,
            this.column_0_sign,
            this.column_0_change,
            this.column_0_diff,
            this.column_0_volume,
            this.column_0_value
        });
        this.resultsPage2.Text = "해외 시장";
        this.quoteList2.Dock = System.Windows.Forms.DockStyle.Fill;
        this.quoteList2.View = System.Windows.Forms.View.Details;
        this.quoteList2.UseCompatibleStateImageBehavior = false;
        this.resultsPage2.Controls.Add(this.quoteList2);
        this.resultsTabs.TabPages.Add(this.resultsPage2);
        this.quoteList2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_1_hname,
            this.column_1_jisu,
            this.column_1_sign,
            this.column_1_change,
            this.column_1_diff,
            this.column_1_volume,
            this.column_1_date
        });
        this.resultsPage3.Text = "환율";
        this.quoteList3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.quoteList3.View = System.Windows.Forms.View.Details;
        this.quoteList3.UseCompatibleStateImageBehavior = false;
        this.resultsPage3.Controls.Add(this.quoteList3);
        this.resultsTabs.TabPages.Add(this.resultsPage3);
        this.quoteList3.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_2_hname,
            this.column_2_jisu,
            this.column_2_sign,
            this.column_2_change,
            this.column_2_hname1,
            this.column_2_jisu1,
            this.column_2_sign1,
            this.column_2_change1
        });
        this.resultsPage4.Text = "투자주체";
        this.quoteList4.Dock = System.Windows.Forms.DockStyle.Fill;
        this.quoteList4.View = System.Windows.Forms.View.Details;
        this.quoteList4.UseCompatibleStateImageBehavior = false;
        this.resultsPage4.Controls.Add(this.quoteList4);
        this.resultsTabs.TabPages.Add(this.resultsPage4);
        this.quoteList4.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_3_hname,
            this.column_3_val18,
            this.column_3_val17,
            this.column_3_val8
        });
        this.resultsPage5.Text = "증시";
        this.quoteList5.Dock = System.Windows.Forms.DockStyle.Fill;
        this.quoteList5.View = System.Windows.Forms.View.Details;
        this.quoteList5.UseCompatibleStateImageBehavior = false;
        this.resultsPage5.Controls.Add(this.quoteList5);
        this.resultsTabs.TabPages.Add(this.resultsPage5);
        this.quoteList5.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_4_date,
            this.column_4_hname,
            this.column_4_jkval1,
            this.column_4_hname1,
            this.column_4_jkval2
        });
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
            this.label_gubun,
            this.input_gubun,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.resultsTabs
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 국내외금융시장동향(t1222)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
