partial class MainForm
{
    private System.Windows.Forms.TextBox fixedResult;
    private System.Windows.Forms.Label label_accno;
    private System.Windows.Forms.TextBox input_accno;
    private System.Windows.Forms.Label label_passwd;
    private System.Windows.Forms.TextBox input_passwd;
    private System.Windows.Forms.Label label_expcode;
    private System.Windows.Forms.TextBox input_expcode;
    private System.Windows.Forms.Label label_chegb;
    private System.Windows.Forms.ComboBox input_chegb;
    private System.Windows.Forms.Label label_sortgb;
    private System.Windows.Forms.ComboBox input_sortgb;
    private System.Windows.Forms.ColumnHeader column_ordno;
    private System.Windows.Forms.ColumnHeader column_orgordno;
    private System.Windows.Forms.ColumnHeader column_medosu;
    private System.Windows.Forms.ColumnHeader column_ordgb;
    private System.Windows.Forms.ColumnHeader column_qty;
    private System.Windows.Forms.ColumnHeader column_price;
    private System.Windows.Forms.ColumnHeader column_cheqty;
    private System.Windows.Forms.ColumnHeader column_cheprice;
    private System.Windows.Forms.ColumnHeader column_ordrem;
    private System.Windows.Forms.ColumnHeader column_status;
    private System.Windows.Forms.ColumnHeader column_ordtime;
    private System.Windows.Forms.ColumnHeader column_ordermtd;
    private System.Windows.Forms.ColumnHeader column_expcode;
    private System.Windows.Forms.ColumnHeader column_rtcode;
    private System.Windows.Forms.ColumnHeader column_sysprocseq;
    private System.Windows.Forms.ColumnHeader column_hogatype;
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
        this.label_accno = new System.Windows.Forms.Label();
        this.input_accno = new System.Windows.Forms.TextBox();
        this.label_passwd = new System.Windows.Forms.Label();
        this.input_passwd = new System.Windows.Forms.TextBox();
        this.label_expcode = new System.Windows.Forms.Label();
        this.input_expcode = new System.Windows.Forms.TextBox();
        this.label_chegb = new System.Windows.Forms.Label();
        this.input_chegb = new System.Windows.Forms.ComboBox();
        this.label_sortgb = new System.Windows.Forms.Label();
        this.input_sortgb = new System.Windows.Forms.ComboBox();
        this.column_ordno = new System.Windows.Forms.ColumnHeader();
        this.column_orgordno = new System.Windows.Forms.ColumnHeader();
        this.column_medosu = new System.Windows.Forms.ColumnHeader();
        this.column_ordgb = new System.Windows.Forms.ColumnHeader();
        this.column_qty = new System.Windows.Forms.ColumnHeader();
        this.column_price = new System.Windows.Forms.ColumnHeader();
        this.column_cheqty = new System.Windows.Forms.ColumnHeader();
        this.column_cheprice = new System.Windows.Forms.ColumnHeader();
        this.column_ordrem = new System.Windows.Forms.ColumnHeader();
        this.column_status = new System.Windows.Forms.ColumnHeader();
        this.column_ordtime = new System.Windows.Forms.ColumnHeader();
        this.column_ordermtd = new System.Windows.Forms.ColumnHeader();
        this.column_expcode = new System.Windows.Forms.ColumnHeader();
        this.column_rtcode = new System.Windows.Forms.ColumnHeader();
        this.column_sysprocseq = new System.Windows.Forms.ColumnHeader();
        this.column_hogatype = new System.Windows.Forms.ColumnHeader();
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
        this.queryTitle.Text = "선물/옵션 체결/미체결 (d8812)";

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



        this.label_accno.Location = new System.Drawing.Point(650, 51);
        this.label_accno.Size = new System.Drawing.Size(130, 22);
        this.label_accno.Text = "계좌번호 (accno)";
        this.input_accno.Location = new System.Drawing.Point(780, 48);
        this.input_accno.Name = "input_accno";
        this.input_accno.Size = new System.Drawing.Size(190, 23);
        this.input_accno.TabIndex = 30;
        this.input_accno.MaxLength = 11;

        this.label_passwd.Location = new System.Drawing.Point(650, 80);
        this.label_passwd.Size = new System.Drawing.Size(130, 22);
        this.label_passwd.Text = "비밀번호 (passwd)";
        this.input_passwd.Location = new System.Drawing.Point(780, 77);
        this.input_passwd.Name = "input_passwd";
        this.input_passwd.Size = new System.Drawing.Size(190, 23);
        this.input_passwd.TabIndex = 31;
        this.input_passwd.MaxLength = 8;
        this.input_passwd.UseSystemPasswordChar = true;

        this.label_expcode.Location = new System.Drawing.Point(650, 109);
        this.label_expcode.Size = new System.Drawing.Size(130, 22);
        this.label_expcode.Text = "종목번호 (expcode)";
        this.input_expcode.Location = new System.Drawing.Point(780, 106);
        this.input_expcode.Name = "input_expcode";
        this.input_expcode.Size = new System.Drawing.Size(190, 23);
        this.input_expcode.TabIndex = 32;
        this.input_expcode.MaxLength = 8;

        this.label_chegb.Location = new System.Drawing.Point(650, 138);
        this.label_chegb.Size = new System.Drawing.Size(130, 22);
        this.label_chegb.Text = "체결구분 (chegb)";
        this.input_chegb.Location = new System.Drawing.Point(780, 135);
        this.input_chegb.Name = "input_chegb";
        this.input_chegb.Size = new System.Drawing.Size(190, 23);
        this.input_chegb.TabIndex = 33;
        this.input_chegb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_chegb.Items.AddRange(new object[] { "0 전체", "1 체결", "2 미체결" });
        this.input_chegb.SelectedIndex = 0;

        this.label_sortgb.Location = new System.Drawing.Point(650, 167);
        this.label_sortgb.Size = new System.Drawing.Size(130, 22);
        this.label_sortgb.Text = "정렬순서 (sortgb)";
        this.input_sortgb.Location = new System.Drawing.Point(780, 164);
        this.input_sortgb.Name = "input_sortgb";
        this.input_sortgb.Size = new System.Drawing.Size(190, 23);
        this.input_sortgb.TabIndex = 34;
        this.input_sortgb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.input_sortgb.Items.AddRange(new object[] { "1 역순", "2 순" });
        this.input_sortgb.SelectedIndex = 1;
        this.fixedResult.Location = new System.Drawing.Point(650, 256);
        this.fixedResult.Name = "fixedResult";
        this.fixedResult.Size = new System.Drawing.Size(502, 88);
        this.fixedResult.Multiline = true;
        this.fixedResult.ReadOnly = true;
        this.fixedResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.fixedResult.TabStop = false;

        this.column_ordno.Text = "주문번호 (ordno)";
        this.column_ordno.Width = 130;
        this.column_orgordno.Text = "원주문번호 (orgordno)";
        this.column_orgordno.Width = 130;
        this.column_medosu.Text = "구분 (medosu)";
        this.column_medosu.Width = 130;
        this.column_ordgb.Text = "유형 (ordgb)";
        this.column_ordgb.Width = 130;
        this.column_qty.Text = "주문수량 (qty)";
        this.column_qty.Width = 130;
        this.column_price.Text = "주문가격 (price)";
        this.column_price.Width = 130;
        this.column_cheqty.Text = "체결수량 (cheqty)";
        this.column_cheqty.Width = 130;
        this.column_cheprice.Text = "체결가격 (cheprice)";
        this.column_cheprice.Width = 130;
        this.column_ordrem.Text = "미체결잔량 (ordrem)";
        this.column_ordrem.Width = 130;
        this.column_status.Text = "상태 (status)";
        this.column_status.Width = 130;
        this.column_ordtime.Text = "주문시간 (ordtime)";
        this.column_ordtime.Width = 130;
        this.column_ordermtd.Text = "주문매체 (ordermtd)";
        this.column_ordermtd.Width = 130;
        this.column_expcode.Text = "종목번호 (expcode)";
        this.column_expcode.Width = 130;
        this.column_rtcode.Text = "사유코드 (rtcode)";
        this.column_rtcode.Width = 130;
        this.column_sysprocseq.Text = "처리순번 (sysprocseq)";
        this.column_sysprocseq.Width = 130;
        this.column_hogatype.Text = "호가타입 (hogatype)";
        this.column_hogatype.Width = 130;
        this.quoteList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_ordno,
            this.column_orgordno,
            this.column_medosu,
            this.column_ordgb,
            this.column_qty,
            this.column_price,
            this.column_cheqty,
            this.column_cheprice,
            this.column_ordrem,
            this.column_status,
            this.column_ordtime,
            this.column_ordermtd,
            this.column_expcode,
            this.column_rtcode,
            this.column_sysprocseq,
            this.column_hogatype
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
            this.label_accno,
            this.input_accno,
            this.label_passwd,
            this.input_passwd,
            this.label_expcode,
            this.input_expcode,
            this.label_chegb,
            this.input_chegb,
            this.label_sortgb,
            this.input_sortgb,
            this.queryTitle,
            this.queryButton,
            this.rowCount,
            this.quoteList
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 선물/옵션 체결/미체결 (d8812)";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
