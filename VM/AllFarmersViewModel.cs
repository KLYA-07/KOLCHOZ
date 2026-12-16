using BusinessLogic;
using Microsoft.EntityFrameworkCore.Metadata;
using Model;
using Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography.Xml;

namespace VM
{
    public class AllFarmersViewModel : ViewModel
    {
        private IModel<Farmer> model;
        private IViewModelManager VMManager;
        public override VMType type
        {
            get
            {
                return VMType.AllFarmers;
            } 
        }

        private ObservableCollection<FarmerDTO> allFarmersDTO = new();
        public ObservableCollection<FarmerDTO> AllFarmersDTO
        {
            get => allFarmersDTO;
            set 
            { 
                allFarmersDTO = value; 
                OnPropertyChanged(); 
            }
        }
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

        public AllFarmersViewModel(IModel<Farmer> model, IViewModelManager VMManager)
        {
            this.model = model;
            this.VMManager = VMManager;

            model.DataChanged += OnDataChanged;

            FarmTypes = new ObservableCollection<string>() { "Все", "Растениеводство", "Скотоводство", "Пчеловодство", "Смешанный" };
            CurrentFarmType = FarmTypes[0];

            AllFarmersDTO = new ObservableCollection<FarmerDTO>(model.GetAllFarmers().Select(ToDTO));

            AddNewFarmerCommand = new RelayCommand(AddFarmer);
            RemoveFarmerCommand = new RelayCommand(RemoveFarmer);
            ReadFarmerCommand = new RelayCommand(ReadFarmer);
            SetupFarmerCommand = new RelayCommand(SetupFarmer);
            ExchangeCommand = new RelayCommand(MakeExchange);
            FarmTypeGroupCommand = new RelayCommand(FarmTypeGroup);
        }

        public override void OnClosed()
        {
            base.OnClosed();

            model.DataChanged -= OnDataChanged;
        }

        private void OnDataChanged(object sender, FarmersEventArgs e)
        {
            AllFarmersDTO = new ObservableCollection<FarmerDTO>(e.farmers);
        }

        private void RemoveFarmer() 
        {
            if(currentFarmerDTO != null)
            {
                model.RemoveFarmer(CurrentFarmerDTO.ID);
            }
        }
        private void AddFarmer()
        {
            model.AddFarmer("Иван", "Иванов", "+1234567890", 10000, 20, "Улица Пушкина, дом Колотушкина", "Смешанный", DateOnly.FromDateTime(DateTime.Now));
        }
        public void ReadFarmer()
        {
            if(CurrentFarmerDTO != null)
            {
                VMManager.OpenReadFarmer(CurrentFarmerDTO);
            }
        }
        public void SetupFarmer()
        {
            if(CurrentFarmerDTO != null)
            {
                VMManager.OpenSetupFarmer(CurrentFarmerDTO);
            }
        }
        public void MakeExchange()
        {
            if (CurrentFarmerDTO != null)
            {
                VMManager.OpenExchange(CurrentFarmerDTO);
            }
        }

        public void FarmTypeGroup()
        {
            if(currentFarmType != string.Empty)
            {
                AllFarmersDTO = new ObservableCollection<FarmerDTO>(model.FarmTypeGroup(currentFarmType).Select(ToDTO));
            }
            else
            {
                AllFarmersDTO = new ObservableCollection<FarmerDTO>(model.GetAllFarmers().Select(ToDTO));
            }
        }

        private FarmerDTO ToDTO(Farmer farmer)
        {
            return new FarmerDTO(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital, farmer.fieldArea, farmer.farmAddress, farmer.farmType, farmer.registrationDate);
        }
    }
}
