using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace netcore6Project.Models
{
    public class SearchModel
    {
        public string [] FilterColumn { get; set; }
        public string [] FilterValue { get; set; }
        public string[] FilterType { get; set; }
    }
}