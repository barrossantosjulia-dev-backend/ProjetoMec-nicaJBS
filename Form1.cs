namespace SistemaMecanica_JBS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtSenha_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "Crolina" && txtSenha.Text == "Crolina")
            {
             frmMenu frmMenu = new frmMenu();
             frmMenu.ShowDialog();
             this.Hide();
                
            }
            else
            {
                MessageBox.Show("Login e senha incorretos");
                
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
