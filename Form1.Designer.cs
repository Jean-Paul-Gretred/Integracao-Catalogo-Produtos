namespace IntegraçãoCatalogo
{
    partial class Form1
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
            lblServidor = new Label();
            txtPasta = new TextBox();
            progressBar1 = new ProgressBar();
            btn_Foto = new Button();
            btn_prod = new Button();
            btnConfig = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblServidor
            // 
            lblServidor.AutoSize = true;
            lblServidor.Location = new Point(12, 426);
            lblServidor.Name = "lblServidor";
            lblServidor.Size = new Size(50, 15);
            lblServidor.TabIndex = 0;
            lblServidor.Text = "Servidor";
            // 
            // txtPasta
            // 
            txtPasta.Location = new Point(241, 35);
            txtPasta.Name = "txtPasta";
            txtPasta.Size = new Size(401, 23);
            txtPasta.TabIndex = 1;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(139, 230);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(458, 23);
            progressBar1.TabIndex = 2;
            // 
            // btn_Foto
            // 
            btn_Foto.Location = new Point(139, 113);
            btn_Foto.Name = "btn_Foto";
            btn_Foto.Size = new Size(172, 34);
            btn_Foto.TabIndex = 3;
            btn_Foto.Text = "Enviar Fotos";
            btn_Foto.UseVisualStyleBackColor = true;
            btn_Foto.Click += btnEnviarFotos_Click;
            // 
            // btn_prod
            // 
            btn_prod.Location = new Point(422, 113);
            btn_prod.Name = "btn_prod";
            btn_prod.Size = new Size(175, 33);
            btn_prod.TabIndex = 4;
            btn_prod.Text = "Enviar Produtos";
            btn_prod.UseVisualStyleBackColor = true;
            btn_prod.Click += btnEnviarProdutos_Click;
            // 
            // btnConfig
            // 
            btnConfig.Location = new Point(620, 389);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(135, 29);
            btnConfig.TabIndex = 5;
            btnConfig.Text = "Configurações";
            btnConfig.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(97, 38);
            label2.Name = "label2";
            label2.Size = new Size(138, 15);
            label2.TabIndex = 6;
            label2.Text = "Caminho Pasta de Fotos:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(btnConfig);
            Controls.Add(btn_prod);
            Controls.Add(btn_Foto);
            Controls.Add(progressBar1);
            Controls.Add(txtPasta);
            Controls.Add(lblServidor);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblServidor;
        private TextBox txtPasta;
        private ProgressBar progressBar1;
        private Button btn_Foto;
        private Button btn_prod;
        private Button btnConfig;
        private Label label2;
    }
}
