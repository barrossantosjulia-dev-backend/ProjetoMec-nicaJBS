namespace Cadastro
{
    partial class FrmSistema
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
            components = new System.ComponentModel.Container();
            lblSaudacao = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1 = new MenuStrip();
            sistemasToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            lblDataHora = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblSaudacao
            // 
            lblSaudacao.AutoSize = true;
            lblSaudacao.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaudacao.ForeColor = SystemColors.ControlLightLight;
            lblSaudacao.Location = new Point(293, 173);
            lblSaudacao.Name = "lblSaudacao";
            lblSaudacao.Size = new Size(86, 37);
            lblSaudacao.TabIndex = 0;
            lblSaudacao.Text = "label1";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { sistemasToolStripMenuItem, ajudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // sistemasToolStripMenuItem
            // 
            sistemasToolStripMenuItem.Name = "sistemasToolStripMenuItem";
            sistemasToolStripMenuItem.Size = new Size(65, 20);
            sistemasToolStripMenuItem.Text = "Sistemas";
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(50, 20);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // lblDataHora
            // 
            lblDataHora.AutoSize = true;
            lblDataHora.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataHora.ForeColor = SystemColors.ControlLightLight;
            lblDataHora.Location = new Point(293, 223);
            lblDataHora.Name = "lblDataHora";
            lblDataHora.Size = new Size(86, 37);
            lblDataHora.TabIndex = 2;
            lblDataHora.Text = "label1";
            lblDataHora.Click += label1_Click;
            // 
            // FrmSistema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDataHora);
            Controls.Add(lblSaudacao);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmSistema";
            Text = "FrmSistema";
            Load += FrmSistema_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSaudacao;
        public System.Windows.Forms.Timer timer1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem sistemasToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private Label lblDataHora;
    }
}