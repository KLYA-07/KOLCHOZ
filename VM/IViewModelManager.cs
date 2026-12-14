using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public interface IViewModelManager
    {
        event Action<ViewModel> ViewModelOpened;
        event Action<ViewModel> ViewModelClosed;
    }
}
