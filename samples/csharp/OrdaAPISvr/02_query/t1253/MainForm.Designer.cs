partial class MainForm
{
    private System.Windows.Forms.Label label_upcode;
    private System.Windows.Forms.TextBox input_upcode;
    private System.Windows.Forms.ColumnHeader column_0_gubun;
    private System.Windows.Forms.ColumnHeader column_0_hname;
    private System.Windows.Forms.ColumnHeader column_0_pricejisu;
    private System.Windows.Forms.ColumnHeader column_0_jniljisu;
    private System.Windows.Forms.ColumnHeader column_0_sign;
    private System.Windows.Forms.ColumnHeader column_0_change;
    private System.Windows.Forms.ColumnHeader column_0_diffjisu;
    private System.Windows.Forms.ColumnHeader column_0_jnilvolume;
    private System.Windows.Forms.ColumnHeader column_0_volume;
    private System.Windows.Forms.ColumnHeader column_0_volumechange;
    private System.Windows.Forms.ColumnHeader column_0_volumerate;
    private System.Windows.Forms.ColumnHeader column_0_jnilvalue;
    private System.Windows.Forms.ColumnHeader column_0_value;
    private System.Windows.Forms.ColumnHeader column_0_valuechange;
    private System.Windows.Forms.ColumnHeader column_0_valuerate;
    private System.Windows.Forms.ColumnHeader column_0_openjisu;
    private System.Windows.Forms.ColumnHeader column_0_opendiff;
    private System.Windows.Forms.ColumnHeader column_0_opentime;
    private System.Windows.Forms.ColumnHeader column_0_highjisu;
    private System.Windows.Forms.ColumnHeader column_0_highdiff;
    private System.Windows.Forms.ColumnHeader column_0_hightime;
    private System.Windows.Forms.ColumnHeader column_0_lowjisu;
    private System.Windows.Forms.ColumnHeader column_0_lowdiff;
    private System.Windows.Forms.ColumnHeader column_0_lowtime;
    private System.Windows.Forms.ColumnHeader column_0_whjisu;
    private System.Windows.Forms.ColumnHeader column_0_whchange;
    private System.Windows.Forms.ColumnHeader column_0_whjday;
    private System.Windows.Forms.ColumnHeader column_0_wljisu;
    private System.Windows.Forms.ColumnHeader column_0_wlchange;
    private System.Windows.Forms.ColumnHeader column_0_wljday;
    private System.Windows.Forms.ColumnHeader column_0_yhjisu;
    private System.Windows.Forms.ColumnHeader column_0_yhchange;
    private System.Windows.Forms.ColumnHeader column_0_yhjday;
    private System.Windows.Forms.ColumnHeader column_0_yljisu;
    private System.Windows.Forms.ColumnHeader column_0_ylchange;
    private System.Windows.Forms.ColumnHeader column_0_yljday;
    private System.Windows.Forms.ColumnHeader column_0_firstjcode;
    private System.Windows.Forms.ColumnHeader column_0_firstjname;
    private System.Windows.Forms.ColumnHeader column_0_firstjisu;
    private System.Windows.Forms.ColumnHeader column_0_firsign;
    private System.Windows.Forms.ColumnHeader column_0_firchange;
    private System.Windows.Forms.ColumnHeader column_0_firdiff;
    private System.Windows.Forms.ColumnHeader column_0_secondjcode;
    private System.Windows.Forms.ColumnHeader column_0_secondjname;
    private System.Windows.Forms.ColumnHeader column_0_secondjisu;
    private System.Windows.Forms.ColumnHeader column_0_secsign;
    private System.Windows.Forms.ColumnHeader column_0_secchange;
    private System.Windows.Forms.ColumnHeader column_0_secdiff;
    private System.Windows.Forms.ColumnHeader column_0_thirdjcode;
    private System.Windows.Forms.ColumnHeader column_0_thirdjname;
    private System.Windows.Forms.ColumnHeader column_0_thirdjisu;
    private System.Windows.Forms.ColumnHeader column_0_thrsign;
    private System.Windows.Forms.ColumnHeader column_0_thrchange;
    private System.Windows.Forms.ColumnHeader column_0_thrdiff;
    private System.Windows.Forms.ColumnHeader column_0_fourthjcode;
    private System.Windows.Forms.ColumnHeader column_0_fourthjname;
    private System.Windows.Forms.ColumnHeader column_0_fourthjisu;
    private System.Windows.Forms.ColumnHeader column_0_forsign;
    private System.Windows.Forms.ColumnHeader column_0_forchange;
    private System.Windows.Forms.ColumnHeader column_0_fordiff;
    private System.Windows.Forms.ColumnHeader column_0_highjo;
    private System.Windows.Forms.ColumnHeader column_0_upjo;
    private System.Windows.Forms.ColumnHeader column_0_unchgjo;
    private System.Windows.Forms.ColumnHeader column_0_lowjo;
    private System.Windows.Forms.ColumnHeader column_0_downjo;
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
        this.label_upcode = new System.Windows.Forms.Label();
        this.input_upcode = new System.Windows.Forms.TextBox();
        this.column_0_gubun = new System.Windows.Forms.ColumnHeader();
        this.column_0_hname = new System.Windows.Forms.ColumnHeader();
        this.column_0_pricejisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_jniljisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_sign = new System.Windows.Forms.ColumnHeader();
        this.column_0_change = new System.Windows.Forms.ColumnHeader();
        this.column_0_diffjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_jnilvolume = new System.Windows.Forms.ColumnHeader();
        this.column_0_volume = new System.Windows.Forms.ColumnHeader();
        this.column_0_volumechange = new System.Windows.Forms.ColumnHeader();
        this.column_0_volumerate = new System.Windows.Forms.ColumnHeader();
        this.column_0_jnilvalue = new System.Windows.Forms.ColumnHeader();
        this.column_0_value = new System.Windows.Forms.ColumnHeader();
        this.column_0_valuechange = new System.Windows.Forms.ColumnHeader();
        this.column_0_valuerate = new System.Windows.Forms.ColumnHeader();
        this.column_0_openjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_opendiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_opentime = new System.Windows.Forms.ColumnHeader();
        this.column_0_highjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_highdiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_hightime = new System.Windows.Forms.ColumnHeader();
        this.column_0_lowjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_lowdiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_lowtime = new System.Windows.Forms.ColumnHeader();
        this.column_0_whjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_whchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_whjday = new System.Windows.Forms.ColumnHeader();
        this.column_0_wljisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_wlchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_wljday = new System.Windows.Forms.ColumnHeader();
        this.column_0_yhjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_yhchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_yhjday = new System.Windows.Forms.ColumnHeader();
        this.column_0_yljisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_ylchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_yljday = new System.Windows.Forms.ColumnHeader();
        this.column_0_firstjcode = new System.Windows.Forms.ColumnHeader();
        this.column_0_firstjname = new System.Windows.Forms.ColumnHeader();
        this.column_0_firstjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_firsign = new System.Windows.Forms.ColumnHeader();
        this.column_0_firchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_firdiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_secondjcode = new System.Windows.Forms.ColumnHeader();
        this.column_0_secondjname = new System.Windows.Forms.ColumnHeader();
        this.column_0_secondjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_secsign = new System.Windows.Forms.ColumnHeader();
        this.column_0_secchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_secdiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_thirdjcode = new System.Windows.Forms.ColumnHeader();
        this.column_0_thirdjname = new System.Windows.Forms.ColumnHeader();
        this.column_0_thirdjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_thrsign = new System.Windows.Forms.ColumnHeader();
        this.column_0_thrchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_thrdiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_fourthjcode = new System.Windows.Forms.ColumnHeader();
        this.column_0_fourthjname = new System.Windows.Forms.ColumnHeader();
        this.column_0_fourthjisu = new System.Windows.Forms.ColumnHeader();
        this.column_0_forsign = new System.Windows.Forms.ColumnHeader();
        this.column_0_forchange = new System.Windows.Forms.ColumnHeader();
        this.column_0_fordiff = new System.Windows.Forms.ColumnHeader();
        this.column_0_highjo = new System.Windows.Forms.ColumnHeader();
        this.column_0_upjo = new System.Windows.Forms.ColumnHeader();
        this.column_0_unchgjo = new System.Windows.Forms.ColumnHeader();
        this.column_0_lowjo = new System.Windows.Forms.ColumnHeader();
        this.column_0_downjo = new System.Windows.Forms.ColumnHeader();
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
        this.queryTitle.Text = "업종현재가(t1253)";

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


        this.label_upcode.Location = new System.Drawing.Point(650, 87);
        this.label_upcode.Size = new System.Drawing.Size(110, 22);
        this.label_upcode.Text = "업종코드";
        this.input_upcode.Location = new System.Drawing.Point(760, 84);
        this.input_upcode.Name = "input_upcode";
        this.input_upcode.Size = new System.Drawing.Size(130, 23);
        this.input_upcode.TabIndex = 30;
        this.input_upcode.MaxLength = 3;
        this.input_upcode.Text = "";

        this.column_0_gubun.Text = "업종구분";
        this.column_0_gubun.Width = 90;
        this.column_0_hname.Text = "업종명";
        this.column_0_hname.Width = 90;
        this.column_0_pricejisu.Text = "현재지수";
        this.column_0_pricejisu.Width = 90;
        this.column_0_jniljisu.Text = "전일지수";
        this.column_0_jniljisu.Width = 90;
        this.column_0_sign.Text = "전일대비구분";
        this.column_0_sign.Width = 106;
        this.column_0_change.Text = "전일대비";
        this.column_0_change.Width = 90;
        this.column_0_diffjisu.Text = "지수등락율";
        this.column_0_diffjisu.Width = 92;
        this.column_0_jnilvolume.Text = "전일거래량";
        this.column_0_jnilvolume.Width = 92;
        this.column_0_volume.Text = "당일거래량";
        this.column_0_volume.Width = 92;
        this.column_0_volumechange.Text = "거래량전일대비";
        this.column_0_volumechange.Width = 120;
        this.column_0_volumerate.Text = "거래량비율";
        this.column_0_volumerate.Width = 92;
        this.column_0_jnilvalue.Text = "전일거래대금";
        this.column_0_jnilvalue.Width = 106;
        this.column_0_value.Text = "당일거래대금";
        this.column_0_value.Width = 106;
        this.column_0_valuechange.Text = "거래대금전일대비";
        this.column_0_valuechange.Width = 134;
        this.column_0_valuerate.Text = "거래대금비율";
        this.column_0_valuerate.Width = 106;
        this.column_0_openjisu.Text = "시가지수";
        this.column_0_openjisu.Width = 90;
        this.column_0_opendiff.Text = "시가등락율";
        this.column_0_opendiff.Width = 92;
        this.column_0_opentime.Text = "시가시간";
        this.column_0_opentime.Width = 90;
        this.column_0_highjisu.Text = "고가지수";
        this.column_0_highjisu.Width = 90;
        this.column_0_highdiff.Text = "고가등락율";
        this.column_0_highdiff.Width = 92;
        this.column_0_hightime.Text = "고가시간";
        this.column_0_hightime.Width = 90;
        this.column_0_lowjisu.Text = "저가지수";
        this.column_0_lowjisu.Width = 90;
        this.column_0_lowdiff.Text = "저가등락율";
        this.column_0_lowdiff.Width = 92;
        this.column_0_lowtime.Text = "저가시간";
        this.column_0_lowtime.Width = 90;
        this.column_0_whjisu.Text = "52주최고지수";
        this.column_0_whjisu.Width = 120;
        this.column_0_whchange.Text = "52주최고현재가대비";
        this.column_0_whchange.Width = 162;
        this.column_0_whjday.Text = "52주최고지수일자";
        this.column_0_whjday.Width = 148;
        this.column_0_wljisu.Text = "52주최저지수";
        this.column_0_wljisu.Width = 120;
        this.column_0_wlchange.Text = "52주최저현재가대비";
        this.column_0_wlchange.Width = 162;
        this.column_0_wljday.Text = "52주최저지수일자";
        this.column_0_wljday.Width = 148;
        this.column_0_yhjisu.Text = "연중최고지수";
        this.column_0_yhjisu.Width = 106;
        this.column_0_yhchange.Text = "연중최고현재가대비";
        this.column_0_yhchange.Width = 148;
        this.column_0_yhjday.Text = "연중최고지수일자";
        this.column_0_yhjday.Width = 134;
        this.column_0_yljisu.Text = "연중최저지수";
        this.column_0_yljisu.Width = 106;
        this.column_0_ylchange.Text = "연중최저현재가대비";
        this.column_0_ylchange.Width = 148;
        this.column_0_yljday.Text = "연중최저지수일자";
        this.column_0_yljday.Width = 134;
        this.column_0_firstjcode.Text = "첫번째지수코드";
        this.column_0_firstjcode.Width = 120;
        this.column_0_firstjname.Text = "첫번째지수명";
        this.column_0_firstjname.Width = 106;
        this.column_0_firstjisu.Text = "첫번째지수";
        this.column_0_firstjisu.Width = 92;
        this.column_0_firsign.Text = "첫번째대비구분";
        this.column_0_firsign.Width = 120;
        this.column_0_firchange.Text = "첫번째전일대비";
        this.column_0_firchange.Width = 120;
        this.column_0_firdiff.Text = "첫번째등락율";
        this.column_0_firdiff.Width = 106;
        this.column_0_secondjcode.Text = "두번째지수코드";
        this.column_0_secondjcode.Width = 120;
        this.column_0_secondjname.Text = "두번째지수명";
        this.column_0_secondjname.Width = 106;
        this.column_0_secondjisu.Text = "두번째지수";
        this.column_0_secondjisu.Width = 92;
        this.column_0_secsign.Text = "두번째대비구분";
        this.column_0_secsign.Width = 120;
        this.column_0_secchange.Text = "두번째전일대비";
        this.column_0_secchange.Width = 120;
        this.column_0_secdiff.Text = "두번째등락율";
        this.column_0_secdiff.Width = 106;
        this.column_0_thirdjcode.Text = "세번째지수코드";
        this.column_0_thirdjcode.Width = 120;
        this.column_0_thirdjname.Text = "세번째지수명";
        this.column_0_thirdjname.Width = 106;
        this.column_0_thirdjisu.Text = "세번째지수";
        this.column_0_thirdjisu.Width = 92;
        this.column_0_thrsign.Text = "세번째대비구분";
        this.column_0_thrsign.Width = 120;
        this.column_0_thrchange.Text = "세번째전일대비";
        this.column_0_thrchange.Width = 120;
        this.column_0_thrdiff.Text = "세번째등락율";
        this.column_0_thrdiff.Width = 106;
        this.column_0_fourthjcode.Text = "네번째지수코드";
        this.column_0_fourthjcode.Width = 120;
        this.column_0_fourthjname.Text = "네번째지수명";
        this.column_0_fourthjname.Width = 106;
        this.column_0_fourthjisu.Text = "네번째지수";
        this.column_0_fourthjisu.Width = 92;
        this.column_0_forsign.Text = "네번째대비구분";
        this.column_0_forsign.Width = 120;
        this.column_0_forchange.Text = "네번째전일대비";
        this.column_0_forchange.Width = 120;
        this.column_0_fordiff.Text = "네번째등락율";
        this.column_0_fordiff.Width = 106;
        this.column_0_highjo.Text = "상승종목수";
        this.column_0_highjo.Width = 92;
        this.column_0_upjo.Text = "상한종목수";
        this.column_0_upjo.Width = 92;
        this.column_0_unchgjo.Text = "보합종목수";
        this.column_0_unchgjo.Width = 92;
        this.column_0_lowjo.Text = "하락종목수";
        this.column_0_lowjo.Width = 92;
        this.column_0_downjo.Text = "하한종목수";
        this.column_0_downjo.Width = 92;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_0_gubun,
            this.column_0_hname,
            this.column_0_pricejisu,
            this.column_0_jniljisu,
            this.column_0_sign,
            this.column_0_change,
            this.column_0_diffjisu,
            this.column_0_jnilvolume,
            this.column_0_volume,
            this.column_0_volumechange,
            this.column_0_volumerate,
            this.column_0_jnilvalue,
            this.column_0_value,
            this.column_0_valuechange,
            this.column_0_valuerate,
            this.column_0_openjisu,
            this.column_0_opendiff,
            this.column_0_opentime,
            this.column_0_highjisu,
            this.column_0_highdiff,
            this.column_0_hightime,
            this.column_0_lowjisu,
            this.column_0_lowdiff,
            this.column_0_lowtime,
            this.column_0_whjisu,
            this.column_0_whchange,
            this.column_0_whjday,
            this.column_0_wljisu,
            this.column_0_wlchange,
            this.column_0_wljday,
            this.column_0_yhjisu,
            this.column_0_yhchange,
            this.column_0_yhjday,
            this.column_0_yljisu,
            this.column_0_ylchange,
            this.column_0_yljday,
            this.column_0_firstjcode,
            this.column_0_firstjname,
            this.column_0_firstjisu,
            this.column_0_firsign,
            this.column_0_firchange,
            this.column_0_firdiff,
            this.column_0_secondjcode,
            this.column_0_secondjname,
            this.column_0_secondjisu,
            this.column_0_secsign,
            this.column_0_secchange,
            this.column_0_secdiff,
            this.column_0_thirdjcode,
            this.column_0_thirdjname,
            this.column_0_thirdjisu,
            this.column_0_thrsign,
            this.column_0_thrchange,
            this.column_0_thrdiff,
            this.column_0_fourthjcode,
            this.column_0_fourthjname,
            this.column_0_fourthjisu,
            this.column_0_forsign,
            this.column_0_forchange,
            this.column_0_fordiff,
            this.column_0_highjo,
            this.column_0_upjo,
            this.column_0_unchgjo,
            this.column_0_lowjo,
            this.column_0_downjo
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
            this.label_upcode,
            this.input_upcode,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 업종현재가(t1253)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
