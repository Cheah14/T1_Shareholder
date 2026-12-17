using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.DTO
{
    public class LoginDTO
    {
        public int AppName { get; set; }

        public string Username { get; set; } = "";

        public string Password { get; set; } = "";

        public string ClientIdentifier { get; set; } = "";

        public int CurrencyId { get; set; }

        public string Name { get; set; } = "";
        public string RemoteIPAddr { get; set; } = "";
        public string RemoteAgent { get; set; } = "";
        public string RemoteLocation { get; set; } = "";
        public string RemoteCordinate { get; set; } = "";
        public string RemoteTimezone { get; set; } = "";
        public string RemoteISP { get; set; } = "";
 

       

    }
}