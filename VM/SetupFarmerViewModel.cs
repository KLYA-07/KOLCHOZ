using Microsoft.EntityFrameworkCore.Metadata;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class SetupFarmerViewModel : ViewModel
    {
        private IModel model;
        private IViewModelManager VMManager;
        private FarmerDTO farmer;
        public override VMType type
        {
            get
            {
                return VMType.SetupFarmer;
            }
        }

        public SetupFarmerViewModel(IModel model, IViewModelManager VMManager, FarmerDTO farmer)
        {
            this.model = model;
            this.VMManager = VMManager;
            this.farmer = farmer;
        }
    }
}
