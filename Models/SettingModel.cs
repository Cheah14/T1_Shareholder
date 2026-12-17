using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class SettingModel
    {
        public string SettingGroup { get; set; }
        public string Key { get; set; }
        public string Descr { get; set; }
    }

    public class StatusModel
    {
        public string TableName { get; set; }
        public string Status { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
    }
}