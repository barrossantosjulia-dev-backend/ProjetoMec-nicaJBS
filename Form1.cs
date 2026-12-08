namespace Cadastro
{
    public partial class Form1 : Form
    {
        string usuarioCorreto = "admin";
        string senhaCorreta = "12345";
        public Form1()
        {
            InitializeComponent();
            txtSenha.UseSystemPasswordChar = true;
            lblErro.Visible = false;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string senha = txtSenha.Text;
            if (usuario == usuarioCorreto && senha == senhaCorreta)
            {
                lblErro.Visible = false;

                this.Hide();

                FrmSistema sistema = new FrmSistema(usuario);
                sistema.ShowDialog();

                this.Show();
                txtSenha.Clear();
            }
            else
            {
                lblErro.Text = "Usuário ou senha incorretos!";
                lblErro.Visible = true;
            }
        
        }

        private void lblErro_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
