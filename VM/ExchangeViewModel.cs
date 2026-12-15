using Microsoft.EntityFrameworkCore.Metadata;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class ExchangeViewModel: ViewModel
    {
        private IModel model;
        private IViewModelManager VMManager;
        private FarmerDTO payerFarmer;
        private FarmerDTO sellerFarmer;

        public override VMType type
        {
            get
            {
                return VMType.Exchange;
            }
        }

        public ExchangeViewModel(IModel model, IViewModelManager VMManager, FarmerDTO payerFarmer, FarmerDTO sellerFarmer)
        {
            this.model = model;
            this.VMManager = VMManager;
            this.payerFarmer = payerFarmer;
            this.sellerFarmer = sellerFarmer;
        }
    }
}
