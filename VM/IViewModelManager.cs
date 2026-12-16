using Shared;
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
        public void OpenAllFarmer();
        public void OpenExchange(FarmerDTO payerFarmer);
        public void OpenReadFarmer(FarmerDTO farmer);
        public void OpenSetupFarmer(FarmerDTO farmer);
        public void CloseView(ViewModel model);
    }
}
