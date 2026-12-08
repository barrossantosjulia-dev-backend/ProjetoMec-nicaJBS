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
            txtLogin = new Label();
            txtSenha = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            textBox2 = new TextBox();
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
            // txtLogin
            // 
            txtLogin.AutoSize = true;
            txtLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLogin.Location = new Point(47, 164);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(40, 15);
            txtLogin.TabIndex = 1;
            txtLogin.Text = "Login:";
            // 
            // txtSenha
            // 
            txtSenha.AutoSize = true;
            txtSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(47, 235);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(44, 15);
            txtSenha.TabIndex = 2;
            txtSenha.Text = "Senha:";
            txtSenha.Click += txtSenha_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(395, 249);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(95, 164);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(309, 23);
            textBox1.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(btnEntrar);
            panel1.Controls.Add(txtLogin);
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
            // textBox2
            // 
            textBox2.Location = new Point(95, 232);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(309, 23);
            textBox2.TabIndex = 5;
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
        private Label txtLogin;
        private Label txtSenha;
        private Label label3;
        private TextBox textBox1;
        private Panel panel1;
        private TextBox textBox2;
        private Label label1;
    }
}
