using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ExchangeEventArgs : EventArgs
    {
        public string payerFarmerID;
        public string sellerFarmerID;
        public string fieldArea;

        public ExchangeEventArgs(string payerFarmerID, string sellerFarmerID, string fieldArea)
        {
            this.payerFarmerID = payerFarmerID ?? string.Empty;
            this.sellerFarmerID = sellerFarmerID ?? string.Empty;
            this.fieldArea = fieldArea ?? string.Empty;
        }
    }
}
