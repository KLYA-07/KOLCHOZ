using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class TradersIDsEventArgs : EventArgs
    {
        public string payerID { get; }
        public string sellerID { get; }

        public TradersIDsEventArgs(string payerID, string sellerID)
        {
            this.payerID = payerID ?? string.Empty;
            this.sellerID = sellerID ?? string.Empty;
        }
    }
}
