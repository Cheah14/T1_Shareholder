using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace netcore6Project.HelperClass
{
    public class UserProfile
    {
        public long MemberId {get; set;} = 0;
        public int AccType {get; set;} = 0;
        public string Username { get; set; } = "";
        public long ID { get; set; } = 0;
        public string SessionID { get; set; } = "";
        public int BaseCurrency {get; set;} = 0;
        public string BaseCurrencyName { get; set; } = "";

    

    public UserProfile()
    {
        ID = 0;
        MemberId = 0;
        AccType = 0;
        Username = string.Empty;
        BaseCurrency = 0;
        BaseCurrencyName = string.Empty;
    }

    public UserProfile(byte[] data)
        {
            using (MemoryStream m = new MemoryStream(data))
            {
                using (BinaryReader reader = new BinaryReader(m))
                {
                    ID = reader.ReadInt64();
                    MemberId = reader.ReadInt64();
                    AccType = reader.ReadInt32();
                    Username = reader.ReadString();
                    BaseCurrency = reader.ReadInt32();
                    BaseCurrencyName = reader.ReadString();
                }
            }

        }

        public byte[] ToByteArray()
        {
            byte[] RetValue = null;

            using (MemoryStream m = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(m))
                {
                    writer.Write(ID);
                    writer.Write(MemberId);
                    writer.Write(AccType);
                    writer.Write(Username);
                    writer.Write(BaseCurrency);
                    writer.Write(BaseCurrencyName);
                    
                }
                RetValue = m.ToArray();
            }

            return RetValue;
        }
    }
}