partial class MainForm
{
    private System.Windows.Forms.TextBox fixedResult;
    private System.Windows.Forms.Label label_gubun;
    private System.Windows.Forms.ComboBox input_gubun;
    private System.Windows.Forms.Label label_gubun1;
    private System.Windows.Forms.ComboBox input_gubun1;
    private System.Windows.Forms.Label label_gubun2;
    private System.Windows.Forms.ComboBox input_gubun2;
    private System.Windows.Forms.Label label_gubun3;
    private System.Windows.Forms.ComboBox input_gubun3;
    private System.Windows.Forms.Label label_tjjcode;
    private System.Windows.Forms.TextBox input_tjjcode;
    private System.Windows.Forms.Label label_date;
    private System.Windows.Forms.TextBox input_date;
    private System.Windows.Forms.Label label_time;
    private System.Windows.Forms.TextBox input_time;
    private System.Windows.Forms.ColumnHeader column_time;
    private System.Windows.Forms.ColumnHeader column_k200jisu;
    private System.Windows.Forms.ColumnHeader column_sign;
    private System.Windows.Forms.ColumnHeader column_change;
    private System.Windows.Forms.ColumnHeader column_k200basis;
    private System.Windows.Forms.ColumnHeader column_tot3;
    private System.Windows.Forms.ColumnHeader column_tot1;
    private System.Windows.Forms.ColumnHeader column_tot2;
    private System.Windows.Forms.ColumnHeader column_cha3;
    private System.Windows.Forms.ColumnHeader column_cha1;
    private System.Windows.Forms.ColumnHeader column_cha2;
    private System.Windows.Forms.ColumnHeader column_bcha3;
    private System.Windows.Forms.ColumnHeader column_bcha1;
    private System.Windows.Forms.ColumnHeader column_bcha2;
    private System.Windows.Forms.ColumnHeader column_volume;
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
        this.fixedResult = new System.Windows.Forms.TextBox();
        this.label_gubun = new System.Windows.Forms.Label();
        this.input_gubun = new System.Windows.Forms.ComboBox();
        this.label_gubun1 = new System.Windows.Forms.Label();
        this.input_gubun1 = new System.Windows.Forms.ComboBox();
        this.label_gubun2 = new System.Windows.Forms.Label();
        this.input_gubun2 = new System.Windows.Forms.ComboBox();
        this.label_gubun3 = new System.Windows.Forms.Label();
        this.input_gubun3 = new System.Windows.Forms.ComboBox();
        this.label_tjjcode = new System.Windows.Forms.Label();
        this.input_tjjcode = new System.Windows.Forms.TextBox();
        this.label_date = new System.Windows.Forms.Label();
        this.input_date = new System.Windows.Forms.TextBox();
        this.label_time = new System.Windows.Forms.Label();
        this.input_time = new System.Windows.Forms.TextBox();
        this.column_time = new System.Windows.Forms.ColumnHeader();
        this.column_k200jisu = new System.Windows.Forms.ColumnHeader();
        this.column_sign = new System.Windows.Forms.ColumnHeader();
        this.column_change = new System.Windows.Forms.ColumnHeader();
        this.column_k200basis = new System.Windows.Forms.ColumnHeader();
        this.column_tot3 = new System.Windows.Forms.ColumnHeader();
        this.column_tot1 = new System.Windows.Forms.ColumnHeader();
        this.column_tot2 = new System.Windows.Forms.ColumnHeader();
        this.column_cha3 = new System.Windows.Forms.ColumnHeader();
        this.column_cha1 = new System.Windows.Forms.ColumnHeader();
        this.column_cha2 = new System.Windows.Forms.ColumnHeader();
        this.column_bcha3 = new System.Windows.Forms.ColumnHeader();
        this.column_bcha1 = new System.Windows.Forms.ColumnHeader();
        this.column_bcha2 = new System.Windows.Forms.ColumnHeader();
        this.column_volume = new System.Windows.Forms.ColumnHeader();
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
        this.queryTitle.Text = "시간대별 프로그램매매추이 (t2047)";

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

        this.label_gubun.Location = new System.Drawing.Point(650, 87);
        this.label_gubun.Size = new System.Drawing.Size(111, 23);
        this.label_gubun.Text = "구분";
        this.input_gubun.Location = new System.Drawing.Point(761, 84);
        this.input_gubun.Name = "input_gubun";
        this.input_gubun.Size = new System.Drawing.Size(130, 23);
        this.input_gubun.TabIndex = 30;
        this.input_gubun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_gubun.Items.AddRange(new object[] { "0 코스피", "1 코스닥" });
        this.input_gubun.SelectedIndex = 0;
        this.label_gubun1.Location = new System.Drawing.Point(650, 116);
        this.label_gubun1.Size = new System.Drawing.Size(111, 23);
        this.label_gubun1.Text = "금액수량구분";
        this.input_gubun1.Location = new System.Drawing.Point(761, 113);
        this.input_gubun1.Name = "input_gubun1";
        this.input_gubun1.Size = new System.Drawing.Size(130, 23);
        this.input_gubun1.TabIndex = 31;
        this.input_gubun1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_gubun1.Items.AddRange(new object[] { "0 금액", "1 수량" });
        this.input_gubun1.SelectedIndex = 0;
        this.label_gubun2.Location = new System.Drawing.Point(650, 145);
        this.label_gubun2.Size = new System.Drawing.Size(111, 23);
        this.label_gubun2.Text = "직전대비증감";
        this.input_gubun2.Location = new System.Drawing.Point(761, 142);
        this.input_gubun2.Name = "input_gubun2";
        this.input_gubun2.Size = new System.Drawing.Size(130, 23);
        this.input_gubun2.TabIndex = 32;
        this.input_gubun2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_gubun2.Items.AddRange(new object[] { "공백 (전문 기본값)", "0 미적용", "1 적용" });
        this.input_gubun2.SelectedIndex = 0;
        this.label_gubun3.Location = new System.Drawing.Point(650, 174);
        this.label_gubun3.Size = new System.Drawing.Size(111, 23);
        this.label_gubun3.Text = "전일구분";
        this.input_gubun3.Location = new System.Drawing.Point(761, 171);
        this.input_gubun3.Name = "input_gubun3";
        this.input_gubun3.Size = new System.Drawing.Size(130, 23);
        this.input_gubun3.TabIndex = 33;
        this.input_gubun3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_gubun3.Items.AddRange(new object[] { "0 당일", "1 전일" });
        this.input_gubun3.SelectedIndex = 0;
        this.label_tjjcode.Location = new System.Drawing.Point(900, 87);
        this.label_tjjcode.Size = new System.Drawing.Size(111, 23);
        this.label_tjjcode.Text = "투자자코드";
        this.input_tjjcode.Location = new System.Drawing.Point(1011, 84);
        this.input_tjjcode.Name = "input_tjjcode";
        this.input_tjjcode.Size = new System.Drawing.Size(130, 23);
        this.input_tjjcode.TabIndex = 34;
        this.input_tjjcode.MaxLength = 4;
        this.input_tjjcode.Text = "";
        this.label_date.Location = new System.Drawing.Point(900, 116);
        this.label_date.Size = new System.Drawing.Size(111, 23);
        this.label_date.Text = "일자 YYYYMMDD";
        this.input_date.Location = new System.Drawing.Point(1011, 113);
        this.input_date.Name = "input_date";
        this.input_date.Size = new System.Drawing.Size(130, 23);
        this.input_date.TabIndex = 35;
        this.input_date.MaxLength = 8;
        this.input_date.Text = "";
        this.label_time.Location = new System.Drawing.Point(900, 145);
        this.label_time.Size = new System.Drawing.Size(111, 23);
        this.label_time.Text = "시간 HHMMSS";
        this.input_time.Location = new System.Drawing.Point(1011, 142);
        this.input_time.Name = "input_time";
        this.input_time.Size = new System.Drawing.Size(130, 23);
        this.input_time.TabIndex = 36;
        this.input_time.MaxLength = 6;
        this.input_time.Text = "";
        this.column_time.Text = "시간";
        this.column_time.Width = 115;
        this.column_k200jisu.Text = "KP200";
        this.column_k200jisu.Width = 115;
        this.column_sign.Text = "대비구분";
        this.column_sign.Width = 115;
        this.column_change.Text = "대비";
        this.column_change.Width = 115;
        this.column_k200basis.Text = "BASIS";
        this.column_k200basis.Width = 115;
        this.column_tot3.Text = "전체순매수";
        this.column_tot3.Width = 115;
        this.column_tot1.Text = "전체매수";
        this.column_tot1.Width = 115;
        this.column_tot2.Text = "전체매도";
        this.column_tot2.Width = 115;
        this.column_cha3.Text = "차익순매수";
        this.column_cha3.Width = 115;
        this.column_cha1.Text = "차익매수";
        this.column_cha1.Width = 115;
        this.column_cha2.Text = "차익매도";
        this.column_cha2.Width = 115;
        this.column_bcha3.Text = "비차익순매수";
        this.column_bcha3.Width = 115;
        this.column_bcha1.Text = "비차익매수";
        this.column_bcha1.Width = 115;
        this.column_bcha2.Text = "비차익매도";
        this.column_bcha2.Width = 115;
        this.column_volume.Text = "거래량";
        this.column_volume.Width = 115;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_time,
            this.column_k200jisu,
            this.column_sign,
            this.column_change,
            this.column_k200basis,
            this.column_tot3,
            this.column_tot1,
            this.column_tot2,
            this.column_cha3,
            this.column_cha1,
            this.column_cha2,
            this.column_bcha3,
            this.column_bcha1,
            this.column_bcha2,
            this.column_volume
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
            this.fixedResult,
            this.label_gubun,
            this.input_gubun,
            this.label_gubun1,
            this.input_gubun1,
            this.label_gubun2,
            this.input_gubun2,
            this.label_gubun3,
            this.input_gubun3,
            this.label_tjjcode,
            this.input_tjjcode,
            this.label_date,
            this.input_date,
            this.label_time,
            this.input_time,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 시간대별 프로그램매매추이 (t2047)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
