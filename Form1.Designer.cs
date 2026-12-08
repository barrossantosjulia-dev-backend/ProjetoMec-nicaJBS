namespace Cadastro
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
            label1 = new Label();
            lblUsuario = new Label();
            lblSenha = new Label();
            btnEntrar = new Button();
            chkMostrarSenha = new CheckBox();
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            lblTitulo = new Label();
            lblErro = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(162, 40);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = SystemColors.ControlLightLight;
            lblUsuario.Location = new Point(103, 132);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(52, 15);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuário:";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.ForeColor = SystemColors.ControlLightLight;
            lblSenha.Location = new Point(103, 228);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(44, 15);
            lblSenha.TabIndex = 2;
            lblSenha.Text = "Senha:";
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.DarkTurquoise;
            btnEntrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = SystemColors.ControlLightLight;
            btnEntrar.Location = new Point(103, 338);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(364, 35);
            btnEntrar.TabIndex = 3;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // chkMostrarSenha
            // 
            chkMostrarSenha.AutoSize = true;
            chkMostrarSenha.ForeColor = SystemColors.ControlLightLight;
            chkMostrarSenha.Location = new Point(103, 289);
            chkMostrarSenha.Name = "chkMostrarSenha";
            chkMostrarSenha.Size = new Size(101, 19);
            chkMostrarSenha.TabIndex = 4;
            chkMostrarSenha.Text = "Mostrar senha";
            chkMostrarSenha.UseVisualStyleBackColor = true;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(103, 150);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(364, 23);
            txtUsuario.TabIndex = 5;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(103, 246);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(364, 23);
            txtSenha.TabIndex = 6;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(162, 62);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(242, 37);
            lblTitulo.TabIndex = 7;
            lblTitulo.Text = "Acesso ao Sistema";
            lblTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblErro
            // 
            lblErro.AutoSize = true;
            lblErro.ForeColor = Color.Red;
            lblErro.Location = new Point(203, 402);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(157, 15);
            lblErro.TabIndex = 8;
            lblErro.Text = "Usuário ou senha incorretos!";
            lblErro.Visible = false;
            lblErro.Click += lblErro_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblErro);
            Controls.Add(lblTitulo);
            Controls.Add(txtSenha);
            Controls.Add(txtUsuario);
            Controls.Add(chkMostrarSenha);
            Controls.Add(btnEntrar);
            Controls.Add(lblSenha);
            Controls.Add(lblUsuario);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblUsuario;
        private Label lblSenha;
        private Button btnEntrar;
        private CheckBox chkMostrarSenha;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Label lblTitulo;
        private Label lblErro;
    }
}
