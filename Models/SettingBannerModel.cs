using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class SettingBannerModel
    {
        public int SettingBannerId { get; set; }
        public string Language { get; set; }
        public string LanguageName { get; set; }
        public int Seq { get; set; }
        public string ImageUrl { get; set; }
        public string RedirectUrl { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public string Status { get; set; }
        public string StatusDescr { get; set; }
        public int LogBy { get; set; }
        public DateTime LogDate { get; set; }
        public List<LanguageModel> languageModel { get; set; }
        public List<StatusModel> statusModel { get; set; }
        public string FileName { get; set; }
        public string IMGName { get; set; }

    }
}