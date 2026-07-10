using System;
using System.Data;
using System.IO;
using System.Net;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FluentFTP;

namespace IntegraçãoCatalogo
{
    public partial class FrmSettings : Form
    {
        public FrmSettings()
        {
            InitializeComponent();
            this.Load += FrmSettings_Load;
            
            btnCancelar.Click += (s, e) => this.Close();
           
        }

        private void FrmSettings_Load(object sender, EventArgs e)
        {
            // Carrega valores atuais como "placeholders" (Text)
            txtLocalDb.Text = Properties.Settings.Default.LocalDb;
            txtCloudDb.Text = Properties.Settings.Default.CloudDb;
            txtFtpHost.Text = Properties.Settings.Default.FtpHost;
            txtFtpPort.Text = Properties.Settings.Default.FtpPort.ToString();
            txtFtpUser.Text = Properties.Settings.Default.FtpUser;
            txtFtpPass.Text = Properties.Settings.Default.FtpPass;
            txtFtpRemoteDir.Text = Properties.Settings.Default.FtpRemoteDir;
            txtFotosDir.Text = Properties.Settings.Default.FotosDir;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Valida porta
            if (!int.TryParse(txtFtpPort.Text.Trim(), out var porta) || porta <= 0)
            {
                MessageBox.Show("Informe uma porta FTP válida (ex.: 21).");
                txtFtpPort.Focus(); return;
            }

            bool mudou = false;

            void SetIfChanged(ref bool flag, string novo, Func<string> atual, Action<string> set)
            {
                if (!string.Equals(novo, atual(), StringComparison.Ordinal)) { set(novo); flag = true; }
            }

            void SetIfChangedInt(ref bool flag, int novo, Func<int> atual, Action<int> set)
            {
                if (novo != atual()) { set(novo); flag = true; }
            }

            SetIfChanged(ref mudou, txtLocalDb.Text, () => Properties.Settings.Default.LocalDb, v => Properties.Settings.Default.LocalDb = v);
            SetIfChanged(ref mudou, txtCloudDb.Text, () => Properties.Settings.Default.CloudDb, v => Properties.Settings.Default.CloudDb = v);
            SetIfChanged(ref mudou, txtFtpHost.Text, () => Properties.Settings.Default.FtpHost, v => Properties.Settings.Default.FtpHost = v);
            SetIfChangedInt(ref mudou, porta, () => Properties.Settings.Default.FtpPort, v => Properties.Settings.Default.FtpPort = v);
            SetIfChanged(ref mudou, txtFtpUser.Text, () => Properties.Settings.Default.FtpUser, v => Properties.Settings.Default.FtpUser = v);
            SetIfChanged(ref mudou, txtFtpPass.Text, () => Properties.Settings.Default.FtpPass, v => Properties.Settings.Default.FtpPass = v);
            SetIfChanged(ref mudou, txtFtpRemoteDir.Text, () => Properties.Settings.Default.FtpRemoteDir, v => Properties.Settings.Default.FtpRemoteDir = v);
            SetIfChanged(ref mudou, txtFotosDir.Text, () => Properties.Settings.Default.FotosDir, v => Properties.Settings.Default.FotosDir = v);

            if (mudou)
            {
                Properties.Settings.Default.Save();
                this.DialogResult = DialogResult.OK;   // <- adiciona isso
                this.Close();
                MessageBox.Show("Configurações salvas.");
            }
            else
            {
                MessageBox.Show("Nada foi alterado.");
            }
        }

        private void btnEscolherPasta_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.Description = "Selecione a pasta local das fotos";
            if (Directory.Exists(txtFotosDir.Text)) dlg.SelectedPath = txtFotosDir.Text;
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtFotosDir.Text = dlg.SelectedPath;
            }
        }

        private void btnTestarFtp_Click(object sender, EventArgs e)
        {
            try
            {
                var cfg = new FtpConfig
                {
                    EncryptionMode = FtpEncryptionMode.None,
                    DataConnectionType = FtpDataConnectionType.AutoPassive
                };
                using var cli = new FtpClient(txtFtpHost.Text.Trim(), int.Parse(txtFtpPort.Text.Trim()), cfg, null);
                cli.Credentials = new NetworkCredential(txtFtpUser.Text.Trim(), txtFtpPass.Text);
                cli.Connect();

                string dir = txtFtpRemoteDir.Text.Trim().TrimEnd('/');
                if (!string.IsNullOrEmpty(dir)) cli.CreateDirectory(dir, true);

                // lista só pra validar
                cli.GetListing(dir.Length == 0 ? "/" : dir);

                cli.Disconnect();
                MessageBox.Show("Conexão FTP OK.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha no FTP: " + ex.Message);
            }
        }

        private void btnTestarSqlLocal_Click(object sender, EventArgs e)
        {
            try
            {
                using var cn = new SqlConnection(txtLocalDb.Text);
                cn.Open();
                using var cmd = new SqlCommand("SELECT 1", cn);
                cmd.ExecuteScalar();
                MessageBox.Show("Conexão SQL LOCAL OK.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha SQL LOCAL: " + ex.Message);
            }
        }

        private void btnTestarSqlNuvem_Click(object sender, EventArgs e)
        {
            try
            {
                using var cn = new SqlConnection(txtCloudDb.Text);
                cn.Open();
                using var cmd = new SqlCommand("SELECT 1", cn);
                cmd.ExecuteScalar();
                MessageBox.Show("Conexão SQL NUVEM OK.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha SQL NUVEM: " + ex.Message);
            }
        }
    }
}
