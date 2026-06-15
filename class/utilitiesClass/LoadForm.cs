using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cofrin
{
    internal static class LoadForm
{
        public static void Load(ref Panel panel, Form form) 
        {
            panel.Controls.Clear();
            form = new Form();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel.Controls.Add(form);
            form.Show();
        }
}
}
