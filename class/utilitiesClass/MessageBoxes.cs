using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cofrin
{
    internal static class MessageBoxes
{
        public static void ErroOk(string message, string title) 
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ErroYesNo(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Error);
        }
        public static void ErroYesNoCancel(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error);
        }
        public static void InfoOk(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static void InfoYesNo(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        }
        public static void InfoYesNoCancel(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
        }
        public static void WarningOk(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public static void WarningYesNo(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        }
        public static void WarningYesNoCancel(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
        }
    }
}
