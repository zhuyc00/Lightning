using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Motion
{
    public class IoSnapshot
    {
        // 左吹气IO状态
        public bool BlowL;
        // 右吹气IO状态
        public bool BlowR;
        // 抽尘IO状态
        public bool Pump;
        // 真空IO状态
        public bool Vacuum;
    }
}
