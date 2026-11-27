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
    private System.Windows.Forms.Label queryTitle;
    private System.Windows.Forms.Label accountNumberInputLabel;
    private System.Windows.Forms.TextBox accountNumberInput;
    private System.Windows.Forms.Label accountPasswordLabel;
    private System.Windows.Forms.TextBox accountPassword;
    private System.Windows.Forms.Label issueCodeLabel;
    private System.Windows.Forms.TextBox issueCode;
    private System.Windows.Forms.Label cursorLabel;
    private System.Windows.Forms.TextBox cursor;
    private System.Windows.Forms.Label exchangeLabel;
    private System.Windows.Forms.ComboBox exchange;
    private System.Windows.Forms.Button queryButton;
    private System.Windows.Forms.Label fixedLabel;
    private System.Windows.Forms.TextBox fixedCursor;
    private System.Windows.Forms.Label rowCount;
    private System.Windows.Forms.ListView quoteList;
    private System.Windows.Forms.ColumnHeader quoteColumn0;
    private System.Windows.Forms.ColumnHeader quoteColumn1;
    private System.Windows.Forms.ColumnHeader quoteColumn2;
    private System.Windows.Forms.ColumnHeader quoteColumn3;
    private System.Windows.Forms.ColumnHeader quoteColumn4;
    private System.Windows.Forms.ColumnHeader quoteColumn5;
    private System.Windows.Forms.ColumnHeader quoteColumn6;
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
        this.accountNumberInputLabel = new System.Windows.Forms.Label();
        this.accountNumberInput = new System.Windows.Forms.TextBox();
        this.accountPasswordLabel = new System.Windows.Forms.Label();
        this.accountPassword = new System.Windows.Forms.TextBox();
        this.issueCodeLabel = new System.Windows.Forms.Label();
        this.issueCode = new System.Windows.Forms.TextBox();
        this.cursorLabel = new System.Windows.Forms.Label();
        this.cursor = new System.Windows.Forms.TextBox();
        this.exchangeLabel = new System.Windows.Forms.Label();
        this.exchange = new System.Windows.Forms.ComboBox();
        this.queryButton = new System.Windows.Forms.Button();
        this.fixedLabel = new System.Windows.Forms.Label();
        this.fixedCursor = new System.Windows.Forms.TextBox();
        this.rowCount = new System.Windows.Forms.Label();
        this.quoteList = new System.Windows.Forms.ListView();
        this.quoteColumn0 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn1 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn2 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn3 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn4 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn5 = new System.Windows.Forms.ColumnHeader();
        this.quoteColumn6 = new System.Windows.Forms.ColumnHeader();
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

        this.resultsLabel.Location = new System.Drawing.Point(18, 413);
        this.resultsLabel.Name = "resultsLabel";
        this.resultsLabel.Size = new System.Drawing.Size(130, 22);
        this.resultsLabel.TabIndex = 23;
        this.resultsLabel.Text = "결과 메시지";

        this.resultLog.Location = new System.Drawing.Point(18, 437);
        this.resultLog.Name = "resultLog";
        this.resultLog.Size = new System.Drawing.Size(596, 72);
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
        this.queryTitle.Text = "주식잔고 조회 (d8311 / D)";

        this.accountNumberInputLabel.Location = new System.Drawing.Point(650, 52);
        this.accountNumberInputLabel.Name = "accountNumberInputLabel";
        this.accountNumberInputLabel.Size = new System.Drawing.Size(223, 22);
        this.accountNumberInputLabel.TabIndex = 26;
        this.accountNumberInputLabel.Text = "계좌번호 (accno)";

        this.accountNumberInput.Location = new System.Drawing.Point(875, 49);
        this.accountNumberInput.Name = "accountNumberInput";
        this.accountNumberInput.Size = new System.Drawing.Size(277, 23);
        this.accountNumberInput.TabIndex = 27;
        this.accountNumberInput.MaxLength = 11;

        this.accountPasswordLabel.Location = new System.Drawing.Point(650, 84);
        this.accountPasswordLabel.Name = "accountPasswordLabel";
        this.accountPasswordLabel.Size = new System.Drawing.Size(223, 22);
        this.accountPasswordLabel.TabIndex = 28;
        this.accountPasswordLabel.Text = "계좌 비밀번호 (passwd)";

        this.accountPassword.Location = new System.Drawing.Point(875, 81);
        this.accountPassword.Name = "accountPassword";
        this.accountPassword.Size = new System.Drawing.Size(277, 23);
        this.accountPassword.TabIndex = 29;
        this.accountPassword.MaxLength = 8;
        this.accountPassword.UseSystemPasswordChar = true;

        this.issueCodeLabel.Location = new System.Drawing.Point(650, 116);
        this.issueCodeLabel.Name = "issueCodeLabel";
        this.issueCodeLabel.Size = new System.Drawing.Size(223, 22);
        this.issueCodeLabel.TabIndex = 30;
        this.issueCodeLabel.Text = "종목번호 (expcode)";

        this.issueCode.Location = new System.Drawing.Point(875, 113);
        this.issueCode.Name = "issueCode";
        this.issueCode.Size = new System.Drawing.Size(277, 23);
        this.issueCode.TabIndex = 31;
        this.issueCode.MaxLength = 12;

        this.cursorLabel.Location = new System.Drawing.Point(650, 148);
        this.cursorLabel.Name = "cursorLabel";
        this.cursorLabel.Size = new System.Drawing.Size(223, 22);
        this.cursorLabel.TabIndex = 32;
        this.cursorLabel.Text = "연속 종목번호 (cts_expcode)";

        this.cursor.Location = new System.Drawing.Point(875, 145);
        this.cursor.Name = "cursor";
        this.cursor.Size = new System.Drawing.Size(277, 23);
        this.cursor.TabIndex = 33;
        this.cursor.MaxLength = 12;
        this.cursor.ReadOnly = true;
        this.cursor.TabStop = false;

        this.exchangeLabel.Location = new System.Drawing.Point(650, 180);
        this.exchangeLabel.Name = "exchangeLabel";
        this.exchangeLabel.Size = new System.Drawing.Size(223, 22);
        this.exchangeLabel.TabIndex = 34;
        this.exchangeLabel.Text = "거래소 (exchange: 1/2/3)";

        this.exchange.Location = new System.Drawing.Point(875, 177);
        this.exchange.Name = "exchange";
        this.exchange.Size = new System.Drawing.Size(277, 23);
        this.exchange.TabIndex = 35;
        this.exchange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.queryButton.Location = new System.Drawing.Point(875, 211);
        this.queryButton.Name = "queryButton";
        this.queryButton.Size = new System.Drawing.Size(120, 29);
        this.queryButton.TabIndex = 36;
        this.queryButton.Text = "처음 조회";
        this.queryButton.Enabled = false;

        this.fixedLabel.Location = new System.Drawing.Point(650, 251);
        this.fixedLabel.Name = "fixedLabel";
        this.fixedLabel.Size = new System.Drawing.Size(502, 22);
        this.fixedLabel.TabIndex = 37;
        this.fixedLabel.Text = "d8311OutBlock.cts_expcode";

        this.fixedCursor.Location = new System.Drawing.Point(650, 275);
        this.fixedCursor.Name = "fixedCursor";
        this.fixedCursor.Size = new System.Drawing.Size(502, 23);
        this.fixedCursor.TabIndex = 38;
        this.fixedCursor.ReadOnly = true;
        this.fixedCursor.TabStop = false;

        this.rowCount.Location = new System.Drawing.Point(650, 308);
        this.rowCount.Name = "rowCount";
        this.rowCount.Size = new System.Drawing.Size(502, 22);
        this.rowCount.TabIndex = 39;
        this.rowCount.Text = "d8311OutBlock1 — 레코드 수: 0";

        this.quoteList.Location = new System.Drawing.Point(650, 332);
        this.quoteList.Name = "quoteList";
        this.quoteList.Size = new System.Drawing.Size(502, 226);
        this.quoteList.TabIndex = 40;
        this.quoteList.View = System.Windows.Forms.View.Details;
        this.quoteList.FullRowSelect = true;
        this.quoteList.MultiSelect = false;
        this.quoteList.Scrollable = true;
        this.quoteList.UseCompatibleStateImageBehavior = false;
        this.quoteColumn0.Text = "번호";
        this.quoteColumn0.Width = 55;
        this.quoteColumn1.Text = "expcode";
        this.quoteColumn1.Width = 120;
        this.quoteColumn2.Text = "janqty";
        this.quoteColumn2.Width = 135;
        this.quoteColumn3.Text = "mdposqt";
        this.quoteColumn3.Width = 135;
        this.quoteColumn4.Text = "pamt";
        this.quoteColumn4.Width = 95;
        this.quoteColumn5.Text = "price";
        this.quoteColumn5.Width = 90;
        this.quoteColumn6.Text = "sunikrt";
        this.quoteColumn6.Width = 100;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.quoteColumn0,
            this.quoteColumn1,
            this.quoteColumn2,
            this.quoteColumn3,
            this.quoteColumn4,
            this.quoteColumn5,
            this.quoteColumn6
        });
        this.exchange.Items.AddRange(new object[] { "KRX (1)", "NXT (2)", "통합 (3)" });
        this.queryButton.Click += new System.EventHandler(this.QueryClick);
        this.queryTimer.Interval = 30000;
        this.queryTimer.Tick += new System.EventHandler(this.QueryTimeout);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoScroll = true;
        this.ClientSize = new System.Drawing.Size(1170, 576);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.serverLabel, this.development, this.production, this.hostLabel,
            this.host, this.portLabel, this.port, this.connectButton,
            this.disconnectButton, this.idLabel, this.loginId, this.passwordLabel,
            this.password, this.certificateLabel, this.certificate, this.loginButton,
            this.logoutButton, this.connectionLabel, this.connectionStatus, this.loginLabel,
            this.loginStatus, this.accountsLabel, this.accountList, this.resultsLabel,
            this.resultLog,
            this.queryTitle,
            this.accountNumberInputLabel,
            this.accountNumberInput,
            this.accountPasswordLabel,
            this.accountPassword,
            this.issueCodeLabel,
            this.issueCode,
            this.cursorLabel,
            this.cursor,
            this.exchangeLabel,
            this.exchange,
            this.queryButton,
            this.fixedLabel,
            this.fixedCursor,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 주식잔고 조회 (d8311 / D)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
