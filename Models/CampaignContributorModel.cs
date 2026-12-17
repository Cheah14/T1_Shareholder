using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class CampaignContributorModel
    {
        public List<CampaignStatusModel> campaignStatusModel { get; set; }
        public List<CampaignListModel> campaignListModel { get; set; }
        public List<ActivityListModel> activityListModel { get; set; }
    } 

    public class CampaignStatusModel
    {
        public string  TableName { get; set; }
        public string  Status { get; set; }
        public string  Descr { get; set; }
    }

    public class CampaignListModel
    {
        public int  CampaignId { get; set; }
        public string  Name { get; set; }
        public string  Descr { get; set; }
    }

    public class ActivityListModel
    {
        public int  ActivityId { get; set; }
        public string  Name { get; set; }
        public string  _ActivityType { get; set; }
    }
}