using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cofrin
{
    internal class BaseLogar
{
        [JsonPropertyName("Login")]
        public string Login { get;  }

        [JsonPropertyName("Password")]
        public string Password { get; }

        public BaseLogar(string Login, string Password)
        {
            this.Login = Login;
            this.Password = Password;
        }
    }
}
