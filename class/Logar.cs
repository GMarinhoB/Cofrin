using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace Cofrin
{
    public static class Logar
    {
        public static void Login(string uLogin, string uPassword)
        {
            try
            {
                string file = @"C:\Users\user\Documents\Marinho\Estudos\Cofrin\Cofrin\jsons\login.json";
                if (!string.IsNullOrWhiteSpace(file))
                {
                    string json = File.ReadAllText(file);
                    BaseLogar objLogin = JsonSerializer.Deserialize<BaseLogar>(json)!;
                    if (TestLogin(uLogin, uPassword, objLogin.Login, objLogin.Password))
                    {
                        Logged();
                    }
                    else Unlogged();
                }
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

        private static void Logged() 
        {
            MessageBoxes.InfoOk("Login efetuado.", "Login");
        }
        private static void Unlogged() 
        {
            MessageBoxes.ErroOk("Login não autorizado.", "Login");
        }
    }
}
