using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Repo
{
    public class BaseRepo
    {
        protected string DatabaseMessage { set; get; }
        
        protected int Iden { get; set; } = -1;
        
        protected long ResultCount { set; get; }

        public string GetDataBaseMessage {

            get { return DatabaseMessage; }
        }
        
        public int GetDataBaseId{

            get {return Iden; }
        }
        
        public long GetResultCount {
            
            get { return ResultCount; }
        }

        public String Connection
        {
            get
            {
                return Startup.ConnectionString;
            }
        }
        public String ConnectionEvent
        {
            get
            {
                return Startup.ConnectionStringsEvent;
            }
        }
    }
}