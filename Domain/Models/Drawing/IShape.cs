using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Domain.Models.Drawing
{
    public abstract class IShape
    {
        public abstract Rect GetBounds();
    }
}
