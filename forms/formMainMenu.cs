using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cofrin.forms
{
    public partial class formMainMenu : Form
    {
        public formMainMenu()
        {
            InitializeComponent();
        }

        private void entradasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formMainMenu form = new formMainMenu();
            LoadForm.Load(ref panelMain, form);
        }
    }
}
