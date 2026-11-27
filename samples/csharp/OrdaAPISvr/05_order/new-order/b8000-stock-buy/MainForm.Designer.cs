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
    private System.Windows.Forms.Panel orderInputs;
    private System.Windows.Forms.Button orderButton;
    private System.Windows.Forms.Button prepareButton;
    private System.Windows.Forms.Label orderResultLabel;
    private System.Windows.Forms.TextBox orderLog;
    private System.Windows.Forms.Label input_reccntLabel;
    private System.Windows.Forms.TextBox input_reccnt;
    private System.Windows.Forms.Label input_accnoLabel;
    private System.Windows.Forms.TextBox input_accno;
    private System.Windows.Forms.Label input_passwdLabel;
    private System.Windows.Forms.TextBox input_passwd;
    private System.Windows.Forms.Label input_expcodeLabel;
    private System.Windows.Forms.TextBox input_expcode;
    private System.Windows.Forms.Label input_qtyLabel;
    private System.Windows.Forms.TextBox input_qty;
    private System.Windows.Forms.Label input_priceLabel;
    private System.Windows.Forms.TextBox input_price;
    private System.Windows.Forms.Label input_memegbLabel;
    private System.Windows.Forms.ComboBox input_memegb;
    private System.Windows.Forms.Label input_hogagbLabel;
    private System.Windows.Forms.ComboBox input_hogagb;
    private System.Windows.Forms.Label input_pgmtypeLabel;
    private System.Windows.Forms.TextBox input_pgmtype;
    private System.Windows.Forms.Label input_gongtypeLabel;
    private System.Windows.Forms.TextBox input_gongtype;
    private System.Windows.Forms.Label input_gonghogaLabel;
    private System.Windows.Forms.TextBox input_gonghoga;
    private System.Windows.Forms.Label input_tongsingbLabel;
    private System.Windows.Forms.TextBox input_tongsingb;
    private System.Windows.Forms.Label input_sinmemecodeLabel;
    private System.Windows.Forms.TextBox input_sinmemecode;
    private System.Windows.Forms.Label input_loandtLabel;
    private System.Windows.Forms.TextBox input_loandt;
    private System.Windows.Forms.Label input_memnumberLabel;
    private System.Windows.Forms.TextBox input_memnumber;
    private System.Windows.Forms.Label input_ordcondgbLabel;
    private System.Windows.Forms.TextBox input_ordcondgb;
    private System.Windows.Forms.Label input_stragbLabel;
    private System.Windows.Forms.TextBox input_stragb;
    private System.Windows.Forms.Label input_groupidLabel;
    private System.Windows.Forms.TextBox input_groupid;
    private System.Windows.Forms.Label input_ordernumLabel;
    private System.Windows.Forms.TextBox input_ordernum;
    private System.Windows.Forms.Label input_portnumLabel;
    private System.Windows.Forms.TextBox input_portnum;
    private System.Windows.Forms.Label input_basketnumLabel;
    private System.Windows.Forms.TextBox input_basketnum;
    private System.Windows.Forms.Label input_tranchnumLabel;
    private System.Windows.Forms.TextBox input_tranchnum;
    private System.Windows.Forms.Label input_itemnumLabel;
    private System.Windows.Forms.TextBox input_itemnum;
    private System.Windows.Forms.Label input_operordnumLabel;
    private System.Windows.Forms.TextBox input_operordnum;
    private System.Windows.Forms.Label input_flowsupgbLabel;
    private System.Windows.Forms.TextBox input_flowsupgb;
    private System.Windows.Forms.Label input_oppbuygbLabel;
    private System.Windows.Forms.TextBox input_oppbuygb;
    private System.Windows.Forms.Label input_TrgtOrdMktCodeLabel;
    private System.Windows.Forms.TextBox input_TrgtOrdMktCode;
    private System.Windows.Forms.Label input_TrsrstkStmtDocIDLabel;
    private System.Windows.Forms.TextBox input_TrsrstkStmtDocID;
    private System.Windows.Forms.Label input_CsgnFirmNoLabel;
    private System.Windows.Forms.TextBox input_CsgnFirmNo;
    private System.Windows.Forms.Label input_AlgoStrtgCodeLabel;
    private System.Windows.Forms.TextBox input_AlgoStrtgCode;
    private System.Windows.Forms.Label input_TrdrIDLabel;
    private System.Windows.Forms.TextBox input_TrdrID;
    private System.Windows.Forms.Label input_OrdGrpNoLabel;
    private System.Windows.Forms.TextBox input_OrdGrpNo;
    private System.Windows.Forms.Label input_SmpCodeLabel;
    private System.Windows.Forms.TextBox input_SmpCode;
    private System.Windows.Forms.Label input_CfdInvstrClssCodeLabel;
    private System.Windows.Forms.TextBox input_CfdInvstrClssCode;
    private System.Windows.Forms.Label input_CndiPrcLabel;
    private System.Windows.Forms.TextBox input_CndiPrc;
    private System.Windows.Forms.Label input_StslIDLabel;
    private System.Windows.Forms.TextBox input_StslID;
    private System.Windows.Forms.Label input_SorTrxMthdLabel;
    private System.Windows.Forms.TextBox input_SorTrxMthd;
    private System.Windows.Forms.Label input_PbAreaLabel;
    private System.Windows.Forms.TextBox input_PbArea;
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
        this.orderInputs = new System.Windows.Forms.Panel();
        this.orderButton = new System.Windows.Forms.Button();
        this.prepareButton = new System.Windows.Forms.Button();
        this.orderResultLabel = new System.Windows.Forms.Label();
        this.orderLog = new System.Windows.Forms.TextBox();
        this.input_reccntLabel = new System.Windows.Forms.Label();
        this.input_reccnt = new System.Windows.Forms.TextBox();
        this.input_accnoLabel = new System.Windows.Forms.Label();
        this.input_accno = new System.Windows.Forms.TextBox();
        this.input_passwdLabel = new System.Windows.Forms.Label();
        this.input_passwd = new System.Windows.Forms.TextBox();
        this.input_expcodeLabel = new System.Windows.Forms.Label();
        this.input_expcode = new System.Windows.Forms.TextBox();
        this.input_qtyLabel = new System.Windows.Forms.Label();
        this.input_qty = new System.Windows.Forms.TextBox();
        this.input_priceLabel = new System.Windows.Forms.Label();
        this.input_price = new System.Windows.Forms.TextBox();
        this.input_memegbLabel = new System.Windows.Forms.Label();
        this.input_memegb = new System.Windows.Forms.ComboBox();
        this.input_hogagbLabel = new System.Windows.Forms.Label();
        this.input_hogagb = new System.Windows.Forms.ComboBox();
        this.input_pgmtypeLabel = new System.Windows.Forms.Label();
        this.input_pgmtype = new System.Windows.Forms.TextBox();
        this.input_gongtypeLabel = new System.Windows.Forms.Label();
        this.input_gongtype = new System.Windows.Forms.TextBox();
        this.input_gonghogaLabel = new System.Windows.Forms.Label();
        this.input_gonghoga = new System.Windows.Forms.TextBox();
        this.input_tongsingbLabel = new System.Windows.Forms.Label();
        this.input_tongsingb = new System.Windows.Forms.TextBox();
        this.input_sinmemecodeLabel = new System.Windows.Forms.Label();
        this.input_sinmemecode = new System.Windows.Forms.TextBox();
        this.input_loandtLabel = new System.Windows.Forms.Label();
        this.input_loandt = new System.Windows.Forms.TextBox();
        this.input_memnumberLabel = new System.Windows.Forms.Label();
        this.input_memnumber = new System.Windows.Forms.TextBox();
        this.input_ordcondgbLabel = new System.Windows.Forms.Label();
        this.input_ordcondgb = new System.Windows.Forms.TextBox();
        this.input_stragbLabel = new System.Windows.Forms.Label();
        this.input_stragb = new System.Windows.Forms.TextBox();
        this.input_groupidLabel = new System.Windows.Forms.Label();
        this.input_groupid = new System.Windows.Forms.TextBox();
        this.input_ordernumLabel = new System.Windows.Forms.Label();
        this.input_ordernum = new System.Windows.Forms.TextBox();
        this.input_portnumLabel = new System.Windows.Forms.Label();
        this.input_portnum = new System.Windows.Forms.TextBox();
        this.input_basketnumLabel = new System.Windows.Forms.Label();
        this.input_basketnum = new System.Windows.Forms.TextBox();
        this.input_tranchnumLabel = new System.Windows.Forms.Label();
        this.input_tranchnum = new System.Windows.Forms.TextBox();
        this.input_itemnumLabel = new System.Windows.Forms.Label();
        this.input_itemnum = new System.Windows.Forms.TextBox();
        this.input_operordnumLabel = new System.Windows.Forms.Label();
        this.input_operordnum = new System.Windows.Forms.TextBox();
        this.input_flowsupgbLabel = new System.Windows.Forms.Label();
        this.input_flowsupgb = new System.Windows.Forms.TextBox();
        this.input_oppbuygbLabel = new System.Windows.Forms.Label();
        this.input_oppbuygb = new System.Windows.Forms.TextBox();
        this.input_TrgtOrdMktCodeLabel = new System.Windows.Forms.Label();
        this.input_TrgtOrdMktCode = new System.Windows.Forms.TextBox();
        this.input_TrsrstkStmtDocIDLabel = new System.Windows.Forms.Label();
        this.input_TrsrstkStmtDocID = new System.Windows.Forms.TextBox();
        this.input_CsgnFirmNoLabel = new System.Windows.Forms.Label();
        this.input_CsgnFirmNo = new System.Windows.Forms.TextBox();
        this.input_AlgoStrtgCodeLabel = new System.Windows.Forms.Label();
        this.input_AlgoStrtgCode = new System.Windows.Forms.TextBox();
        this.input_TrdrIDLabel = new System.Windows.Forms.Label();
        this.input_TrdrID = new System.Windows.Forms.TextBox();
        this.input_OrdGrpNoLabel = new System.Windows.Forms.Label();
        this.input_OrdGrpNo = new System.Windows.Forms.TextBox();
        this.input_SmpCodeLabel = new System.Windows.Forms.Label();
        this.input_SmpCode = new System.Windows.Forms.TextBox();
        this.input_CfdInvstrClssCodeLabel = new System.Windows.Forms.Label();
        this.input_CfdInvstrClssCode = new System.Windows.Forms.TextBox();
        this.input_CndiPrcLabel = new System.Windows.Forms.Label();
        this.input_CndiPrc = new System.Windows.Forms.TextBox();
        this.input_StslIDLabel = new System.Windows.Forms.Label();
        this.input_StslID = new System.Windows.Forms.TextBox();
        this.input_SorTrxMthdLabel = new System.Windows.Forms.Label();
        this.input_SorTrxMthd = new System.Windows.Forms.TextBox();
        this.input_PbAreaLabel = new System.Windows.Forms.Label();
        this.input_PbArea = new System.Windows.Forms.TextBox();
        this.queryTimer = new System.Windows.Forms.Timer(this.components);
        this.orderInputs.SuspendLayout();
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

        this.orderInputs.Location = new System.Drawing.Point(650, 18);
        this.orderInputs.Name = "orderInputs";
        this.orderInputs.Size = new System.Drawing.Size(518, 440);
        this.orderInputs.TabIndex = 25;
        this.orderInputs.AutoScroll = true;
        this.orderInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

        this.orderButton.Location = new System.Drawing.Point(650, 475);
        this.orderButton.Name = "orderButton";
        this.orderButton.Size = new System.Drawing.Size(140, 30);
        this.orderButton.TabIndex = 26;
        this.orderButton.Text = "주문 전송";
        this.orderButton.Enabled = false;

        this.prepareButton.Location = new System.Drawing.Point(808, 475);
        this.prepareButton.Name = "prepareButton";
        this.prepareButton.Size = new System.Drawing.Size(140, 30);
        this.prepareButton.TabIndex = 27;
        this.prepareButton.Text = "새 주문 준비";
        this.prepareButton.Enabled = false;

        this.orderResultLabel.Location = new System.Drawing.Point(650, 520);
        this.orderResultLabel.Name = "orderResultLabel";
        this.orderResultLabel.Size = new System.Drawing.Size(518, 22);
        this.orderResultLabel.TabIndex = 28;
        this.orderResultLabel.Text = "주문 응답 및 처리 로그 (비밀번호 제외)";

        this.orderLog.Location = new System.Drawing.Point(650, 548);
        this.orderLog.Name = "orderLog";
        this.orderLog.Size = new System.Drawing.Size(518, 228);
        this.orderLog.TabIndex = 29;
        this.orderLog.Multiline = true;
        this.orderLog.ReadOnly = true;
        this.orderLog.WordWrap = false;
        this.orderLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.orderLog.TabStop = false;

        this.input_reccntLabel.Location = new System.Drawing.Point(8, 10);
        this.input_reccntLabel.Name = "input_reccntLabel";
        this.input_reccntLabel.Size = new System.Drawing.Size(257, 22);
        this.input_reccntLabel.TabIndex = 0;
        this.input_reccntLabel.Text = "레코드갯수 (reccnt)";

        this.input_reccnt.Location = new System.Drawing.Point(269, 6);
        this.input_reccnt.Name = "input_reccnt";
        this.input_reccnt.Size = new System.Drawing.Size(225, 23);
        this.input_reccnt.TabIndex = 1;
        this.input_reccnt.MaxLength = 5;
        this.input_reccnt.Text = "00001";

        this.input_accnoLabel.Location = new System.Drawing.Point(8, 40);
        this.input_accnoLabel.Name = "input_accnoLabel";
        this.input_accnoLabel.Size = new System.Drawing.Size(257, 22);
        this.input_accnoLabel.TabIndex = 2;
        this.input_accnoLabel.Text = "계좌번호 (accno)";

        this.input_accno.Location = new System.Drawing.Point(269, 36);
        this.input_accno.Name = "input_accno";
        this.input_accno.Size = new System.Drawing.Size(225, 23);
        this.input_accno.TabIndex = 3;
        this.input_accno.MaxLength = 20;

        this.input_passwdLabel.Location = new System.Drawing.Point(8, 70);
        this.input_passwdLabel.Name = "input_passwdLabel";
        this.input_passwdLabel.Size = new System.Drawing.Size(257, 22);
        this.input_passwdLabel.TabIndex = 4;
        this.input_passwdLabel.Text = "계좌비밀번호 (passwd)";

        this.input_passwd.Location = new System.Drawing.Point(269, 66);
        this.input_passwd.Name = "input_passwd";
        this.input_passwd.Size = new System.Drawing.Size(225, 23);
        this.input_passwd.TabIndex = 5;
        this.input_passwd.MaxLength = 8;
        this.input_passwd.UseSystemPasswordChar = true;

        this.input_expcodeLabel.Location = new System.Drawing.Point(8, 100);
        this.input_expcodeLabel.Name = "input_expcodeLabel";
        this.input_expcodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_expcodeLabel.TabIndex = 6;
        this.input_expcodeLabel.Text = "종목번호 (expcode)";

        this.input_expcode.Location = new System.Drawing.Point(269, 96);
        this.input_expcode.Name = "input_expcode";
        this.input_expcode.Size = new System.Drawing.Size(225, 23);
        this.input_expcode.TabIndex = 7;
        this.input_expcode.MaxLength = 12;

        this.input_qtyLabel.Location = new System.Drawing.Point(8, 130);
        this.input_qtyLabel.Name = "input_qtyLabel";
        this.input_qtyLabel.Size = new System.Drawing.Size(257, 22);
        this.input_qtyLabel.TabIndex = 8;
        this.input_qtyLabel.Text = "주문수량 (qty)";

        this.input_qty.Location = new System.Drawing.Point(269, 126);
        this.input_qty.Name = "input_qty";
        this.input_qty.Size = new System.Drawing.Size(225, 23);
        this.input_qty.TabIndex = 9;
        this.input_qty.MaxLength = 16;

        this.input_priceLabel.Location = new System.Drawing.Point(8, 160);
        this.input_priceLabel.Name = "input_priceLabel";
        this.input_priceLabel.Size = new System.Drawing.Size(257, 22);
        this.input_priceLabel.TabIndex = 10;
        this.input_priceLabel.Text = "주문가 (price)";

        this.input_price.Location = new System.Drawing.Point(269, 156);
        this.input_price.Name = "input_price";
        this.input_price.Size = new System.Drawing.Size(225, 23);
        this.input_price.TabIndex = 11;
        this.input_price.MaxLength = 13;

        this.input_memegbLabel.Location = new System.Drawing.Point(8, 190);
        this.input_memegbLabel.Name = "input_memegbLabel";
        this.input_memegbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_memegbLabel.TabIndex = 12;
        this.input_memegbLabel.Text = "매매구분 (memegb)";

        this.input_memegb.Location = new System.Drawing.Point(269, 186);
        this.input_memegb.Name = "input_memegb";
        this.input_memegb.Size = new System.Drawing.Size(225, 23);
        this.input_memegb.TabIndex = 13;
        this.input_memegb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.input_hogagbLabel.Location = new System.Drawing.Point(8, 220);
        this.input_hogagbLabel.Name = "input_hogagbLabel";
        this.input_hogagbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_hogagbLabel.TabIndex = 14;
        this.input_hogagbLabel.Text = "호가유형코드 (hogagb)";

        this.input_hogagb.Location = new System.Drawing.Point(269, 216);
        this.input_hogagb.Name = "input_hogagb";
        this.input_hogagb.Size = new System.Drawing.Size(225, 23);
        this.input_hogagb.TabIndex = 15;
        this.input_hogagb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.input_pgmtypeLabel.Location = new System.Drawing.Point(8, 250);
        this.input_pgmtypeLabel.Name = "input_pgmtypeLabel";
        this.input_pgmtypeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_pgmtypeLabel.TabIndex = 16;
        this.input_pgmtypeLabel.Text = "프로그램호가유형코드 (pgmtype)";

        this.input_pgmtype.Location = new System.Drawing.Point(269, 246);
        this.input_pgmtype.Name = "input_pgmtype";
        this.input_pgmtype.Size = new System.Drawing.Size(225, 23);
        this.input_pgmtype.TabIndex = 17;
        this.input_pgmtype.MaxLength = 2;
        this.input_pgmtype.Text = "00";

        this.input_gongtypeLabel.Location = new System.Drawing.Point(8, 280);
        this.input_gongtypeLabel.Name = "input_gongtypeLabel";
        this.input_gongtypeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_gongtypeLabel.TabIndex = 18;
        this.input_gongtypeLabel.Text = "공매도가능여부 (gongtype)";

        this.input_gongtype.Location = new System.Drawing.Point(269, 276);
        this.input_gongtype.Name = "input_gongtype";
        this.input_gongtype.Size = new System.Drawing.Size(225, 23);
        this.input_gongtype.TabIndex = 19;
        this.input_gongtype.MaxLength = 1;
        this.input_gongtype.Text = "0";

        this.input_gonghogaLabel.Location = new System.Drawing.Point(8, 310);
        this.input_gonghogaLabel.Name = "input_gonghogaLabel";
        this.input_gonghogaLabel.Size = new System.Drawing.Size(257, 22);
        this.input_gonghogaLabel.TabIndex = 20;
        this.input_gonghogaLabel.Text = "공매도호가구분 (gonghoga)";

        this.input_gonghoga.Location = new System.Drawing.Point(269, 306);
        this.input_gonghoga.Name = "input_gonghoga";
        this.input_gonghoga.Size = new System.Drawing.Size(225, 23);
        this.input_gonghoga.TabIndex = 21;
        this.input_gonghoga.MaxLength = 1;
        this.input_gonghoga.Text = "0";

        this.input_tongsingbLabel.Location = new System.Drawing.Point(8, 340);
        this.input_tongsingbLabel.Name = "input_tongsingbLabel";
        this.input_tongsingbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_tongsingbLabel.TabIndex = 22;
        this.input_tongsingbLabel.Text = "통신매체코드 (tongsingb)";

        this.input_tongsingb.Location = new System.Drawing.Point(269, 336);
        this.input_tongsingb.Name = "input_tongsingb";
        this.input_tongsingb.Size = new System.Drawing.Size(225, 23);
        this.input_tongsingb.TabIndex = 23;
        this.input_tongsingb.MaxLength = 2;
        this.input_tongsingb.Text = "11";

        this.input_sinmemecodeLabel.Location = new System.Drawing.Point(8, 370);
        this.input_sinmemecodeLabel.Name = "input_sinmemecodeLabel";
        this.input_sinmemecodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_sinmemecodeLabel.TabIndex = 24;
        this.input_sinmemecodeLabel.Text = "신용거래코드 (sinmemecode)";

        this.input_sinmemecode.Location = new System.Drawing.Point(269, 366);
        this.input_sinmemecode.Name = "input_sinmemecode";
        this.input_sinmemecode.Size = new System.Drawing.Size(225, 23);
        this.input_sinmemecode.TabIndex = 25;
        this.input_sinmemecode.MaxLength = 3;
        this.input_sinmemecode.Text = "000";

        this.input_loandtLabel.Location = new System.Drawing.Point(8, 400);
        this.input_loandtLabel.Name = "input_loandtLabel";
        this.input_loandtLabel.Size = new System.Drawing.Size(257, 22);
        this.input_loandtLabel.TabIndex = 26;
        this.input_loandtLabel.Text = "대출일 (loandt)";

        this.input_loandt.Location = new System.Drawing.Point(269, 396);
        this.input_loandt.Name = "input_loandt";
        this.input_loandt.Size = new System.Drawing.Size(225, 23);
        this.input_loandt.TabIndex = 27;
        this.input_loandt.MaxLength = 8;
        this.input_loandt.Text = "00000000";

        this.input_memnumberLabel.Location = new System.Drawing.Point(8, 430);
        this.input_memnumberLabel.Name = "input_memnumberLabel";
        this.input_memnumberLabel.Size = new System.Drawing.Size(257, 22);
        this.input_memnumberLabel.TabIndex = 28;
        this.input_memnumberLabel.Text = "회원번호 (memnumber)";

        this.input_memnumber.Location = new System.Drawing.Point(269, 426);
        this.input_memnumber.Name = "input_memnumber";
        this.input_memnumber.Size = new System.Drawing.Size(225, 23);
        this.input_memnumber.TabIndex = 29;
        this.input_memnumber.MaxLength = 3;
        this.input_memnumber.Text = "   ";

        this.input_ordcondgbLabel.Location = new System.Drawing.Point(8, 460);
        this.input_ordcondgbLabel.Name = "input_ordcondgbLabel";
        this.input_ordcondgbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_ordcondgbLabel.TabIndex = 30;
        this.input_ordcondgbLabel.Text = "주문조건구분 (ordcondgb)";

        this.input_ordcondgb.Location = new System.Drawing.Point(269, 456);
        this.input_ordcondgb.Name = "input_ordcondgb";
        this.input_ordcondgb.Size = new System.Drawing.Size(225, 23);
        this.input_ordcondgb.TabIndex = 31;
        this.input_ordcondgb.MaxLength = 1;
        this.input_ordcondgb.Text = "0";

        this.input_stragbLabel.Location = new System.Drawing.Point(8, 490);
        this.input_stragbLabel.Name = "input_stragbLabel";
        this.input_stragbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_stragbLabel.TabIndex = 32;
        this.input_stragbLabel.Text = "전략코드 (stragb)";

        this.input_stragb.Location = new System.Drawing.Point(269, 486);
        this.input_stragb.Name = "input_stragb";
        this.input_stragb.Size = new System.Drawing.Size(225, 23);
        this.input_stragb.TabIndex = 33;
        this.input_stragb.MaxLength = 6;
        this.input_stragb.Text = "      ";

        this.input_groupidLabel.Location = new System.Drawing.Point(8, 520);
        this.input_groupidLabel.Name = "input_groupidLabel";
        this.input_groupidLabel.Size = new System.Drawing.Size(257, 22);
        this.input_groupidLabel.TabIndex = 34;
        this.input_groupidLabel.Text = "그룹ID (groupid)";

        this.input_groupid.Location = new System.Drawing.Point(269, 516);
        this.input_groupid.Name = "input_groupid";
        this.input_groupid.Size = new System.Drawing.Size(225, 23);
        this.input_groupid.TabIndex = 35;
        this.input_groupid.MaxLength = 20;
        this.input_groupid.Text = "                    ";

        this.input_ordernumLabel.Location = new System.Drawing.Point(8, 550);
        this.input_ordernumLabel.Name = "input_ordernumLabel";
        this.input_ordernumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_ordernumLabel.TabIndex = 36;
        this.input_ordernumLabel.Text = "주문회차 (ordernum)";

        this.input_ordernum.Location = new System.Drawing.Point(269, 546);
        this.input_ordernum.Name = "input_ordernum";
        this.input_ordernum.Size = new System.Drawing.Size(225, 23);
        this.input_ordernum.TabIndex = 37;
        this.input_ordernum.MaxLength = 10;
        this.input_ordernum.Text = "0000000000";

        this.input_portnumLabel.Location = new System.Drawing.Point(8, 580);
        this.input_portnumLabel.Name = "input_portnumLabel";
        this.input_portnumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_portnumLabel.TabIndex = 38;
        this.input_portnumLabel.Text = "포트폴리오번호 (portnum)";

        this.input_portnum.Location = new System.Drawing.Point(269, 576);
        this.input_portnum.Name = "input_portnum";
        this.input_portnum.Size = new System.Drawing.Size(225, 23);
        this.input_portnum.TabIndex = 39;
        this.input_portnum.MaxLength = 10;
        this.input_portnum.Text = "0000000000";

        this.input_basketnumLabel.Location = new System.Drawing.Point(8, 610);
        this.input_basketnumLabel.Name = "input_basketnumLabel";
        this.input_basketnumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_basketnumLabel.TabIndex = 40;
        this.input_basketnumLabel.Text = "바스켓번호 (basketnum)";

        this.input_basketnum.Location = new System.Drawing.Point(269, 606);
        this.input_basketnum.Name = "input_basketnum";
        this.input_basketnum.Size = new System.Drawing.Size(225, 23);
        this.input_basketnum.TabIndex = 41;
        this.input_basketnum.MaxLength = 10;
        this.input_basketnum.Text = "0000000000";

        this.input_tranchnumLabel.Location = new System.Drawing.Point(8, 640);
        this.input_tranchnumLabel.Name = "input_tranchnumLabel";
        this.input_tranchnumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_tranchnumLabel.TabIndex = 42;
        this.input_tranchnumLabel.Text = "트렌치번호 (tranchnum)";

        this.input_tranchnum.Location = new System.Drawing.Point(269, 636);
        this.input_tranchnum.Name = "input_tranchnum";
        this.input_tranchnum.Size = new System.Drawing.Size(225, 23);
        this.input_tranchnum.TabIndex = 43;
        this.input_tranchnum.MaxLength = 10;
        this.input_tranchnum.Text = "0000000000";

        this.input_itemnumLabel.Location = new System.Drawing.Point(8, 670);
        this.input_itemnumLabel.Name = "input_itemnumLabel";
        this.input_itemnumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_itemnumLabel.TabIndex = 44;
        this.input_itemnumLabel.Text = "아이템번호 (itemnum)";

        this.input_itemnum.Location = new System.Drawing.Point(269, 666);
        this.input_itemnum.Name = "input_itemnum";
        this.input_itemnum.Size = new System.Drawing.Size(225, 23);
        this.input_itemnum.TabIndex = 45;
        this.input_itemnum.MaxLength = 10;
        this.input_itemnum.Text = "0000000000";

        this.input_operordnumLabel.Location = new System.Drawing.Point(8, 700);
        this.input_operordnumLabel.Name = "input_operordnumLabel";
        this.input_operordnumLabel.Size = new System.Drawing.Size(257, 22);
        this.input_operordnumLabel.TabIndex = 46;
        this.input_operordnumLabel.Text = "운용지시번호 (operordnum)";

        this.input_operordnum.Location = new System.Drawing.Point(269, 696);
        this.input_operordnum.Name = "input_operordnum";
        this.input_operordnum.Size = new System.Drawing.Size(225, 23);
        this.input_operordnum.TabIndex = 47;
        this.input_operordnum.MaxLength = 12;
        this.input_operordnum.Text = "            ";

        this.input_flowsupgbLabel.Location = new System.Drawing.Point(8, 730);
        this.input_flowsupgbLabel.Name = "input_flowsupgbLabel";
        this.input_flowsupgbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_flowsupgbLabel.TabIndex = 48;
        this.input_flowsupgbLabel.Text = "유동성공급자여부 (flowsupgb)";

        this.input_flowsupgb.Location = new System.Drawing.Point(269, 726);
        this.input_flowsupgb.Name = "input_flowsupgb";
        this.input_flowsupgb.Size = new System.Drawing.Size(225, 23);
        this.input_flowsupgb.TabIndex = 49;
        this.input_flowsupgb.MaxLength = 1;
        this.input_flowsupgb.Text = "0";

        this.input_oppbuygbLabel.Location = new System.Drawing.Point(8, 760);
        this.input_oppbuygbLabel.Name = "input_oppbuygbLabel";
        this.input_oppbuygbLabel.Size = new System.Drawing.Size(257, 22);
        this.input_oppbuygbLabel.TabIndex = 50;
        this.input_oppbuygbLabel.Text = "반대매매구분 (oppbuygb)";

        this.input_oppbuygb.Location = new System.Drawing.Point(269, 756);
        this.input_oppbuygb.Name = "input_oppbuygb";
        this.input_oppbuygb.Size = new System.Drawing.Size(225, 23);
        this.input_oppbuygb.TabIndex = 51;
        this.input_oppbuygb.MaxLength = 1;
        this.input_oppbuygb.Text = "0";

        this.input_TrgtOrdMktCodeLabel.Location = new System.Drawing.Point(8, 790);
        this.input_TrgtOrdMktCodeLabel.Name = "input_TrgtOrdMktCodeLabel";
        this.input_TrgtOrdMktCodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_TrgtOrdMktCodeLabel.TabIndex = 52;
        this.input_TrgtOrdMktCodeLabel.Text = "목표주문시장코드 (TrgtOrdMktCode)";

        this.input_TrgtOrdMktCode.Location = new System.Drawing.Point(269, 786);
        this.input_TrgtOrdMktCode.Name = "input_TrgtOrdMktCode";
        this.input_TrgtOrdMktCode.Size = new System.Drawing.Size(225, 23);
        this.input_TrgtOrdMktCode.TabIndex = 53;
        this.input_TrgtOrdMktCode.MaxLength = 2;
        this.input_TrgtOrdMktCode.Text = "  ";

        this.input_TrsrstkStmtDocIDLabel.Location = new System.Drawing.Point(8, 820);
        this.input_TrsrstkStmtDocIDLabel.Name = "input_TrsrstkStmtDocIDLabel";
        this.input_TrsrstkStmtDocIDLabel.Size = new System.Drawing.Size(257, 22);
        this.input_TrsrstkStmtDocIDLabel.TabIndex = 54;
        this.input_TrsrstkStmtDocIDLabel.Text = "자사주신고서ID (TrsrstkStmtDocID)";

        this.input_TrsrstkStmtDocID.Location = new System.Drawing.Point(269, 816);
        this.input_TrsrstkStmtDocID.Name = "input_TrsrstkStmtDocID";
        this.input_TrsrstkStmtDocID.Size = new System.Drawing.Size(225, 23);
        this.input_TrsrstkStmtDocID.TabIndex = 55;
        this.input_TrsrstkStmtDocID.MaxLength = 5;
        this.input_TrsrstkStmtDocID.Text = "     ";

        this.input_CsgnFirmNoLabel.Location = new System.Drawing.Point(8, 850);
        this.input_CsgnFirmNoLabel.Name = "input_CsgnFirmNoLabel";
        this.input_CsgnFirmNoLabel.Size = new System.Drawing.Size(257, 22);
        this.input_CsgnFirmNoLabel.TabIndex = 56;
        this.input_CsgnFirmNoLabel.Text = "위탁사번호 (CsgnFirmNo)";

        this.input_CsgnFirmNo.Location = new System.Drawing.Point(269, 846);
        this.input_CsgnFirmNo.Name = "input_CsgnFirmNo";
        this.input_CsgnFirmNo.Size = new System.Drawing.Size(225, 23);
        this.input_CsgnFirmNo.TabIndex = 57;
        this.input_CsgnFirmNo.MaxLength = 5;
        this.input_CsgnFirmNo.Text = "     ";

        this.input_AlgoStrtgCodeLabel.Location = new System.Drawing.Point(8, 880);
        this.input_AlgoStrtgCodeLabel.Name = "input_AlgoStrtgCodeLabel";
        this.input_AlgoStrtgCodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_AlgoStrtgCodeLabel.TabIndex = 58;
        this.input_AlgoStrtgCodeLabel.Text = "알고리즘전략구분코드 (AlgoStrtgCode)";

        this.input_AlgoStrtgCode.Location = new System.Drawing.Point(269, 876);
        this.input_AlgoStrtgCode.Name = "input_AlgoStrtgCode";
        this.input_AlgoStrtgCode.Size = new System.Drawing.Size(225, 23);
        this.input_AlgoStrtgCode.TabIndex = 59;
        this.input_AlgoStrtgCode.MaxLength = 1;
        this.input_AlgoStrtgCode.Text = " ";

        this.input_TrdrIDLabel.Location = new System.Drawing.Point(8, 910);
        this.input_TrdrIDLabel.Name = "input_TrdrIDLabel";
        this.input_TrdrIDLabel.Size = new System.Drawing.Size(257, 22);
        this.input_TrdrIDLabel.TabIndex = 60;
        this.input_TrdrIDLabel.Text = "거래자ID (TrdrID)";

        this.input_TrdrID.Location = new System.Drawing.Point(269, 906);
        this.input_TrdrID.Name = "input_TrdrID";
        this.input_TrdrID.Size = new System.Drawing.Size(225, 23);
        this.input_TrdrID.TabIndex = 61;
        this.input_TrdrID.MaxLength = 6;
        this.input_TrdrID.Text = "      ";

        this.input_OrdGrpNoLabel.Location = new System.Drawing.Point(8, 940);
        this.input_OrdGrpNoLabel.Name = "input_OrdGrpNoLabel";
        this.input_OrdGrpNoLabel.Size = new System.Drawing.Size(257, 22);
        this.input_OrdGrpNoLabel.TabIndex = 62;
        this.input_OrdGrpNoLabel.Text = "호가그룹번호 (OrdGrpNo)";

        this.input_OrdGrpNo.Location = new System.Drawing.Point(269, 936);
        this.input_OrdGrpNo.Name = "input_OrdGrpNo";
        this.input_OrdGrpNo.Size = new System.Drawing.Size(225, 23);
        this.input_OrdGrpNo.TabIndex = 63;
        this.input_OrdGrpNo.MaxLength = 2;
        this.input_OrdGrpNo.Text = "  ";

        this.input_SmpCodeLabel.Location = new System.Drawing.Point(8, 970);
        this.input_SmpCodeLabel.Name = "input_SmpCodeLabel";
        this.input_SmpCodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_SmpCodeLabel.TabIndex = 64;
        this.input_SmpCodeLabel.Text = "자전거래방지코드 (SmpCode)";

        this.input_SmpCode.Location = new System.Drawing.Point(269, 966);
        this.input_SmpCode.Name = "input_SmpCode";
        this.input_SmpCode.Size = new System.Drawing.Size(225, 23);
        this.input_SmpCode.TabIndex = 65;
        this.input_SmpCode.MaxLength = 1;
        this.input_SmpCode.Text = " ";

        this.input_CfdInvstrClssCodeLabel.Location = new System.Drawing.Point(8, 1000);
        this.input_CfdInvstrClssCodeLabel.Name = "input_CfdInvstrClssCodeLabel";
        this.input_CfdInvstrClssCodeLabel.Size = new System.Drawing.Size(257, 22);
        this.input_CfdInvstrClssCodeLabel.TabIndex = 66;
        this.input_CfdInvstrClssCodeLabel.Text = "CFD투자자분류코드 (CfdInvstrClssCode)";

        this.input_CfdInvstrClssCode.Location = new System.Drawing.Point(269, 996);
        this.input_CfdInvstrClssCode.Name = "input_CfdInvstrClssCode";
        this.input_CfdInvstrClssCode.Size = new System.Drawing.Size(225, 23);
        this.input_CfdInvstrClssCode.TabIndex = 67;
        this.input_CfdInvstrClssCode.MaxLength = 4;
        this.input_CfdInvstrClssCode.Text = "    ";

        this.input_CndiPrcLabel.Location = new System.Drawing.Point(8, 1030);
        this.input_CndiPrcLabel.Name = "input_CndiPrcLabel";
        this.input_CndiPrcLabel.Size = new System.Drawing.Size(257, 22);
        this.input_CndiPrcLabel.TabIndex = 68;
        this.input_CndiPrcLabel.Text = "조건가격 (CndiPrc)";

        this.input_CndiPrc.Location = new System.Drawing.Point(269, 1026);
        this.input_CndiPrc.Name = "input_CndiPrc";
        this.input_CndiPrc.Size = new System.Drawing.Size(225, 23);
        this.input_CndiPrc.TabIndex = 69;
        this.input_CndiPrc.MaxLength = 13;
        this.input_CndiPrc.Text = "0000000000.00";

        this.input_StslIDLabel.Location = new System.Drawing.Point(8, 1060);
        this.input_StslIDLabel.Name = "input_StslIDLabel";
        this.input_StslIDLabel.Size = new System.Drawing.Size(257, 22);
        this.input_StslIDLabel.TabIndex = 70;
        this.input_StslIDLabel.Text = "공매도ID (StslID)";

        this.input_StslID.Location = new System.Drawing.Point(269, 1056);
        this.input_StslID.Name = "input_StslID";
        this.input_StslID.Size = new System.Drawing.Size(225, 23);
        this.input_StslID.TabIndex = 71;
        this.input_StslID.MaxLength = 10;
        this.input_StslID.Text = "          ";

        this.input_SorTrxMthdLabel.Location = new System.Drawing.Point(8, 1090);
        this.input_SorTrxMthdLabel.Name = "input_SorTrxMthdLabel";
        this.input_SorTrxMthdLabel.Size = new System.Drawing.Size(257, 22);
        this.input_SorTrxMthdLabel.TabIndex = 72;
        this.input_SorTrxMthdLabel.Text = "SOR처리방법 (SorTrxMthd)";

        this.input_SorTrxMthd.Location = new System.Drawing.Point(269, 1086);
        this.input_SorTrxMthd.Name = "input_SorTrxMthd";
        this.input_SorTrxMthd.Size = new System.Drawing.Size(225, 23);
        this.input_SorTrxMthd.TabIndex = 73;
        this.input_SorTrxMthd.MaxLength = 40;
        this.input_SorTrxMthd.Text = "                                        ";

        this.input_PbAreaLabel.Location = new System.Drawing.Point(8, 1120);
        this.input_PbAreaLabel.Name = "input_PbAreaLabel";
        this.input_PbAreaLabel.Size = new System.Drawing.Size(257, 22);
        this.input_PbAreaLabel.TabIndex = 74;
        this.input_PbAreaLabel.Text = "PowerBASE내부영역 (PbArea)";

        this.input_PbArea.Location = new System.Drawing.Point(269, 1116);
        this.input_PbArea.Name = "input_PbArea";
        this.input_PbArea.Size = new System.Drawing.Size(225, 23);
        this.input_PbArea.TabIndex = 75;
        this.input_PbArea.MaxLength = 50;
        this.input_PbArea.Text = "                                                  ";
        this.input_PbArea.ReadOnly = true;
        this.orderInputs.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.input_reccntLabel,
            this.input_reccnt,
            this.input_accnoLabel,
            this.input_accno,
            this.input_passwdLabel,
            this.input_passwd,
            this.input_expcodeLabel,
            this.input_expcode,
            this.input_qtyLabel,
            this.input_qty,
            this.input_priceLabel,
            this.input_price,
            this.input_memegbLabel,
            this.input_memegb,
            this.input_hogagbLabel,
            this.input_hogagb,
            this.input_pgmtypeLabel,
            this.input_pgmtype,
            this.input_gongtypeLabel,
            this.input_gongtype,
            this.input_gonghogaLabel,
            this.input_gonghoga,
            this.input_tongsingbLabel,
            this.input_tongsingb,
            this.input_sinmemecodeLabel,
            this.input_sinmemecode,
            this.input_loandtLabel,
            this.input_loandt,
            this.input_memnumberLabel,
            this.input_memnumber,
            this.input_ordcondgbLabel,
            this.input_ordcondgb,
            this.input_stragbLabel,
            this.input_stragb,
            this.input_groupidLabel,
            this.input_groupid,
            this.input_ordernumLabel,
            this.input_ordernum,
            this.input_portnumLabel,
            this.input_portnum,
            this.input_basketnumLabel,
            this.input_basketnum,
            this.input_tranchnumLabel,
            this.input_tranchnum,
            this.input_itemnumLabel,
            this.input_itemnum,
            this.input_operordnumLabel,
            this.input_operordnum,
            this.input_flowsupgbLabel,
            this.input_flowsupgb,
            this.input_oppbuygbLabel,
            this.input_oppbuygb,
            this.input_TrgtOrdMktCodeLabel,
            this.input_TrgtOrdMktCode,
            this.input_TrsrstkStmtDocIDLabel,
            this.input_TrsrstkStmtDocID,
            this.input_CsgnFirmNoLabel,
            this.input_CsgnFirmNo,
            this.input_AlgoStrtgCodeLabel,
            this.input_AlgoStrtgCode,
            this.input_TrdrIDLabel,
            this.input_TrdrID,
            this.input_OrdGrpNoLabel,
            this.input_OrdGrpNo,
            this.input_SmpCodeLabel,
            this.input_SmpCode,
            this.input_CfdInvstrClssCodeLabel,
            this.input_CfdInvstrClssCode,
            this.input_CndiPrcLabel,
            this.input_CndiPrc,
            this.input_StslIDLabel,
            this.input_StslID,
            this.input_SorTrxMthdLabel,
            this.input_SorTrxMthd,
            this.input_PbAreaLabel,
            this.input_PbArea
        });
        this.input_memegb.Items.AddRange(new object[] { "매도 (1)", "매수 (2)" });
        this.input_hogagb.Items.AddRange(new object[] { "지정가 (00)", "시장가 (03)", "최유리지정가 (06)", "최우선지정가 (07)" });
        this.orderButton.Click += new System.EventHandler(this.OrderClick);
        this.prepareButton.Click += new System.EventHandler(this.PrepareClick);
        this.queryTimer.Interval = 30000;
        this.queryTimer.Tick += new System.EventHandler(this.OrderTimeout);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoScroll = true;
        this.ClientSize = new System.Drawing.Size(1186, 794);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.serverLabel, this.development, this.production, this.hostLabel,
            this.host, this.portLabel, this.port, this.connectButton,
            this.disconnectButton, this.idLabel, this.loginId, this.passwordLabel,
            this.password, this.certificateLabel, this.certificate, this.loginButton,
            this.logoutButton, this.connectionLabel, this.connectionStatus, this.loginLabel,
            this.loginStatus, this.accountsLabel, this.accountList, this.resultsLabel,
            this.resultLog,
            this.orderInputs,
            this.orderButton,
            this.prepareButton,
            this.orderResultLabel,
            this.orderLog
        });
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "OrdaAPISvr 현물매수주문 (b8000 / B)";
        this.orderInputs.ResumeLayout(false);
        this.orderInputs.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
