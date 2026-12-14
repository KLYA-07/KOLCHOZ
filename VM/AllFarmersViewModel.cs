using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class AllFarmersViewModel: ViewModel
    {
        public ObservableCollection<FarmerDTO> FarmersDTO {  get; set; }
        private FarmerDTO newFarmerDTO;
        public FarmerDTO NewFarmerDTO
        {
            get
            {
                return this.newFarmerDTO;
            }
            set
            {
                newFarmerDTO = value;
                OnPropertyChanged("NewFarmerDTO")
            }
        }
    }
}
