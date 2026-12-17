using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class LoginLogModel
    {
        public int USessionId { get; set; }
        public int MemberId { get; set; }
        public DateTime Date { get; set; }
        public string RemoteIPAddr { get; set; }
        public string RemoteAgent { get; set; }
        public string RemoteLocation { get; set; }
        public string RemoteCordinate { get; set; }
        public string RemoteTimezone { get; set; }
        public string RemoteISP { get; set; }

    }
}