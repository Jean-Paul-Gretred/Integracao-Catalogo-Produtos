namespace IntegraçãoCatalogo
{
    partial class FrmSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtLocalDb = new TextBox();
            txtCloudDb = new TextBox();
            txtFtpHost = new TextBox();
            txtFtpPort = new TextBox();
            txtFtpUser = new TextBox();
            txtFtpPass = new TextBox();
            txtFtpRemoteDir = new TextBox();
            txtFotosDir = new TextBox();
            btnSalvar = new Button();
            btnCancelar = new Button();
            btnEscolherPasta = new Button();
            btnTestarFtp = new Button();
            btnTestarSqlLocal = new Button();
            btnTestarSqlNuvem = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // txtLocalDb
            // 
            txtLocalDb.Location = new Point(248, 112);
            txtLocalDb.Name = "txtLocalDb";
            txtLocalDb.Size = new Size(246, 23);
            txtLocalDb.TabIndex = 0;
            // 
            // txtCloudDb
            // 
            txtCloudDb.Location = new Point(248, 141);
            txtCloudDb.Name = "txtCloudDb";
            txtCloudDb.Size = new Size(246, 23);
            txtCloudDb.TabIndex = 1;
            // 
            // txtFtpHost
            // 
            txtFtpHost.Location = new Point(248, 170);
            txtFtpHost.Name = "txtFtpHost";
            txtFtpHost.Size = new Size(246, 23);
            txtFtpHost.TabIndex = 2;
            // 
            // txtFtpPort
            // 
            txtFtpPort.Location = new Point(248, 199);
            txtFtpPort.Name = "txtFtpPort";
            txtFtpPort.Size = new Size(246, 23);
            txtFtpPort.TabIndex = 3;
            // 
            // txtFtpUser
            // 
            txtFtpUser.Location = new Point(248, 228);
            txtFtpUser.Name = "txtFtpUser";
            txtFtpUser.Size = new Size(246, 23);
            txtFtpUser.TabIndex = 4;
            // 
            // txtFtpPass
            // 
            txtFtpPass.Location = new Point(248, 257);
            txtFtpPass.Name = "txtFtpPass";
            txtFtpPass.Size = new Size(246, 23);
            txtFtpPass.TabIndex = 5;
            // 
            // txtFtpRemoteDir
            // 
            txtFtpRemoteDir.Location = new Point(248, 286);
            txtFtpRemoteDir.Name = "txtFtpRemoteDir";
            txtFtpRemoteDir.Size = new Size(246, 23);
            txtFtpRemoteDir.TabIndex = 6;
            // 
            // txtFotosDir
            // 
            txtFotosDir.Location = new Point(248, 315);
            txtFotosDir.Name = "txtFotosDir";
            txtFotosDir.Size = new Size(244, 23);
            txtFotosDir.TabIndex = 7;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(209, 374);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(109, 33);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(386, 373);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(108, 34);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnEscolherPasta
            // 
            btnEscolherPasta.Location = new Point(498, 314);
            btnEscolherPasta.Name = "btnEscolherPasta";
            btnEscolherPasta.Size = new Size(32, 23);
            btnEscolherPasta.TabIndex = 10;
            btnEscolherPasta.Text = "...";
            btnEscolherPasta.UseVisualStyleBackColor = true;
            btnEscolherPasta.Click += btnEscolherPasta_Click;
            // 
            // btnTestarFtp
            // 
            btnTestarFtp.Location = new Point(639, 86);
            btnTestarFtp.Name = "btnTestarFtp";
            btnTestarFtp.Size = new Size(129, 23);
            btnTestarFtp.TabIndex = 11;
            btnTestarFtp.Text = "Testar FTP";
            btnTestarFtp.UseVisualStyleBackColor = true;
            btnTestarFtp.Click += btnTestarFtp_Click;
            // 
            // btnTestarSqlLocal
            // 
            btnTestarSqlLocal.Location = new Point(639, 141);
            btnTestarSqlLocal.Name = "btnTestarSqlLocal";
            btnTestarSqlLocal.Size = new Size(129, 23);
            btnTestarSqlLocal.TabIndex = 12;
            btnTestarSqlLocal.Text = "Testar SQL local";
            btnTestarSqlLocal.UseVisualStyleBackColor = true;
            btnTestarSqlLocal.Click += btnTestarSqlLocal_Click;
            // 
            // btnTestarSqlNuvem
            // 
            btnTestarSqlNuvem.Location = new Point(639, 198);
            btnTestarSqlNuvem.Name = "btnTestarSqlNuvem";
            btnTestarSqlNuvem.Size = new Size(129, 23);
            btnTestarSqlNuvem.TabIndex = 13;
            btnTestarSqlNuvem.Text = "Testar SQL nuvem";
            btnTestarSqlNuvem.UseVisualStyleBackColor = true;
            btnTestarSqlNuvem.Click += btnTestarSqlNuvem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(90, 115);
            label1.Name = "label1";
            label1.Size = new Size(127, 15);
            label1.TabIndex = 14;
            label1.Text = "Conexão Banco Local :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 145);
            label2.Name = "label2";
            label2.Size = new Size(138, 15);
            label2.TabIndex = 15;
            label2.Text = "Conexão Banco Nuvem :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(126, 173);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 16;
            label3.Text = "FtpHost :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(126, 206);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 17;
            label4.Text = "FtpPort :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(123, 231);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 18;
            label5.Text = "FtpUsuario :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(126, 260);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 19;
            label6.Text = "FtpSenha :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(126, 289);
            label7.Name = "label7";
            label7.Size = new Size(76, 15);
            label7.TabIndex = 20;
            label7.Text = "FtpDiretorio :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(99, 318);
            label8.Name = "label8";
            label8.Size = new Size(118, 15);
            label8.TabIndex = 21;
            label8.Text = "Pasta de fotos Local :";
            // 
            // FrmSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnTestarSqlNuvem);
            Controls.Add(btnTestarSqlLocal);
            Controls.Add(btnTestarFtp);
            Controls.Add(btnEscolherPasta);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(txtFotosDir);
            Controls.Add(txtFtpRemoteDir);
            Controls.Add(txtFtpPass);
            Controls.Add(txtFtpUser);
            Controls.Add(txtFtpPort);
            Controls.Add(txtFtpHost);
            Controls.Add(txtCloudDb);
            Controls.Add(txtLocalDb);
            Name = "FrmSettings";
            Text = "FrmSettings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLocalDb;
        private TextBox txtCloudDb;
        private TextBox txtFtpHost;
        private TextBox txtFtpPort;
        private TextBox txtFtpUser;
        private TextBox txtFtpPass;
        private TextBox txtFtpRemoteDir;
        private TextBox txtFotosDir;
        private Button btnSalvar;
        private Button btnCancelar;
        private Button btnEscolherPasta;
        private Button btnTestarFtp;
        private Button btnTestarSqlLocal;
        private Button btnTestarSqlNuvem;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}