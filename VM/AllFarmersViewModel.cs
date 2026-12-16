using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace VM
{
    /// <summary>
    /// ViewModel экрана со списком всех фермеров.
    /// Поддерживает добавление, удаление, просмотр, редактирование, обмен и фильтрацию по типу фермерства.
    /// </summary>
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

        /// <summary>
        /// Коллекция всех фермеров (DTO), отображаемая в списке.
        /// </summary>
        public ObservableCollection<FarmerDTO> AllFarmersDTO
        {
            get => allFarmersDTO;
            set
            {
                allFarmersDTO = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Текущий выбранный фермер в списке.
        /// </summary>
        public FarmerDTO CurrentFarmerDTO
        {
            get
            {
                return currentFarmerDTO;
            }
            set
            {
                if (currentFarmerDTO != value)
                {
                    currentFarmerDTO = value;
                    OnPropertyChanged();
                }
            }
        }
        private FarmerDTO currentFarmerDTO;

        /// <summary>
        /// Список доступных типов фермерства для фильтрации.
        /// </summary>
        public ObservableCollection<string> FarmTypes { get; set; }

        /// <summary>
        /// Выбранный тип фермерства для фильтрации.
        /// </summary>
        public string CurrentFarmType
        {
            get
            {
                return currentFarmType;
            }
            set
            {
                if (currentFarmType != value)
                {
                    currentFarmType = value;
                    OnPropertyChanged();
                }
            }
        }
        private string currentFarmType;

        /// <summary>
        /// Команда добавления нового фермера.
        /// </summary>
        public RelayCommand AddNewFarmerCommand { get; set; }

        /// <summary>
        /// Команда удаления выбранного фермера.
        /// </summary>
        public RelayCommand RemoveFarmerCommand { get; set; }

        /// <summary>
        /// Команда открытия экрана просмотра выбранного фермера.
        /// </summary>
        public RelayCommand ReadFarmerCommand { get; set; }

        /// <summary>
        /// Команда открытия экрана редактирования выбранного фермера.
        /// </summary>
        public RelayCommand SetupFarmerCommand { get; set; }

        /// <summary>
        /// Команда открытия экрана обмена для выбранного фермера.
        /// </summary>
        public RelayCommand ExchangeCommand { get; set; }

        /// <summary>
        /// Команда группировки/фильтрации списка по выбранному типу фермерства.
        /// </summary>
        public RelayCommand FarmTypeGroupCommand { get; set; }

        /// <summary>
        /// Инициализирует ViewModel списка фермеров.
        /// </summary>
        /// <param name="model">Модель для работы с фермерами.</param>
        /// <param name="VMManager">Менеджер ViewModel для открытия других экранов.</param>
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

        /// <summary>
        /// Вызывается при закрытии ViewModel: отписывается от событий модели.
        /// </summary>
        public override void OnClosed()
        {
            base.OnClosed();

            model.DataChanged -= OnDataChanged;
        }

        /// <summary>
        /// Обработчик изменения данных в модели: пересоздаёт коллекцию DTO.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события с обновлённым списком фермеров.</param>
        private void OnDataChanged(object sender, FarmersEventArgs e)
        {
            AllFarmersDTO = new ObservableCollection<FarmerDTO>(e.farmers);
        }

        /// <summary>
        /// Удаляет выбранного фермера из модели.
        /// </summary>
        private void RemoveFarmer()
        {
            if (currentFarmerDTO != null)
            {
                model.RemoveFarmer(CurrentFarmerDTO.ID);
            }
        }

        /// <summary>
        /// Добавляет нового фермера с тестовыми данными.
        /// </summary>
        private void AddFarmer()
        {
            model.AddFarmer("Иван", "Иванов", "+1234567890", 10000, 20, "Улица Пушкина, дом Колотушкина", "Смешанный", DateOnly.FromDateTime(DateTime.Now));
        }

        /// <summary>
        /// Открывает экран просмотра выбранного фермера.
        /// </summary>
        public void ReadFarmer()
        {
            if (CurrentFarmerDTO != null)
            {
                VMManager.OpenReadFarmer(CurrentFarmerDTO);
            }
        }

        /// <summary>
        /// Открывает экран редактирования выбранного фермера.
        /// </summary>
        public void SetupFarmer()
        {
            if (CurrentFarmerDTO != null)
            {
                VMManager.OpenSetupFarmer(CurrentFarmerDTO);
            }
        }

        /// <summary>
        /// Открывает экран обмена для выбранного фермера.
        /// </summary>
        public void MakeExchange()
        {
            if (CurrentFarmerDTO != null)
            {
                VMManager.OpenExchange(CurrentFarmerDTO);
            }
        }

        /// <summary>
        /// Фильтрует список фермеров по выбранному типу фермерства.
        /// </summary>
        public void FarmTypeGroup()
        {
            if (currentFarmType != "Все")
            {
                AllFarmersDTO = new ObservableCollection<FarmerDTO>(model.FarmTypeGroup(currentFarmType).Select(ToDTO));
            }
            else
            {
                AllFarmersDTO = new ObservableCollection<FarmerDTO>(model.GetAllFarmers().Select(ToDTO));
            }
        }

        /// <summary>
        /// Преобразует сущность Farmer в DTO.
        /// </summary>
        /// <param name="farmer">Сущность фермера.</param>
        /// <returns>DTO фермера.</returns>
        private FarmerDTO ToDTO(Farmer farmer)
        {
            return new FarmerDTO(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital, farmer.fieldArea, farmer.farmAddress, farmer.farmType, farmer.registrationDate);
        }
    }
}