namespace netcore6Project.Config
{
    public class Define
    {
        public class DateFormat
        {
            public const string DATE = "yyyy-MM-dd";

            public const string DATETIME = "yyyy-MM-dd HH:mm:ss";

            public const string DATETIMEMS = "yyyy-MM-dd HH:mm:ss.FFF";

            public const string GV_DATETIME = "yyyy-MM-dd HH:mm:ss";

            public const string MONEY = "#,###,###,##0.00";
            
            public const string DECIMAL = "#,###,###,##0.00";

            public const string DECIMAL2 = "#,###,###,##0.0000";

            public const string MEASUREMENT = "#,###,###,##0.0";
        }

        public class Application
        {
            public const string SESSION_KEY = "X92025";
        }

        public enum AlertType
        {
            SUCCESS = 1, WARNING = 0, ERROR = 9
        }

        public class Database
        {
            /// Reference key for error return
            public const int ERROR_ID = -1;
        }

        public class AccType
        {
            public const int ADMIN = 9;

            public const int SENIOR = 4;

            public const int MASTER = 3;

            public const int AGENT = 2;

            public const int PLAYER = 1;
        }
    }
}