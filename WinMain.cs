namespace HL7Simulator;

public partial class WinMain : Form
{
    private readonly HL7Server m_server;
    private Configuration m_config;

    public WinMain()
    {
        InitializeComponent();
        m_server = new HL7Server();
        m_config = new Configuration();

        // Abonnement aux événements du serveur
        m_server.MessageReceived += OnMessageReceived;
        m_server.LogMessage += OnLogMessage;
        m_server.ErrorOccurred += OnErrorOccurred;
    }

    private void WinMain_Load(object sender, EventArgs e)
    {
        // Charger la configuration
        m_config = Configuration.Load();

        // Appliquer la configuration aux contrôles
        txtIpAddress.Text = m_config.IpAddress;
        txtPort.Text = m_config.Port.ToString();
        txtFrame1.Text = m_config.Frame1;
        txtFrame2.Text = m_config.Frame2;
        txtFrame3.Text = m_config.Frame3;
        txtFrame4.Text = m_config.Frame4;

        // Charger les noms des onglets
        tbpFrame1.Text = string.IsNullOrWhiteSpace(m_config.TabName1) ? "Trame 1" : m_config.TabName1;
        tbpFrame2.Text = string.IsNullOrWhiteSpace(m_config.TabName2) ? "Trame 2" : m_config.TabName2;
        tbpFrame3.Text = string.IsNullOrWhiteSpace(m_config.TabName3) ? "Trame 3" : m_config.TabName3;
        tbpFrame4.Text = string.IsNullOrWhiteSpace(m_config.TabName4) ? "Trame 4" : m_config.TabName4;

        LogToUI("Application démarrée. Configurez les paramètres et démarrez le serveur.");
    }

    private async void BtnStartServer_Click(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(txtPort.Text, out int intPort))
            {
                MessageBox.Show("Le port doit être un nombre valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnStartServer.Enabled = false;
            txtIpAddress.Enabled = false;
            txtPort.Enabled = false;

            await m_server.StartAsync(txtIpAddress.Text, intPort);

            btnStopServer.Enabled = true;
            btnSendFrame1.Enabled = true;
            btnSendFrame2.Enabled = true;
            btnSendFrame3.Enabled = true;
            btnSendFrame4.Enabled = true;

            // Sauvegarder la configuration
            SaveConfiguration();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du démarrage du serveur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnStartServer.Enabled = true;
            txtIpAddress.Enabled = true;
            txtPort.Enabled = true;
        }
    }

    private void BtnStopServer_Click(object sender, EventArgs e)
    {
        m_server.Stop();

        btnStartServer.Enabled = true;
        btnStopServer.Enabled = false;
        txtIpAddress.Enabled = true;
        txtPort.Enabled = true;
        btnSendFrame1.Enabled = false;
        btnSendFrame2.Enabled = false;
        btnSendFrame3.Enabled = false;
        btnSendFrame4.Enabled = false;
    }

    private async void BtnSendFrame1_Click(object sender, EventArgs e)
    {
        await SendFrameAsync(txtFrame1.Text, tbpFrame1.Text);
    }

    private async void BtnSendFrame2_Click(object sender, EventArgs e)
    {
        await SendFrameAsync(txtFrame2.Text, tbpFrame2.Text);
    }

    private async void BtnSendFrame3_Click(object sender, EventArgs e)
    {
        await SendFrameAsync(txtFrame3.Text, tbpFrame3.Text);
    }

    private async void BtnSendFrame4_Click(object sender, EventArgs e)
    {
        await SendFrameAsync(txtFrame4.Text, tbpFrame4.Text);
    }

    private async Task SendFrameAsync(string strFrame, string strFrameName)
    {
        if (string.IsNullOrWhiteSpace(strFrame))
        {
            MessageBox.Show($"{strFrameName} est vide.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // Corriger le problème des LF inutiles : remplacer \r\n par \r
            string strCleanedFrame = strFrame.Replace("\r\n", "\r").Replace("\n", "\r");
            await m_server.BroadcastMessageAsync(strCleanedFrame);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'envoi de {strFrameName}: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnClearLog_Click(object sender, EventArgs e)
    {
        txtLog.Clear();
    }

    private void TxtFrame_TextChanged(object sender, EventArgs e)
    {
        // Sauvegarder automatiquement quand les trames changent
        SaveConfiguration();
    }

    private void BtnRenameTab1_Click(object sender, EventArgs e)
    {
        RenameTab(tbpFrame1, 1);
    }

    private void BtnRenameTab2_Click(object sender, EventArgs e)
    {
        RenameTab(tbpFrame2, 2);
    }

    private void BtnRenameTab3_Click(object sender, EventArgs e)
    {
        RenameTab(tbpFrame3, 3);
    }

    private void BtnRenameTab4_Click(object sender, EventArgs e)
    {
        RenameTab(tbpFrame4, 4);
    }

    private void RenameTab(TabPage tbpTab, int intTabNumber)
    {
        string strCurrentName = tbpTab.Text;
        string strNewName = Microsoft.VisualBasic.Interaction.InputBox(
            $"Entrez le nouveau nom pour l'onglet :",
            "Renommer l'onglet",
            strCurrentName);

        if (!string.IsNullOrWhiteSpace(strNewName))
        {
            tbpTab.Text = strNewName;
            SaveConfiguration();
        }
    }

    private void SaveConfiguration()
    {
        m_config.IpAddress = txtIpAddress.Text;
        if (int.TryParse(txtPort.Text, out int intPort))
        {
            m_config.Port = intPort;
        }
        m_config.Frame1 = txtFrame1.Text;
        m_config.Frame2 = txtFrame2.Text;
        m_config.Frame3 = txtFrame3.Text;
        m_config.Frame4 = txtFrame4.Text;

        m_config.TabName1 = tbpFrame1.Text;
        m_config.TabName2 = tbpFrame2.Text;
        m_config.TabName3 = tbpFrame3.Text;
        m_config.TabName4 = tbpFrame4.Text;

        m_config.Save();
    }

    private void OnMessageReceived(string strMessage)
    {
        LogToUI(strMessage);
    }

    private void OnLogMessage(string strMessage)
    {
        LogToUI(strMessage);
    }

    private void OnErrorOccurred(string strError)
    {
        LogToUI($"[ERREUR] {strError}");
    }

    private void LogToUI(string strMessage)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => LogToUI(strMessage)));
            return;
        }

        txtLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {strMessage}\r\n");
        txtLog.SelectionStart = txtLog.Text.Length;
        txtLog.ScrollToCaret();
    }

    private void WinMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (m_server.IsRunning)
        {
            m_server.Stop();
        }

        SaveConfiguration();
    }
}
