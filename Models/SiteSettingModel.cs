using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class SiteSettingModel
    {
        public string CustomerServiceLink { get; set; }
        public string FrontendRemark { get; set; }
        public DateTime FrontendStartDate { get; set; }
        public DateTime FrontendEndDate { get; set; }
        public bool FrontendStatus { get; set; }
        public string FrontendStatusI { get; set; }
        public string BackendRemark { get; set; }
        public DateTime BackendStartDate { get; set; }
        public DateTime BackendEndDate { get; set; }
        public bool BackendStatus { get; set; }
        public string BackendStatusI { get; set; }
        public string ShortcutIcon_1_Type { get; set; }
        public string ShortcutIcon_1_Content { get; set; }
        public bool ShortcutIcon_1_Status { get; set; }
        public string ShortcutIcon_1_StatusI { get; set; }
        public string ShortcutIcon_1_ImageUrl { get; set; }
        public string ShortcutIcon_2_Type { get; set; }
        public string ShortcutIcon_2_Content { get; set; }
        public bool ShortcutIcon_2_Status { get; set; }
        public string ShortcutIcon_2_StatusI { get; set; }
        public string ShortcutIcon_2_ImageUrl { get; set; }
        public string ShortcutIcon_3_Type { get; set; }
        public string ShortcutIcon_3_Content { get; set; }
        public bool ShortcutIcon_3_Status { get; set; }
        public string ShortcutIcon_3_StatusI { get; set; }
        public string ShortcutIcon_3_ImageUrl { get; set; }
        public string FileName { get; set; }
        public string IMGName { get; set; }
        public string LiveChatWhatappLink_Day { get; set; }
        public string LiveChatWhatappLink_Night { get; set; }
    }
}