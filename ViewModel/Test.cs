using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class Test: ViewModel
    {
        public ObservableCollection<FarmerDTO> FarmersDTO { set; get; }
        
        private FarmerDTO _farmerDTO;
        public FarmerDTO farmerDTO
        {
            get
            {
                return _farmerDTO;
            }
            set
            {
                _farmerDTO = value;
                OnPropertyChanged("farmerDTO");
            }
        }
    
    }
}
