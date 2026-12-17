using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;



namespace netcore6Project.Models
{
    public class AnnouncementModel
    {
        public int MessageId { get; set; }
        public string _MessageType { get; set; }
        public int MemberId { get; set; }
        public DateTime DatePublish { get; set; }
        public string MessageDescr { get; set; }
        public string Language { get; set; }
        public string Language0 { get; set; }
        public string Language1 { get; set; }
        public string Language2 { get; set; }
        public string Language3 { get; set; }
        public List<string> Languages { get; set; }
        public string Title { get; set; }
        public string Title0 { get; set; }
        public string Title1 { get; set; }
        public string Title2 { get; set; }
        public string Title3 { get; set; }
        public string ImageUrl { get; set; }
        public string Content { get; set; }
        public string Content0 { get; set; }
        public string Content1 { get; set; }
        public string Content2 { get; set; }
        public string Content3 { get; set; }
        public string Status { get; set; }
        public int LogBy { get; set; } = 1;
        public string IMGName { get; set; }
        public List<LanguageModel> languageModel { get; set; }
        public List<SettingModel> settingModel { get; set; }
        public List<MemberModel> memberModel { get; set; }
        public List<AnnouncementModel> announcementModel { get; set; }
        public string LoginUsername { get; set; }
        public string username { get; set; }
        public string AllContent { get; set; }
        public int Priority { get; set; }
        public string[] LanguageAll { get; set; }
        public string[] TitleAll { get; set; }
        public string[] ContentAll { get; set; }

    }
    
    public class AnnouncementCNModel
    {
        public int MessageId { get; set; }
        public string _MessageType { get; set; }
        public int MemberId { get; set; }
        public DateTime DatePublish { get; set; }
        public string MessageDescr { get; set; }
        public string Language { get; set; }
        public string Language0 { get; set; }
        public string Language1 { get; set; }
        public string Language2 { get; set; }
        public string Language3 { get; set; }
        public List<string> Languages { get; set; }
        public string Title { get; set; }
        public string Title0 { get; set; }
        public string Title1 { get; set; }
        public string Title2 { get; set; }
        public string Title3 { get; set; }
        public string ImageUrl { get; set; }
        public string Content { get; set; }
        public string Content0 { get; set; }
        public string Content1 { get; set; }
        public string Content2 { get; set; }
        public string Content3 { get; set; }
        public string Status { get; set; }
        public int LogBy {get; set;} = 1;
        public string IMGName { get; set; }
        public string LoginUsername { get; set; }
        public string username { get; set; }
        public string AllContent { get; set; }
        public int Priority { get; set; }
        public string [] LanguageAll { get; set; }
        public string [] TitleAll { get; set; }
        public string [] ContentAll { get; set; }
        
    }
}