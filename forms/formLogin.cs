using Cofrin.forms;
using System.Security.AccessControl;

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
            if(Logar.Login(txtLogin.Text!, txtPassword.Text!))
            {
                Hide();
                formMainMenu formMainMenu = new formMainMenu();
                formMainMenu.ShowDialog();
                Close();
            }
        }
    }
}
