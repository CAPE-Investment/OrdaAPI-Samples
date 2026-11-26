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
    private System.Windows.Forms.Label symbolLabel;
    private System.Windows.Forms.TextBox symbol;
    private System.Windows.Forms.Label exchangeLabel;
    private System.Windows.Forms.ComboBox exchange;
    private System.Windows.Forms.Button queryButton;
    private System.Windows.Forms.Label requestedSymbolLabel;
    private System.Windows.Forms.TextBox requestedSymbol;
    private System.Windows.Forms.Label stockNameLabel;
    private System.Windows.Forms.TextBox stockName;
    private System.Windows.Forms.Label priceLabel;
    private System.Windows.Forms.TextBox price;
    private System.Windows.Forms.Label signLabel;
    private System.Windows.Forms.TextBox sign;
    private System.Windows.Forms.Label changeLabel;
    private System.Windows.Forms.TextBox change;
    private System.Windows.Forms.Label diffLabel;
    private System.Windows.Forms.TextBox diff;
    private System.Windows.Forms.Label volumeLabel;
    private System.Windows.Forms.TextBox volume;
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
        this.symbolLabel = new System.Windows.Forms.Label();
        this.symbol = new System.Windows.Forms.TextBox();
        this.exchangeLabel = new System.Windows.Forms.Label();
        this.exchange = new System.Windows.Forms.ComboBox();
        this.queryButton = new System.Windows.Forms.Button();
        this.requestedSymbolLabel = new System.Windows.Forms.Label();
        this.requestedSymbol = new System.Windows.Forms.TextBox();
        this.stockNameLabel = new System.Windows.Forms.Label();
        this.stockName = new System.Windows.Forms.TextBox();
        this.priceLabel = new System.Windows.Forms.Label();
        this.price = new System.Windows.Forms.TextBox();
        this.signLabel = new System.Windows.Forms.Label();
        this.sign = new System.Windows.Forms.TextBox();
        this.changeLabel = new System.Windows.Forms.Label();
        this.change = new System.Windows.Forms.TextBox();
        this.diffLabel = new System.Windows.Forms.Label();
        this.diff = new System.Windows.Forms.TextBox();
        this.volumeLabel = new System.Windows.Forms.Label();
        this.volume = new System.Windows.Forms.TextBox();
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

        this.queryTitle.Location = new System.Drawing.Point(18, 527);
        this.queryTitle.Name = "queryTitle";
        this.queryTitle.Size = new System.Drawing.Size(370, 22);
        this.queryTitle.TabIndex = 25;
        this.queryTitle.Text = "주식현재가 조회 (t1001)";

        this.symbolLabel.Location = new System.Drawing.Point(18, 559);
        this.symbolLabel.Name = "symbolLabel";
        this.symbolLabel.Size = new System.Drawing.Size(150, 22);
        this.symbolLabel.TabIndex = 26;
        this.symbolLabel.Text = "종목코드";

        this.symbol.Location = new System.Drawing.Point(165, 556);
        this.symbol.Name = "symbol";
        this.symbol.Size = new System.Drawing.Size(155, 23);
        this.symbol.TabIndex = 27;
        this.symbol.MaxLength = 6;

        this.exchangeLabel.Location = new System.Drawing.Point(18, 589);
        this.exchangeLabel.Name = "exchangeLabel";
        this.exchangeLabel.Size = new System.Drawing.Size(150, 22);
        this.exchangeLabel.TabIndex = 28;
        this.exchangeLabel.Text = "거래소구분";

        this.exchange.Location = new System.Drawing.Point(165, 586);
        this.exchange.Name = "exchange";
        this.exchange.Size = new System.Drawing.Size(155, 23);
        this.exchange.TabIndex = 29;
        this.exchange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.queryButton.Location = new System.Drawing.Point(509, 556);
        this.queryButton.Name = "queryButton";
        this.queryButton.Size = new System.Drawing.Size(105, 53);
        this.queryButton.TabIndex = 30;
        this.queryButton.Text = "조회";
        this.queryButton.Enabled = false;

        this.requestedSymbolLabel.Location = new System.Drawing.Point(18, 624);
        this.requestedSymbolLabel.Name = "requestedSymbolLabel";
        this.requestedSymbolLabel.Size = new System.Drawing.Size(145, 22);
        this.requestedSymbolLabel.TabIndex = 31;
        this.requestedSymbolLabel.Text = "요청 종목코드";

        this.requestedSymbol.Location = new System.Drawing.Point(165, 621);
        this.requestedSymbol.Name = "requestedSymbol";
        this.requestedSymbol.Size = new System.Drawing.Size(449, 23);
        this.requestedSymbol.TabIndex = 32;
        this.requestedSymbol.ReadOnly = true;
        this.requestedSymbol.TabStop = false;

        this.stockNameLabel.Location = new System.Drawing.Point(18, 652);
        this.stockNameLabel.Name = "stockNameLabel";
        this.stockNameLabel.Size = new System.Drawing.Size(145, 22);
        this.stockNameLabel.TabIndex = 33;
        this.stockNameLabel.Text = "종목명 (hname)";

        this.stockName.Location = new System.Drawing.Point(165, 649);
        this.stockName.Name = "stockName";
        this.stockName.Size = new System.Drawing.Size(449, 23);
        this.stockName.TabIndex = 34;
        this.stockName.ReadOnly = true;
        this.stockName.TabStop = false;

        this.priceLabel.Location = new System.Drawing.Point(18, 680);
        this.priceLabel.Name = "priceLabel";
        this.priceLabel.Size = new System.Drawing.Size(145, 22);
        this.priceLabel.TabIndex = 35;
        this.priceLabel.Text = "현재가 (price)";

        this.price.Location = new System.Drawing.Point(165, 677);
        this.price.Name = "price";
        this.price.Size = new System.Drawing.Size(449, 23);
        this.price.TabIndex = 36;
        this.price.ReadOnly = true;
        this.price.TabStop = false;

        this.signLabel.Location = new System.Drawing.Point(18, 708);
        this.signLabel.Name = "signLabel";
        this.signLabel.Size = new System.Drawing.Size(145, 22);
        this.signLabel.TabIndex = 37;
        this.signLabel.Text = "대비 구분 (sign)";

        this.sign.Location = new System.Drawing.Point(165, 705);
        this.sign.Name = "sign";
        this.sign.Size = new System.Drawing.Size(449, 23);
        this.sign.TabIndex = 38;
        this.sign.ReadOnly = true;
        this.sign.TabStop = false;

        this.changeLabel.Location = new System.Drawing.Point(18, 736);
        this.changeLabel.Name = "changeLabel";
        this.changeLabel.Size = new System.Drawing.Size(145, 22);
        this.changeLabel.TabIndex = 39;
        this.changeLabel.Text = "전일대비 (change)";

        this.change.Location = new System.Drawing.Point(165, 733);
        this.change.Name = "change";
        this.change.Size = new System.Drawing.Size(449, 23);
        this.change.TabIndex = 40;
        this.change.ReadOnly = true;
        this.change.TabStop = false;

        this.diffLabel.Location = new System.Drawing.Point(18, 764);
        this.diffLabel.Name = "diffLabel";
        this.diffLabel.Size = new System.Drawing.Size(145, 22);
        this.diffLabel.TabIndex = 41;
        this.diffLabel.Text = "등락률 (diff)";

        this.diff.Location = new System.Drawing.Point(165, 761);
        this.diff.Name = "diff";
        this.diff.Size = new System.Drawing.Size(449, 23);
        this.diff.TabIndex = 42;
        this.diff.ReadOnly = true;
        this.diff.TabStop = false;

        this.volumeLabel.Location = new System.Drawing.Point(18, 792);
        this.volumeLabel.Name = "volumeLabel";
        this.volumeLabel.Size = new System.Drawing.Size(145, 22);
        this.volumeLabel.TabIndex = 43;
        this.volumeLabel.Text = "거래량 (volume)";

        this.volume.Location = new System.Drawing.Point(165, 789);
        this.volume.Name = "volume";
        this.volume.Size = new System.Drawing.Size(449, 23);
        this.volume.TabIndex = 44;
        this.volume.ReadOnly = true;
        this.volume.TabStop = false;
        this.exchange.Items.AddRange(new object[] { "KRX (1)", "NXT (2)", "통합 (3)" });
        this.queryButton.Click += new System.EventHandler(this.QueryClick);
        this.queryTimer.Interval = 30000;
        this.queryTimer.Tick += new System.EventHandler(this.QueryTimeout);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoScroll = true;
        this.ClientSize = new System.Drawing.Size(632, 831);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.serverLabel, this.development, this.production, this.hostLabel,
            this.host, this.portLabel, this.port, this.connectButton,
            this.disconnectButton, this.idLabel, this.loginId, this.passwordLabel,
            this.password, this.certificateLabel, this.certificate, this.loginButton,
            this.logoutButton, this.connectionLabel, this.connectionStatus, this.loginLabel,
            this.loginStatus, this.accountsLabel, this.accountList, this.resultsLabel,
            this.resultLog,
            this.queryTitle,
            this.symbolLabel,
            this.symbol,
            this.exchangeLabel,
            this.exchange,
            this.queryButton,
            this.requestedSymbolLabel,
            this.requestedSymbol,
            this.stockNameLabel,
            this.stockName,
            this.priceLabel,
            this.price,
            this.signLabel,
            this.sign,
            this.changeLabel,
            this.change,
            this.diffLabel,
            this.diff,
            this.volumeLabel,
            this.volume
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 주식현재가 조회 예제 (t1001)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
