using BusinessLogic;
using Model;
using Shared;
using System.Collections.ObjectModel;

namespace VM
{
    /// <summary>
    /// ViewModel экрана настройки (редактирования) данных фермера.
    /// Позволяет изменить поля фермера и сохранить изменения в модели.
    /// </summary>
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

        /// <summary>
        /// Имя фермера.
        /// </summary>
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (name != value && value != string.Empty)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        private string name;

        /// <summary>
        /// Фамилия фермера.
        /// </summary>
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

        /// <summary>
        /// Номер телефона фермера.
        /// </summary>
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

        /// <summary>
        /// Финансовый капитал фермера.
        /// </summary>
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

        /// <summary>
        /// Площадь поля фермера.
        /// </summary>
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

        /// <summary>
        /// Адрес фермы.
        /// </summary>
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

        /// <summary>
        /// Список доступных типов фермерства для выбора.
        /// </summary>
        public ObservableCollection<string> FarmTypes;

        /// <summary>
        /// Выбранный тип фермерства.
        /// </summary>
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

        /// <summary>
        /// Дата регистрации фермера.
        /// </summary>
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

        /// <summary>
        /// Команда сохранения изменений.
        /// </summary>
        public RelayCommand SaveCommand { get; set; }

        /// <summary>
        /// Инициализирует ViewModel редактирования фермера.
        /// </summary>
        /// <param name="model">Модель для работы с фермерами.</param>
        /// <param name="VMManager">Менеджер ViewModel для закрытия экрана.</param>
        /// <param name="farmer">DTO фермера, данные которого редактируются.</param>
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

        /// <summary>
        /// Сохраняет изменённые данные фермера в модель и закрывает экран.
        /// </summary>
        public void Save()
        {
            model.ChangeFarmer(farmer.ID, name, surname, phoneNumber, financialCapital, fieldArea, farmAddress, farmType, DateOnly.FromDateTime(registrationDate));

            VMManager.CloseViewModel(this);
        }
    }
}