namespace HL7Simulator;

partial class WinMain
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpConnection = new GroupBox();
        btnStopServer = new Button();
        btnStartServer = new Button();
        txtPort = new TextBox();
        txtIpAddress = new TextBox();
        lblPort = new Label();
        lblIpAddress = new Label();
        tabFrames = new TabControl();
        tbpFrame1 = new TabPage();
        btnRenameTab1 = new Button();
        btnSendFrame1 = new Button();
        txtFrame1 = new TextBox();
        tbpFrame2 = new TabPage();
        btnRenameTab2 = new Button();
        btnSendFrame2 = new Button();
        txtFrame2 = new TextBox();
        tbpFrame3 = new TabPage();
        btnRenameTab3 = new Button();
        btnSendFrame3 = new Button();
        txtFrame3 = new TextBox();
        tbpFrame4 = new TabPage();
        btnRenameTab4 = new Button();
        btnSendFrame4 = new Button();
        txtFrame4 = new TextBox();
        grpLog = new GroupBox();
        btnClearLog = new Button();
        txtLog = new TextBox();
        grpConnection.SuspendLayout();
        tabFrames.SuspendLayout();
        tbpFrame1.SuspendLayout();
        tbpFrame2.SuspendLayout();
        tbpFrame3.SuspendLayout();
        tbpFrame4.SuspendLayout();
        grpLog.SuspendLayout();
        SuspendLayout();
        //
        // grpConnection
        //
        grpConnection.Controls.Add(btnStopServer);
        grpConnection.Controls.Add(btnStartServer);
        grpConnection.Controls.Add(txtPort);
        grpConnection.Controls.Add(txtIpAddress);
        grpConnection.Controls.Add(lblPort);
        grpConnection.Controls.Add(lblIpAddress);
        grpConnection.Location = new Point(12, 12);
        grpConnection.Name = "grpConnection";
        grpConnection.Size = new Size(1160, 80);
        grpConnection.TabIndex = 0;
        grpConnection.TabStop = false;
        grpConnection.Text = "Paramètres de connexion";
        //
        // btnStopServer
        //
        btnStopServer.Enabled = false;
        btnStopServer.Location = new Point(930, 25);
        btnStopServer.Name = "btnStopServer";
        btnStopServer.Size = new Size(210, 35);
        btnStopServer.TabIndex = 5;
        btnStopServer.Text = "Arrêter le serveur";
        btnStopServer.UseVisualStyleBackColor = true;
        btnStopServer.Click += BtnStopServer_Click;
        //
        // btnStartServer
        //
        btnStartServer.Location = new Point(700, 25);
        btnStartServer.Name = "btnStartServer";
        btnStartServer.Size = new Size(210, 35);
        btnStartServer.TabIndex = 4;
        btnStartServer.Text = "Démarrer le serveur";
        btnStartServer.UseVisualStyleBackColor = true;
        btnStartServer.Click += BtnStartServer_Click;
        //
        // txtPort
        //
        txtPort.Location = new Point(450, 30);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(200, 27);
        txtPort.TabIndex = 3;
        //
        // txtIpAddress
        //
        txtIpAddress.Location = new Point(120, 30);
        txtIpAddress.Name = "txtIpAddress";
        txtIpAddress.Size = new Size(200, 27);
        txtIpAddress.TabIndex = 1;
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(360, 33);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(44, 20);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port :";
        //
        // lblIpAddress
        //
        lblIpAddress.AutoSize = true;
        lblIpAddress.Location = new Point(20, 33);
        lblIpAddress.Name = "lblIpAddress";
        lblIpAddress.Size = new Size(85, 20);
        lblIpAddress.TabIndex = 0;
        lblIpAddress.Text = "Adresse IP :";
        //
        // tabFrames
        //
        tabFrames.Controls.Add(tbpFrame1);
        tabFrames.Controls.Add(tbpFrame2);
        tabFrames.Controls.Add(tbpFrame3);
        tabFrames.Controls.Add(tbpFrame4);
        tabFrames.Location = new Point(12, 98);
        tabFrames.Name = "tabFrames";
        tabFrames.SelectedIndex = 0;
        tabFrames.Size = new Size(1160, 380);
        tabFrames.TabIndex = 1;
        //
        // tbpFrame1
        //
        tbpFrame1.Controls.Add(btnRenameTab1);
        tbpFrame1.Controls.Add(btnSendFrame1);
        tbpFrame1.Controls.Add(txtFrame1);
        tbpFrame1.Location = new Point(4, 29);
        tbpFrame1.Name = "tbpFrame1";
        tbpFrame1.Padding = new Padding(3);
        tbpFrame1.Size = new Size(1152, 347);
        tbpFrame1.TabIndex = 0;
        tbpFrame1.Text = "Trame 1";
        tbpFrame1.UseVisualStyleBackColor = true;
        //
        // btnRenameTab1
        //
        btnRenameTab1.Location = new Point(936, 306);
        btnRenameTab1.Name = "btnRenameTab1";
        btnRenameTab1.Size = new Size(200, 30);
        btnRenameTab1.TabIndex = 2;
        btnRenameTab1.Text = "Renommer l'onglet";
        btnRenameTab1.UseVisualStyleBackColor = true;
        btnRenameTab1.Click += BtnRenameTab1_Click;
        //
        // btnSendFrame1
        //
        btnSendFrame1.Enabled = false;
        btnSendFrame1.Location = new Point(716, 306);
        btnSendFrame1.Name = "btnSendFrame1";
        btnSendFrame1.Size = new Size(200, 30);
        btnSendFrame1.TabIndex = 1;
        btnSendFrame1.Text = "Envoyer cette trame";
        btnSendFrame1.UseVisualStyleBackColor = true;
        btnSendFrame1.Click += BtnSendFrame1_Click;
        //
        // txtFrame1
        //
        txtFrame1.AcceptsReturn = true;
        txtFrame1.Font = new Font("Consolas", 9F);
        txtFrame1.Location = new Point(15, 15);
        txtFrame1.Multiline = true;
        txtFrame1.Name = "txtFrame1";
        txtFrame1.ScrollBars = ScrollBars.Both;
        txtFrame1.Size = new Size(1121, 280);
        txtFrame1.TabIndex = 0;
        txtFrame1.WordWrap = false;
        txtFrame1.TextChanged += TxtFrame_TextChanged;
        //
        // tbpFrame2
        //
        tbpFrame2.Controls.Add(btnRenameTab2);
        tbpFrame2.Controls.Add(btnSendFrame2);
        tbpFrame2.Controls.Add(txtFrame2);
        tbpFrame2.Location = new Point(4, 29);
        tbpFrame2.Name = "tbpFrame2";
        tbpFrame2.Padding = new Padding(3);
        tbpFrame2.Size = new Size(1152, 347);
        tbpFrame2.TabIndex = 1;
        tbpFrame2.Text = "Trame 2";
        tbpFrame2.UseVisualStyleBackColor = true;
        //
        // btnRenameTab2
        //
        btnRenameTab2.Location = new Point(936, 306);
        btnRenameTab2.Name = "btnRenameTab2";
        btnRenameTab2.Size = new Size(200, 30);
        btnRenameTab2.TabIndex = 2;
        btnRenameTab2.Text = "Renommer l'onglet";
        btnRenameTab2.UseVisualStyleBackColor = true;
        btnRenameTab2.Click += BtnRenameTab2_Click;
        //
        // btnSendFrame2
        //
        btnSendFrame2.Enabled = false;
        btnSendFrame2.Location = new Point(716, 306);
        btnSendFrame2.Name = "btnSendFrame2";
        btnSendFrame2.Size = new Size(200, 30);
        btnSendFrame2.TabIndex = 1;
        btnSendFrame2.Text = "Envoyer cette trame";
        btnSendFrame2.UseVisualStyleBackColor = true;
        btnSendFrame2.Click += BtnSendFrame2_Click;
        //
        // txtFrame2
        //
        txtFrame2.AcceptsReturn = true;
        txtFrame2.Font = new Font("Consolas", 9F);
        txtFrame2.Location = new Point(15, 15);
        txtFrame2.Multiline = true;
        txtFrame2.Name = "txtFrame2";
        txtFrame2.ScrollBars = ScrollBars.Both;
        txtFrame2.Size = new Size(1121, 280);
        txtFrame2.TabIndex = 0;
        txtFrame2.WordWrap = false;
        txtFrame2.TextChanged += TxtFrame_TextChanged;
        //
        // tbpFrame3
        //
        tbpFrame3.Controls.Add(btnRenameTab3);
        tbpFrame3.Controls.Add(btnSendFrame3);
        tbpFrame3.Controls.Add(txtFrame3);
        tbpFrame3.Location = new Point(4, 29);
        tbpFrame3.Name = "tbpFrame3";
        tbpFrame3.Padding = new Padding(3);
        tbpFrame3.Size = new Size(1152, 347);
        tbpFrame3.TabIndex = 2;
        tbpFrame3.Text = "Trame 3";
        tbpFrame3.UseVisualStyleBackColor = true;
        //
        // btnRenameTab3
        //
        btnRenameTab3.Location = new Point(936, 306);
        btnRenameTab3.Name = "btnRenameTab3";
        btnRenameTab3.Size = new Size(200, 30);
        btnRenameTab3.TabIndex = 2;
        btnRenameTab3.Text = "Renommer l'onglet";
        btnRenameTab3.UseVisualStyleBackColor = true;
        btnRenameTab3.Click += BtnRenameTab3_Click;
        //
        // btnSendFrame3
        //
        btnSendFrame3.Enabled = false;
        btnSendFrame3.Location = new Point(716, 306);
        btnSendFrame3.Name = "btnSendFrame3";
        btnSendFrame3.Size = new Size(200, 30);
        btnSendFrame3.TabIndex = 1;
        btnSendFrame3.Text = "Envoyer cette trame";
        btnSendFrame3.UseVisualStyleBackColor = true;
        btnSendFrame3.Click += BtnSendFrame3_Click;
        //
        // txtFrame3
        //
        txtFrame3.AcceptsReturn = true;
        txtFrame3.Font = new Font("Consolas", 9F);
        txtFrame3.Location = new Point(15, 15);
        txtFrame3.Multiline = true;
        txtFrame3.Name = "txtFrame3";
        txtFrame3.ScrollBars = ScrollBars.Both;
        txtFrame3.Size = new Size(1121, 280);
        txtFrame3.TabIndex = 0;
        txtFrame3.WordWrap = false;
        txtFrame3.TextChanged += TxtFrame_TextChanged;
        //
        // tbpFrame4
        //
        tbpFrame4.Controls.Add(btnRenameTab4);
        tbpFrame4.Controls.Add(btnSendFrame4);
        tbpFrame4.Controls.Add(txtFrame4);
        tbpFrame4.Location = new Point(4, 29);
        tbpFrame4.Name = "tbpFrame4";
        tbpFrame4.Padding = new Padding(3);
        tbpFrame4.Size = new Size(1152, 347);
        tbpFrame4.TabIndex = 3;
        tbpFrame4.Text = "Trame 4";
        tbpFrame4.UseVisualStyleBackColor = true;
        //
        // btnRenameTab4
        //
        btnRenameTab4.Location = new Point(936, 306);
        btnRenameTab4.Name = "btnRenameTab4";
        btnRenameTab4.Size = new Size(200, 30);
        btnRenameTab4.TabIndex = 2;
        btnRenameTab4.Text = "Renommer l'onglet";
        btnRenameTab4.UseVisualStyleBackColor = true;
        btnRenameTab4.Click += BtnRenameTab4_Click;
        //
        // btnSendFrame4
        //
        btnSendFrame4.Enabled = false;
        btnSendFrame4.Location = new Point(716, 306);
        btnSendFrame4.Name = "btnSendFrame4";
        btnSendFrame4.Size = new Size(200, 30);
        btnSendFrame4.TabIndex = 1;
        btnSendFrame4.Text = "Envoyer cette trame";
        btnSendFrame4.UseVisualStyleBackColor = true;
        btnSendFrame4.Click += BtnSendFrame4_Click;
        //
        // txtFrame4
        //
        txtFrame4.AcceptsReturn = true;
        txtFrame4.Font = new Font("Consolas", 9F);
        txtFrame4.Location = new Point(15, 15);
        txtFrame4.Multiline = true;
        txtFrame4.Name = "txtFrame4";
        txtFrame4.ScrollBars = ScrollBars.Both;
        txtFrame4.Size = new Size(1121, 280);
        txtFrame4.TabIndex = 0;
        txtFrame4.WordWrap = false;
        txtFrame4.TextChanged += TxtFrame_TextChanged;
        //
        // grpLog
        //
        grpLog.Controls.Add(btnClearLog);
        grpLog.Controls.Add(txtLog);
        grpLog.Location = new Point(12, 484);
        grpLog.Name = "grpLog";
        grpLog.Size = new Size(1160, 260);
        grpLog.TabIndex = 2;
        grpLog.TabStop = false;
        grpLog.Text = "Journal des messages";
        //
        // btnClearLog
        //
        btnClearLog.Location = new Point(930, 215);
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Size = new Size(210, 30);
        btnClearLog.TabIndex = 1;
        btnClearLog.Text = "Effacer le journal";
        btnClearLog.UseVisualStyleBackColor = true;
        btnClearLog.Click += BtnClearLog_Click;
        //
        // txtLog
        //
        txtLog.BackColor = Color.White;
        txtLog.Font = new Font("Consolas", 9F);
        txtLog.Location = new Point(20, 25);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Both;
        txtLog.Size = new Size(1120, 180);
        txtLog.TabIndex = 0;
        txtLog.WordWrap = false;
        //
        // WinMain
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 756);
        Controls.Add(grpLog);
        Controls.Add(tabFrames);
        Controls.Add(grpConnection);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "WinMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Simulateur HL7 Serveur";
        FormClosing += WinMain_FormClosing;
        Load += WinMain_Load;
        grpConnection.ResumeLayout(false);
        grpConnection.PerformLayout();
        tabFrames.ResumeLayout(false);
        tbpFrame1.ResumeLayout(false);
        tbpFrame1.PerformLayout();
        tbpFrame2.ResumeLayout(false);
        tbpFrame2.PerformLayout();
        tbpFrame3.ResumeLayout(false);
        tbpFrame3.PerformLayout();
        tbpFrame4.ResumeLayout(false);
        tbpFrame4.PerformLayout();
        grpLog.ResumeLayout(false);
        grpLog.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpConnection;
    private Label lblIpAddress;
    private Label lblPort;
    private TextBox txtIpAddress;
    private TextBox txtPort;
    private Button btnStartServer;
    private Button btnStopServer;
    private TabControl tabFrames;
    private TabPage tbpFrame1;
    private TabPage tbpFrame2;
    private TabPage tbpFrame3;
    private TabPage tbpFrame4;
    private TextBox txtFrame1;
    private TextBox txtFrame2;
    private TextBox txtFrame3;
    private TextBox txtFrame4;
    private Button btnSendFrame1;
    private Button btnSendFrame2;
    private Button btnSendFrame3;
    private Button btnSendFrame4;
    private Button btnRenameTab1;
    private Button btnRenameTab2;
    private Button btnRenameTab3;
    private Button btnRenameTab4;
    private GroupBox grpLog;
    private TextBox txtLog;
    private Button btnClearLog;
}
