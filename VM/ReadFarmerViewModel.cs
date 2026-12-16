using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace VM
{
    public class ReadFarmerViewModel: ViewModel
    {
        private IViewModelManager VMManager;
        public override VMType type
        {
            get
            {
                return VMType.ReadFarmer;
            }
        }

        public FarmerDTO Farmer
        {
            get
            {
                return farmer;
            }
            set
            {
                if(farmer != value && value != null)
                {
                    farmer = value;
                    OnPropertyChanged();
                }
            }
        }
        private FarmerDTO farmer;

        public ReadFarmerViewModel(IViewModelManager VMManager, FarmerDTO farmer)
        {
            this.VMManager = VMManager;

            Farmer = farmer;
        }
    }
}
