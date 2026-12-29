using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Enums;

namespace UI.ViewModels
{
    public partial class CanvasEditorViewModel:ViewModelBase
    {
        private CanvasTool currentTool; 
        public CanvasEditorViewModel()
        {
            currentTool = CanvasTool.Select;
        }

        /// <summary>
        /// 选中工具
        /// </summary>
        /// <param name="canvasTool">工具</param>
        [RelayCommand]
        private void SetTool(CanvasTool canvasTool)
        {
            currentTool = canvasTool;
        }


    }
}
