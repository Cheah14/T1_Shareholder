using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace netcore6Project.Models
{
    public class AgentLeaderboardModel
    {
        public long MemberId { get; set; }
        public string Username { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateEnd { get; set; }
    }

}