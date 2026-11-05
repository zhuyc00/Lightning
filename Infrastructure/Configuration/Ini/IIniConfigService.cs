using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration.Ini
{
    public interface IIniConfigService
    {
        /// <summary>
        /// 设置配置文件路径
        /// </summary>
        /// <param name="_filePath">配置文件路径</param>
        public void SetPath(string _filePath);

        /// <summary>
        /// 写入配置文件
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="value">键值</param>
        /// <returns></returns>
        public bool Write(string section, string key, object value);

        /// <summary> 
        /// 读取配置文件
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="default_value">默认值</param>
        /// <returns>读取的键值</returns>
        public string Read(string section, string key, object default_value);

        /// <summary> 
        /// 获取配置文件所有的节点
        /// </summary>
        /// <returns>配置文件所有的节点</returns>
        public List<string> GetSections();

        /// <summary>
        /// 获取节点值
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        public List<string> GetKeys(string section);

        /// <summary>
        /// 是否存在节点
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsExistSection(string name);

        /// <summary>
        /// 重新命名节点
        /// </summary>
        /// <param name="old_name">旧名称</param>
        /// <param name="new_name">新名称</param>
        /// <returns></returns>
        public bool RenameSection(string old_name, string new_name);

        /// <summary> 
        /// 删除指定节点
        /// </summary>
        /// <param name="section">节点名</param>
        /// <returns>是否成功删除</returns>
        public bool DeleteSection(string section);

        /// <summary>
        /// 删除指定节点中指定关键字项
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool DeleteKey(string section, string key);
    }
}
