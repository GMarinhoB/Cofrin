using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace Cofrin
{
    public static class Logar
    {
        public static bool Login(string uLogin, string uPassword)
        {
            try
            {
                string file = @"C:\Users\user\Documents\Marinho\Estudos\Cofrin\jsons\login.json";
                string json = File.ReadAllText(file);
                BaseLogar objLogin = JsonSerializer.Deserialize<BaseLogar>(json)!;
                if (TestLogin(uLogin, uPassword, objLogin.Login, objLogin.Password))
                {
                    return true;
                }
                else return false;
            }
            catch (Exception ex)
            {
                MessageBoxes.ErroOk(ex.Message, "Logar");
                throw;
            }

        }

        private static bool TestLogin(string uLogin, string uPassword, string Login, string Password)
        {
            if (string.Compare(uLogin, Login, false) == 0 && string.Compare(uPassword, Password, false) == 0)
            {
                return true;
            }
            else return false;
        }
    }
}