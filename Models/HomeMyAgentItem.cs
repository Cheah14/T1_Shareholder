// 261208.r16: one row of the Home page "My agents" card. Filled by HomeController.BuildMyAgents from RepoAgent.GetAgents (the Agent List data).
using System;

namespace netcore6Project.Models
{
    public class HomeMyAgentItem
    {
        public string LoginUsername { get; set; }
        public string ReferralCode { get; set; }
        public DateTime? DateLastLogin { get; set; }
        public bool IsActive { get; set; }
        public decimal AgentPtPercent { get; set; }   // Agent_PT x 100, e.g. 75
        public long DownlineCount { get; set; }
        public long PlayerCount { get; set; }
    }
}