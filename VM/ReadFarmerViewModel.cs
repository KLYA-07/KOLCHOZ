using Shared;

namespace VM
{
    /// <summary>
    /// ViewModel экрана просмотра данных фермера (только чтение).
    /// </summary>
    public class ReadFarmerViewModel : ViewModel
    {
        private IViewModelManager VMManager;

        public override VMType type
        {
            get
            {
                return VMType.ReadFarmer;
            }
        }

        /// <summary>
        /// Отображаемый фермер.
        /// </summary>
        public FarmerDTO Farmer
        {
            get
            {
                return farmer;
            }
            set
            {
                if (farmer != value && value != null)
                {
                    farmer = value;
                    OnPropertyChanged();
                }
            }
        }
        private FarmerDTO farmer;

        /// <summary>
        /// Инициализирует ViewModel просмотра фермера.
        /// </summary>
        /// <param name="VMManager">Менеджер ViewModel.</param>
        /// <param name="farmer">DTO фермера для отображения.</param>
        public ReadFarmerViewModel(IViewModelManager VMManager, FarmerDTO farmer)
        {
            this.VMManager = VMManager;

            Farmer = farmer;
        }
    }
}