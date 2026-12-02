namespace Shared
{
    /// <summary>
    /// Интерфейс представления. Описывает события, которые View отправляет презентеру,
    /// и методы, которые презентер вызывает у View.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Событие добавления нового фермера.
        /// </summary>
        event EventHandler<EventArgs> AddFarmerEvent;

        /// <summary>
        /// Событие удаления фермера по ID.
        /// </summary>
        event EventHandler<FarmerIDEventArgs> RemoveFarmerEvent;

        /// <summary>
        /// Событие обновления данных фермера.
        /// </summary>
        event EventHandler<FarmerInfoEventArgs> UpdateFarmerEvent;

        /// <summary>
        /// Событие чтения фермера по ID.
        /// </summary>
        event EventHandler<FarmerIDEventArgs> ReadFarmerEvent;

        /// <summary>
        /// Событие обмена землёй между фермерами.
        /// </summary>
        event EventHandler<ExchangeEventArgs> ExchangeEvent;

        /// <summary>
        /// Событие выбора типа хозяйства для фильтрации.
        /// </summary>
        event EventHandler<FarmTypeEventArgs> FarmTypeEvent;

        /// <summary>
        /// Событие запроса фермера по ID для заполнения формы.
        /// </summary>
        event EventHandler<FarmerIDEventArgs> GetFarmerEvent;

        /// <summary>
        /// Событие запроса двух фермеров по ID для обмена.
        /// </summary>
        event EventHandler<TradersIDsEventArgs> GetTradersEvent;

        /// <summary>
        /// Показывает список всех фермеров.
        /// </summary>
        /// <param name="farmers">Список фермеров для отображения.</param>
        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers);

        /// <summary>
        /// Передаёт во View список доступных типов хозяйства.
        /// </summary>
        /// <param name="types">Список типов хозяйства.</param>
        public void SetFarmTypes(IReadOnlyList<string> types);

        /// <summary>
        /// Передаёт во View стоимость единицы земли.
        /// </summary>
        /// <param name="cost">Стоимость единицы земли.</param>
        public void SetFieldUnitCost(int cost);

        /// <summary>
        /// Показывает данные одного фермера.
        /// </summary>
        /// <param name="farmer">Данные фермера.</param>
        public void ReadFarmer(FarmerDTO farmer);

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        public void ShowError(string message);

        /// <summary>
        /// Показывает список фермеров, отфильтрованный по типу хозяйства.
        /// </summary>
        /// <param name="farmers">Список фермеров для отображения.</param>
        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers);

        /// <summary>
        /// Открывает настройку фермера и заполняет её данными выбранного фермера.
        /// </summary>
        /// <param name="farmer">Данные фермера.</param>
        public void SetupFarmer(FarmerDTO farmer);

        /// <summary>
        /// Передаёт во View двух фермеров для совершения обмена.
        /// </summary>
        /// <param name="payer">Фермер-покупатель.</param>
        /// <param name="seller">Фермер-продавец.</param>
        public void MakeAnExchange(FarmerDTO payer, FarmerDTO seller);
    }
}