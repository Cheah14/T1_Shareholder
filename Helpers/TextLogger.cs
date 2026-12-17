
using System;
using System.IO;
using netcore6Project.Config;

namespace netcore6Project.HelperClass
{
    
    // string APP_Id = AppSetting.Configuration.GetSection("Config").GetSection("APPID").Value;
    
    public class TextLogger
    {
        static bool DEBUG_MODE = bool.Parse(AppSetting.Configuration.GetSection("Config").GetSection("DEBUG_MODE").Value);

        static bool LOG_MODE = bool.Parse(AppSetting.Configuration.GetSection("Config").GetSection("LOG_MODE").Value);
        
        internal static String GetAppDir()
        {
            return GetAppDir(null);
        }

        internal static String GetAppDir(String folder_group)
        {
            String dataDir = @"C:\Documents and Settings\All Users\Application Data\";
            if (!Directory.Exists(dataDir))
            {
                dataDir = @"C:\ProgramData\";
            }

            String appDir = @"X9\";
            if (folder_group != null)
            {
                folder_group = folder_group.Replace(@"\", "");

                if (folder_group.Length > 0)
                    appDir += folder_group + @"\";
            }

            if (!Directory.Exists(dataDir + appDir))
                Directory.CreateDirectory(dataDir + appDir);

            return dataDir + appDir;
        }

        public static void WriteDebug(String data)
        {
            if (DEBUG_MODE == false)
                return;

            String filepath = GetAppDir("Debug") + DateTime.Now.ToString("yyyyMMdd") + ".log";
            try
            {
                if (!File.Exists(filepath))
                     File.Create(filepath).Dispose();

                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + data);
                    sw.WriteLine("");
                }
            }
            catch { }
        }

        public static void WriteLog(String data)
        {
            WriteDebug(data);

            if (LOG_MODE == false)
                return;

            String filepath = GetAppDir() + DateTime.Now.ToString("yyyyMMdd") + ".log";
            try
            {
                if (!File.Exists(filepath))
                    File.Create(filepath).Dispose();

                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + data);
                    sw.WriteLine("");
                }
            }
            catch { }
        }

        public static void WriteLog(String section, String data)
        {
            if (!LOG_MODE)
                return;

            String filepath = GetAppDir() + DateTime.Now.ToString("yyyyMMdd") + "_" + section + ".log";
            try
            {
                if (!File.Exists(filepath))
                    File.Create(filepath).Dispose();

                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + data);
                    sw.WriteLine("");
                }
            }
            catch { }
        }
        // public static void Write(string action, string message)
        // {
        //     string fPath = @"C:\ProgramData\Boxku\filter_log_" + DateTime.Now.Year.ToString("0000") + DateTime.Now.DayOfYear.ToString("000") + @".txt";
            
        //     if (!File.Exists(fPath)) {
        //         File.Create(fPath);
        //     }

        //     using (StreamWriter sw = File.AppendText(fPath))
        //     {
        //         sw.WriteLine(DateTime.Now.ToString("yyyyMMdd HHmmss") + " " + action);
        //         sw.WriteLine(message);
        //         sw.WriteLine("");
        //     }
        // }
    }

    
}