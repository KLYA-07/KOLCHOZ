using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class FarmerIDEventArgs : EventArgs
    {
        public string ID { get; }

        public FarmerIDEventArgs(string ID)
        {
            this.ID = ID ?? string.Empty;
        }
    }
}
