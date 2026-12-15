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
        public ObservableCollection<FarmerDTO> AllFarmersDTO { get; set; }
        public FarmerDTO CurrentFarmerDTO
        {
            get
            {
                return currentFarmerDTO;
            }
            set
            {
                if(currentFarmerDTO != value)
                {
                    currentFarmerDTO = value;
                    OnPropertyChanged();
                }
            }
        }
        private FarmerDTO currentFarmerDTO;

        public ObservableCollection<string> FarmTypes { get; set; }
        public string CurrentFarmType
        {
            get
            {
                return currentFarmType;
            }
            set
            {
                if(currentFarmType != value)
                {
                    currentFarmType = value;
                    OnPropertyChanged();
                }
            }
        }
        private string currentFarmType;

        public RelayCommand AddNewFarmerCommand { get; set; }
        public RelayCommand RemoveFarmerCommand { get; set; }
        public RelayCommand ReadFarmerCommand { get; set; }
        public RelayCommand SetupFarmerCommand { get; set; }
        public RelayCommand ExchangeCommand { get; set; }
        public RelayCommand FarmTypeGroupCommand { get; set; }
        
        private void RemoveFarmer() 
        {
            AllFarmersDTO.Remove(CurrentFarmerDTO);
            CurrentFarmerDTO = null;
        }
        private void AddFarmer()
        {
            CurrentFarmerDTO = new FarmerDTO(0, "Иван", "Иванов", "+1234567890", 10000, 20, "Улица Пушкина, дом Колотушкина", "Смешанный", DateOnly.FromDateTime(DateTime.Now));
            AllFarmersDTO.Add(CurrentFarmerDTO);
        }
        public void ReadFarmer()
        {

        }
        public AllFarmersViewModel(IModel model, IViewModelManager VMManager) 
        {
            this.model = model;
            this.VMManager = VMManager;

            AllFarmersDTO= new ObservableCollection<FarmerDTO>();
            CurrentFarmerDTO = new FarmerDTO(0);

            AddNewFarmerCommand = new RelayCommand(AddFarmer);
            RemoveFarmerCommand = new RelayCommand(RemoveFarmer);
        }
    }
}
