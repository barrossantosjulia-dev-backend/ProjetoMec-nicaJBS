namespace SistemaMecanica_JBS
{
    partial class CadCliente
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
            txtNome = new TextBox();
            txtCodigo = new TextBox();
            lblNome = new Label();
            lblCodigo = new Label();
            lblDataNasc = new Label();
            lblGenero = new Label();
            dtpDataNasc = new DateTimePicker();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            rbFeminino = new RadioButton();
            rbMasculino = new RadioButton();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblCEP = new Label();
            txtCEP = new TextBox();
            txtRuaAvenida = new TextBox();
            lblRuaAvenida = new Label();
            rdOutro = new RadioButton();
            lblN = new Label();
            txtN = new TextBox();
            txtBairro = new TextBox();
            txtCidade = new TextBox();
            txtPais = new TextBox();
            lnlBairro = new Label();
            lblCidade = new Label();
            lblEstado = new Label();
            lblPais = new Label();
            btnCadastrar = new Button();
            btnLimpar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            cbEstado = new ComboBox();
            pictureBox1 = new PictureBox();
            lblEndereco = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(157, 127);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(375, 23);
            txtNome.TabIndex = 0;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(157, 85);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(375, 23);
            txtCodigo.TabIndex = 1;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(101, 130);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 3;
            lblNome.Text = "Nome:";
            lblNome.Click += lblNome_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(101, 88);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 4;
            lblCodigo.Text = "Código:";
            // 
            // lblDataNasc
            // 
            lblDataNasc.AutoSize = true;
            lblDataNasc.Location = new Point(101, 178);
            lblDataNasc.Name = "lblDataNasc";
            lblDataNasc.Size = new Size(115, 15);
            lblDataNasc.TabIndex = 5;
            lblDataNasc.Text = "Data de nascimento:";
            lblDataNasc.Click += lblDataNasc_Click;
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Location = new Point(101, 230);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(48, 15);
            lblGenero.TabIndex = 6;
            lblGenero.Text = "Gênero:";
            lblGenero.Click += lblGenero_Click;
            // 
            // dtpDataNasc
            // 
            dtpDataNasc.Location = new Point(222, 172);
            dtpDataNasc.Name = "dtpDataNasc";
            dtpDataNasc.Size = new Size(375, 23);
            dtpDataNasc.TabIndex = 7;
            dtpDataNasc.ValueChanged += this.dtpDataNasc_ValueChanged;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(157, 279);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(375, 23);
            txtTelefone.TabIndex = 8;
            txtTelefone.TextChanged += txtEmail_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(157, 329);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(375, 23);
            txtEmail.TabIndex = 9;
            txtEmail.TextChanged += textBox1_TextChanged;
            // 
            // rbFeminino
            // 
            rbFeminino.AutoSize = true;
            rbFeminino.Location = new Point(171, 230);
            rbFeminino.Name = "rbFeminino";
            rbFeminino.Size = new Size(75, 19);
            rbFeminino.TabIndex = 10;
            rbFeminino.TabStop = true;
            rbFeminino.Text = "Feminino";
            rbFeminino.UseVisualStyleBackColor = true;
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(267, 230);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(80, 19);
            rbMasculino.TabIndex = 11;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(101, 282);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(55, 15);
            lblTelefone.TabIndex = 12;
            lblTelefone.Text = "Telefone:";
            lblTelefone.Click += lblTelefone_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(106, 332);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(44, 15);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "E-mail:";
            lblEmail.Click += lblEmail_Click;
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Location = new Point(115, 483);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(31, 15);
            lblCEP.TabIndex = 14;
            lblCEP.Text = "CEP:";
            lblCEP.Click += label1_Click;
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(157, 479);
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(375, 23);
            txtCEP.TabIndex = 15;
            // 
            // txtRuaAvenida
            // 
            txtRuaAvenida.Location = new Point(157, 522);
            txtRuaAvenida.Name = "txtRuaAvenida";
            txtRuaAvenida.Size = new Size(375, 23);
            txtRuaAvenida.TabIndex = 16;
            // 
            // lblRuaAvenida
            // 
            lblRuaAvenida.AutoSize = true;
            lblRuaAvenida.Location = new Point(68, 529);
            lblRuaAvenida.Name = "lblRuaAvenida";
            lblRuaAvenida.Size = new Size(78, 15);
            lblRuaAvenida.TabIndex = 17;
            lblRuaAvenida.Text = "Rua/Avenida:";
            // 
            // rdOutro
            // 
            rdOutro.AutoSize = true;
            rdOutro.Location = new Point(376, 230);
            rdOutro.Name = "rdOutro";
            rdOutro.Size = new Size(56, 19);
            rdOutro.TabIndex = 18;
            rdOutro.TabStop = true;
            rdOutro.Text = "Outro";
            rdOutro.UseVisualStyleBackColor = true;
            // 
            // lblN
            // 
            lblN.AutoSize = true;
            lblN.Location = new Point(115, 587);
            lblN.Name = "lblN";
            lblN.Size = new Size(24, 15);
            lblN.TabIndex = 19;
            lblN.Text = "Nº:";
            // 
            // txtN
            // 
            txtN.Location = new Point(157, 587);
            txtN.Name = "txtN";
            txtN.Size = new Size(375, 23);
            txtN.TabIndex = 20;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(157, 648);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(375, 23);
            txtBairro.TabIndex = 21;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(157, 701);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(375, 23);
            txtCidade.TabIndex = 22;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(157, 798);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(375, 23);
            txtPais.TabIndex = 24;
            // 
            // lnlBairro
            // 
            lnlBairro.AutoSize = true;
            lnlBairro.Location = new Point(110, 651);
            lnlBairro.Name = "lnlBairro";
            lnlBairro.Size = new Size(41, 15);
            lnlBairro.TabIndex = 25;
            lnlBairro.Text = "Bairro:";
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Location = new Point(104, 704);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(47, 15);
            lblCidade.TabIndex = 26;
            lblCidade.Text = "Cidade:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(108, 750);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 27;
            lblEstado.Text = "Estado:";
            // 
            // lblPais
            // 
            lblPais.AutoSize = true;
            lblPais.Location = new Point(114, 805);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(31, 15);
            lblPais.TabIndex = 28;
            lblPais.Text = "País:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.Gold;
            btnCadastrar.Location = new Point(134, 899);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(388, 49);
            btnCadastrar.TabIndex = 29;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.PaleTurquoise;
            btnLimpar.Location = new Point(90, 843);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 30;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.PaleTurquoise;
            btnCancelar.Location = new Point(171, 843);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 31;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 19);
            label1.Name = "label1";
            label1.Size = new Size(311, 45);
            label1.TabIndex = 32;
            label1.Text = "Cadastro de Cliente";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "Acre ", "Alagoas ", "Amapá", " Amazonas", " Bahia", "Ceará", " Distrito Federal", " Espírito Santo", " Goiás", " Maranhão", " Mato Grosso", " Mato Grosso do Sul", " Minas Gerais", " Pará", " Paraíba", " Paraná", " Pernambuco", " Piauí", " Rio de Janeiro", " Rio Grande do Norte", " Rio Grande do Sul", " Rondônia", " Roraima", " Santa Catarina", " São Paulo", " Sergipe", " Tocantins" });
            cbEstado.Location = new Point(157, 750);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(375, 23);
            cbEstado.TabIndex = 33;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.carraooo;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(673, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(338, 222);
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // lblEndereco
            // 
            lblEndereco.AutoSize = true;
            lblEndereco.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndereco.Location = new Point(267, 417);
            lblEndereco.Name = "lblEndereco";
            lblEndereco.Size = new Size(120, 32);
            lblEndereco.TabIndex = 35;
            lblEndereco.Text = "Endereço";
            lblEndereco.Click += lblEndereco_Click;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 1030);
            Controls.Add(lblEndereco);
            Controls.Add(pictureBox1);
            Controls.Add(cbEstado);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(btnCadastrar);
            Controls.Add(lblPais);
            Controls.Add(lblEstado);
            Controls.Add(lblCidade);
            Controls.Add(lnlBairro);
            Controls.Add(txtPais);
            Controls.Add(txtCidade);
            Controls.Add(txtBairro);
            Controls.Add(txtN);
            Controls.Add(lblN);
            Controls.Add(rdOutro);
            Controls.Add(lblRuaAvenida);
            Controls.Add(txtRuaAvenida);
            Controls.Add(txtCEP);
            Controls.Add(lblCEP);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefone);
            Controls.Add(rbMasculino);
            Controls.Add(rbFeminino);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefone);
            Controls.Add(dtpDataNasc);
            Controls.Add(lblGenero);
            Controls.Add(lblDataNasc);
            Controls.Add(lblCodigo);
            Controls.Add(lblNome);
            Controls.Add(txtCodigo);
            Controls.Add(txtNome);
            Name = "CadCliente";
            Text = "CadCliente";
            Load += this.CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtCodigo;
        private Label lblNome;
        private Label lblCodigo;
        private Label lblDataNasc;
        private Label lblGenero;
        private DateTimePicker dtpDataNasc;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private RadioButton rbFeminino;
        private RadioButton rbMasculino;
        private Label lblTelefone;
        private Label lblEmail;
        private Label lblCEP;
        private TextBox txtCEP;
        private TextBox txtRuaAvenida;
        private Label lblRuaAvenida;
        private RadioButton rdOutro;
        private Label lblN;
        private TextBox txtN;
        private TextBox txtBairro;
        private TextBox txtCidade;
        private TextBox txtPais;
        private Label lnlBairro;
        private Label lblCidade;
        private Label lblEstado;
        private Label lblPais;
        private Button btnCadastrar;
        private Button btnLimpar;
        private Button btnCancelar;
        private Label label1;
        private ComboBox cbEstado;
        private PictureBox pictureBox1;
        private Label lblEndereco;
    }
}