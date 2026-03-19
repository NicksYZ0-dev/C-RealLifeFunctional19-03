namespace ProgramaçãoWeb
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            label2 = new Label();
            label1 = new Label();
            cdtUsuario = new TextBox();
            cdtSenha = new TextBox();
            btnSalvar = new Button();
            btnVoltar = new Button();
            label3 = new Label();
            comboBoxPerfil = new ComboBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(34, 116);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 9;
            label2.Text = "Senha:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(34, 34);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 8;
            label1.Text = "Usuário:";
            // 
            // cdtUsuario
            // 
            cdtUsuario.BackColor = SystemColors.Info;
            cdtUsuario.Cursor = Cursors.IBeam;
            cdtUsuario.Location = new Point(34, 63);
            cdtUsuario.Name = "cdtUsuario";
            cdtUsuario.Size = new Size(203, 23);
            cdtUsuario.TabIndex = 7;
            // 
            // cdtSenha
            // 
            cdtSenha.BackColor = SystemColors.Info;
            cdtSenha.Cursor = Cursors.IBeam;
            cdtSenha.Location = new Point(34, 145);
            cdtSenha.Name = "cdtSenha";
            cdtSenha.PasswordChar = '*';
            cdtSenha.Size = new Size(203, 23);
            cdtSenha.TabIndex = 6;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.Green;
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.Location = new Point(34, 270);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(203, 46);
            btnSalvar.TabIndex = 10;
            btnSalvar.Text = "Cadastrar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.BackColor = Color.Red;
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Location = new Point(34, 335);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(203, 46);
            btnVoltar.TabIndex = 11;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = false;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(34, 203);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 12;
            label3.Text = "Perfil:";
            // 
            // comboBoxPerfil
            // 
            comboBoxPerfil.FormattingEnabled = true;
            comboBoxPerfil.Items.AddRange(new object[] { "Admim", "Vendas" });
            comboBoxPerfil.Location = new Point(34, 221);
            comboBoxPerfil.Name = "comboBoxPerfil";
            comboBoxPerfil.Size = new Size(203, 23);
            comboBoxPerfil.TabIndex = 13;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(274, 414);
            Controls.Add(comboBoxPerfil);
            Controls.Add(label3);
            Controls.Add(btnVoltar);
            Controls.Add(btnSalvar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cdtUsuario);
            Controls.Add(cdtSenha);
            Name = "Form4";
            Text = "Cadastrar Usuários";
            Load += Form4_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private TextBox cdtUsuario;
        private TextBox cdtSenha;
        private Button btnSalvar;
        private Button btnVoltar;
        private Label label3;
        private ComboBox comboBoxPerfil;
    }
}