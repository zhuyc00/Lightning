using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using UI.Enums;

namespace UI.Converters
{
    public class PageTypeToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is PageType))
            {
                return string.Empty;
            }
            switch (value)
            {
                case PageType.Home:
                    {
                        return "主界面";
                    }
                case PageType.ProductParameters:
                    {
                        return "产品参数";
                    }
                case PageType.RecipeParameters:
                    {
                        return "刀具参数";
                    }
                case PageType.Laser:
                    {
                        return "激光";
                    }
                case PageType.PowerMeasurement:
                    {
                        return "功率测量";
                    }
                case PageType.Calibration:
                    {
                        return "校正";
                    }
                case PageType.ThicknessMeasurement:
                    {
                        return "测厚";
                    }
                case PageType.HoleInspection:
                    {
                        return "检孔";
                    }
                case PageType.Automation:
                    {
                        return "自动化";
                    }
                case PageType.LogManager:
                    {
                        return "Log";
                    }
                case PageType.IOManager:
                    {
                        return "IO";
                    }
                case PageType.SystemSettings:
                    {
                        return "设置";
                    }
                default:
                    return value.ToString();
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
