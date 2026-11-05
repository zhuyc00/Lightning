using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration.Ini
{
    public class IniConfigService:IIniConfigService
    {
        private const int kValueBufferSize = 255;
        private const int kSectionBufferSize = 65536;
        private const int kKeyBufferSize = 4096;

        private string filePath;

        public IniConfigService()
        {
            
        }

        public void SetPath(string _filePath)
        {
            filePath = _filePath;
            DirectoryInfo directoryInfo = new DirectoryInfo(filePath);
            var directoryPath = directoryInfo.Parent.FullName;
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }

        public bool Write(string section, string key, object value)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return false;
            }
            int rtn = IniNative.WritePrivateProfileString(section, key, Convert.ToString(value), filePath);
            return (rtn == 0) ? false : true;
        }

        public string Read(string section, string key, object default_value)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return null;
            }

            StringBuilder str_builder = new StringBuilder(kValueBufferSize);
            IniNative.GetPrivateProfileString(section, key, default_value.ToString(), str_builder, kValueBufferSize, filePath);
            return str_builder.ToString();
        }

        public List<string> GetSections()
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return null;
            }
            byte[] buffer = new byte[kSectionBufferSize];
            uint buf_size = IniNative.GetPrivateProfileSectionNames(buffer, kSectionBufferSize, filePath);
            string buf_str = Encoding.GetEncoding(1200).GetString(buffer).Trim('\0');

            List<string> sections = new List<string>();

            if (buf_str.Length > 0)
            {
                if (buf_str.Contains('\0'))
                {
                    string[] arr = buf_str.Split('\0');
                    foreach (string str in arr)
                    {
                        sections.Add(str);
                    }
                }
                else
                {
                    sections.Add(buf_str);
                }
            }
            return sections;
        }

        public List<string> GetKeys(string section)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return null;
            }
            byte[] buffer = new byte[kKeyBufferSize];
            uint buf_size = IniNative.GetPrivateProfileString(section, null, null, buffer, kKeyBufferSize, filePath);
            string buf_str = Encoding.GetEncoding(1200).GetString(buffer).Trim('\0');
            List<string> keys = new List<string>();
            if (buf_str.Length > 0)
            {
                if (buf_str.Contains('\0'))
                {
                    string[] arr = buf_str.Split('\0');
                    foreach (string str in arr)
                    {
                        keys.Add(str);
                    }
                }
                else
                {
                    keys.Add(buf_str);
                }
            }
            return keys;
        }

        public bool IsExistSection(string name)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return false;
            }
            List<string> sections = GetSections();
            return sections.Contains(name);
        }

        public bool RenameSection(string old_name, string new_name)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                int i = 0;
                StreamWriter sw = new StreamWriter(filePath, false, Encoding.Unicode);
                while (i < lines.Length)
                {
                    sw.WriteLine(lines[i].Replace(String.Format("[{0}]", old_name), String.Format("[{0}]", new_name)));
                    i++;
                }
                sw.Close();
                return true;
            }
            catch (System.Exception ex)
            {
                // todo :error记录
                return false;
            }
        }

        public bool DeleteSection(string section)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return false;
            }
            int rtn = IniNative.WritePrivateProfileString(section, null, null, filePath);
            return (rtn == 0) ? false : true;
        }

        public bool DeleteKey(string section, string key)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                return false;
            }
            int rtn = IniNative.WritePrivateProfileString(section, key, null, filePath);
            return (rtn == 0) ? false : true;
        }
    }
}
