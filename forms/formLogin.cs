namespace Cofrin
{
    public partial class formLogin : Form
    {
        public formLogin()
        {
            InitializeComponent();
            txtPassword.TextBox.UseSystemPasswordChar = true; 
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Logar.Login(txtLogin.Text!, txtPassword.Text!);
        }
    }
}
