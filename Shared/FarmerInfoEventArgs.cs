using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class FarmerInfoEventArgs : EventArgs
    {
        public int ID { get; }
        public string farmerName { get; }
        public string farmerSurname { get; }
        public string phoneNumber { get; }
        public string finacialCapital { get; }
        public string fieldArea { get; }
        public string farmAddress { get; }
        public string farmType { get; }
        public string registrationDate { get; }

        public FarmerInfoEventArgs(int ID, string farmerName, string farmerSurname, string phoneNumber, string finacialCapital, string fieldArea, string farmAddress, string farmType, string registrationDate)
        {
            this.ID = ID;
            this.farmerName = farmerName ?? string.Empty;
            this.farmerSurname = farmerSurname ?? string.Empty;
            this.phoneNumber = phoneNumber ?? string.Empty;
            this.finacialCapital = finacialCapital ?? string.Empty;
            this.fieldArea = fieldArea ?? string.Empty;
            this.farmAddress = farmAddress ?? string.Empty;
            this.farmType = farmType ?? string.Empty;
            this.registrationDate = registrationDate ?? string.Empty;
        }
    }
}
