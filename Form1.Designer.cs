namespace SistemaMecanica_JBS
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
            btnEntrar = new Button();
            lblLogin = new Label();
            lblSenha = new Label();
            label3 = new Label();
            txtLogin = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            txtSenha = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.MediumTurquoise;
            btnEntrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(155, 326);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(145, 35);
            btnEntrar.TabIndex = 0;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(47, 164);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(40, 15);
            lblLogin.TabIndex = 1;
            lblLogin.Text = "Login:";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(47, 235);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(44, 15);
            lblSenha.TabIndex = 2;
            lblSenha.Text = "Senha:";
            lblSenha.Click += txtSenha_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(395, 249);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 3;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(95, 164);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(309, 23);
            txtLogin.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtLogin);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(lblSenha);
            panel1.Controls.Add(btnEntrar);
            panel1.Controls.Add(lblLogin);
            panel1.Location = new Point(160, 58);
            panel1.Name = "panel1";
            panel1.Size = new Size(451, 455);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(172, 105);
            label1.Name = "label1";
            label1.Size = new Size(137, 32);
            label1.TabIndex = 7;
            label1.Text = "MotorTech";
            label1.Click += label1_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(95, 232);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(309, 23);
            txtSenha.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(800, 573);
            Controls.Add(panel1);
            Controls.Add(label3);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEntrar;
        private Label lblLogin;
        private Label lblSenha;
        private Label label3;
        private TextBox txtLogin;
        private Panel panel1;
        private TextBox txtSenha;
        private Label label1;
    }
}
