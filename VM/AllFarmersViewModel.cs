using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore.Metadata;

namespace VM
{
    public class AllFarmersViewModel : ViewModel
    {
        private IModel model;
        private IViewModelManager VMManager;
        public override VMType type 
        {
            get
            {
                return VMType.AllFarmers;
            } 
        }
        public ObservableCollection<FarmerDTO> FarmersDTO {  get; set; }
        public FarmerDTO CurrentFarmerDTO { set; get; }
        private FarmerDTO currentFarmerDTO;
        public RelayCommand AddNewFarmerCommand { get; set; }
        public RelayCommand RemoveFarmerCommand { get; set; }
        
        private void RemoveFarmer() 
        {
            FarmersDTO.Remove(CurrentFarmerDTO);
            CurrentFarmerDTO = null;
        }
        private void AddFarmer()
        {
            CurrentFarmerDTO = new FarmerDTO(0, "Иван", "Иванов", "+1234567890", 10000, 20, "Улица Пушкина, дом Колотушкина", "Смешанный", DateOnly.FromDateTime(DateTime.Now));
            FarmersDTO.Add(CurrentFarmerDTO);
        }
        public void ReadFarmer()
        {

        }
        public AllFarmersViewModel(IModel model, IViewModelManager VMManager) 
        {
            this.model = model;
            this.VMManager = VMManager;

            FarmersDTO= new ObservableCollection<FarmerDTO>();
            CurrentFarmerDTO = new FarmerDTO(0);

            AddNewFarmerCommand = new RelayCommand(AddFarmer);
            RemoveFarmerCommand = new RelayCommand(RemoveFarmer);
        }
    }
}
