using BusinessLogic;
using Microsoft.EntityFrameworkCore.Metadata;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class SetupFarmerViewModel : ViewModel
    {
        private IModel<Farmer> model;
        private IViewModelManager VMManager;
        private FarmerDTO farmer;
        public override VMType type
        {
            get
            {
                return VMType.SetupFarmer;
            }
        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if(name != value && value != string.Empty)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        private string name;

        public string Surname
        {
            get
            {
                return surname;
            }
            set
            {
                if (surname != value && value != string.Empty)
                {
                    surname = value;
                    OnPropertyChanged();
                }
            }
        }
        private string surname;

        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                if (phoneNumber != value && value != string.Empty)
                {
                    phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }
        private string phoneNumber;

        public decimal FinancialCapital
        {
            get
            {
                return financialCapital;
            }
            set
            {
                if (financialCapital != value)
                {
                    financialCapital = value;
                    OnPropertyChanged();
                }
            }
        }
        private decimal financialCapital;

        public float FieldArea
        {
            get
            {
                return fieldArea;
            }
            set
            {
                if (fieldArea != value)
                {
                    fieldArea = value;
                    OnPropertyChanged();
                }
            }
        }
        private float fieldArea;

        public string FarmAddress
        {
            get
            {
                return farmAddress;
            }
            set
            {
                if (farmAddress != value)
                {
                    farmAddress = value;
                    OnPropertyChanged();
                }
            }
        }
        private string farmAddress;

        public ObservableCollection<string> FarmTypes;
        public string CurrentFarmType
        {
            get
            {
                return farmType;
            }
            set
            {
                if (farmType != value)
                {
                    farmType = value;
                    OnPropertyChanged();
                }
            }
        }
        private string farmType;

        public DateTime RegistrationDate
        {
            get
            {
                return registrationDate;
            }
            set
            {
                if (registrationDate != value)
                {
                    registrationDate = value;
                    OnPropertyChanged();
                }
            }
        }
        private DateTime registrationDate;

        public RelayCommand SaveCommand { get; set; }


        public SetupFarmerViewModel(IModel<Farmer> model, IViewModelManager VMManager, FarmerDTO farmer)
        {
            this.model = model;
            this.VMManager = VMManager;
            this.farmer = farmer;

            FarmTypes = new ObservableCollection<string>() { "Все", "Растениеводство", "Скотоводство", "Пчеловодство", "Смешанный" };

            Name = farmer.farmerName;
            Surname = farmer.farmerSurname;
            PhoneNumber = farmer.phoneNumber;
            FinancialCapital = farmer.finacialCapital;
            FieldArea = farmer.fieldArea;
            FarmAddress = farmer.farmAddress;
            CurrentFarmType = farmer.farmType;
            RegistrationDate = farmer.registrationDate.ToDateTime(TimeOnly.MinValue);

            SaveCommand = new RelayCommand(Save);
        }

        public void Save()
        {
            model.ChangeFarmer(farmer.ID, name, surname, phoneNumber, financialCapital, fieldArea, farmAddress, farmType, DateOnly.FromDateTime(registrationDate));

            VMManager.CloseView(this);
        }
    }
}
