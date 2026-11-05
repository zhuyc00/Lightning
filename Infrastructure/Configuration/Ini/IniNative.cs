using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration.Ini
{
    public static class IniNative
    {
        /// <summary> 
        /// 将值写入配置文件
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="value">键值</param>
        /// <param name="file_path">ini文件路径名</param>
        /// <returns>非零表示成功，零表示失败</returns>
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        public static extern int WritePrivateProfileString(string section, string key, string value, string file_path);

        /// <summary> 
        /// 获取配置文件的键值
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="default_value">默认值</param>
        /// <param name="buffer">接收的字符串缓冲区</param>
        /// <param name="size">缓冲区大小</param>
        /// <param name="file_path">ini文件路径名</param>
        /// <returns>缓冲区获取到的字节数量</returns>
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        public static extern uint GetPrivateProfileString(string section, string key, string default_value, byte[] buffer, uint size, string file_path);

        /// <summary> 
        /// 获取配置文件的键值
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="default_value">默认值</param>
        /// <param name="buffer">接收的字符串缓冲区</param>
        /// <param name="size">缓冲区大小</param>
        /// <param name="file_path">ini文件路径名</param>
        /// <returns>缓冲区获取到的字节数量</returns>
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        public static extern uint GetPrivateProfileString(string section, string key, string default_value, StringBuilder buffer, uint size, string file_path);

        /// <summary> 
        /// 获取ini文件节点名
        /// </summary>
        /// <param name="buffer">接收节点名的字符串缓冲区</param>
        /// <param name="size">缓冲区大小</param>
        /// <param name="file_path">配置文件路径名</param>
        /// <returns>缓冲区获取到的字节数量</returns>
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        public static extern uint GetPrivateProfileSectionNames(byte[] buffer, uint size, string file_path);

        /// <summary> 
        /// 获取ini文件节点名
        /// </summary>
        /// <param name="buffer">接收节点名的字符串缓冲区</param>
        /// <param name="size">缓冲区大小</param>
        /// <param name="file_path">配置文件路径名</param>
        /// <returns>缓冲区获取到的字节数量</returns>
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        public static extern uint GetPrivateProfileSectionNames(StringBuilder buffer, uint size, string file_path);
    }
}
