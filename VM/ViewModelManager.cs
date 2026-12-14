using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace VM
{
    public class ViewModelManager: IViewModelManager
    {
        public event Action<ViewModel> ViewModelOpened;
        public event Action<ViewModel> ViewModelClosed;
    }
}
