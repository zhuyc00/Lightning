using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Io
{
    public class IoInfo
    {
        /// <summary>
        /// IO编号
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// IO名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// IO类型
        /// </summary>
        public IoType Type { get; set; }
    }
}
