using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class SearchListModel
    {
        public string LoginUsername { get; set; }
        public string FullName { get; set; }
        public int MemberId { get; set; }
        public int _AccType { get; set; }

        public SearchListModel()
        {
            MemberId=0;
            LoginUsername="";
            FullName="";
        }
    }