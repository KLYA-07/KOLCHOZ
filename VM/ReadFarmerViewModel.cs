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
        private FarmerDTO farmer;
        public override VMType type
        {
            get
            {
                return VMType.ReadFarmer;
            }
        }

        public ReadFarmerViewModel(FarmerDTO farmer)
        {
            this.farmer = farmer;
        }
    }
}
