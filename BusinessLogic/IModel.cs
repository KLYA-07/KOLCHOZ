using Model;
using Shared;

namespace BusinessLogic
{
    public interface IModel<T> where T : class
    {
        /// <summary>
        /// Событие, которое срабатывает при изменении данных.
        /// </summary>
        public event EventHandler<FarmersEventArgs> DataChanged;

        /// <summary>
        /// Добавляет нового фермера в список.
        /// </summary>
        /// <param name="farmerName">Имя фермера.</param>
        /// <param name="farmerSurname">Фамилия фермера.</param>
        /// <param name="phoneNumber">Номер телефона.</param>
        /// <param name="finacialCapital">Финансовый капитал.</param>
        /// <param name="fieldArea">Площадь земли.</param>
        /// <param name="farmAddress">Адрес хозяйства.</param>
        /// <param name="farmType">Тип хозяйства.</param>
        /// <param name="registrationDate">Дата регистрации.</param>
        public void AddFarmer(string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate);

        /// <summary>
        /// Удаляет фермера из списка по его ID.
        /// </summary>
        /// <param name="farmerID">ID фермера.</param>
        public void RemoveFarmer(int farmerID);

        /// <summary>
        /// Возвращает фермера по его ID.
        /// </summary>
        /// <param name="farmerID">ID фермера.</param>
        /// <returns>Найденный фермер.</returns>
        public Farmer ReadFarmer(int farmerID);

        /// <summary>
        /// Меняет данные фермера по его ID.
        /// </summary>
        /// <param name="ID">ID фермера.</param>
        /// <param name="farmerName">Новое имя.</param>
        /// <param name="farmerSurname">Новая фамилия.</param>
        /// <param name="phoneNumber">Новый номер телефона.</param>
        /// <param name="finacialCapital">Новый финансовый капитал.</param>
        /// <param name="fieldArea">Новая площадь земли.</param>
        /// <param name="farmAddress">Новый адрес хозяйства.</param>
        /// <param name="farmType">Новый тип хозяйства.</param>
        /// <param name="registrationDate">Новая дата регистрации.</param>
        public void ChangeFarmer(int ID, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate);

        /// <summary>
        /// Продаёт землю от одного фермера другому.
        /// </summary>
        /// <param name="payerFarmerID">ID фермера-покупателя.</param>
        /// <param name="sellerFarmerID">ID фермера-продавца.</param>
        /// <param name="fieldArea">Площадь покупаемой земли.</param>
        /// <param name="cost">Стоимость единицы земли.</param>
        /// <returns>1 — успешный обмен, 0 — недостаточно средств, -1 — недостаточно земли.</returns>
        public int ExchangeField(int payerFarmerID, int sellerFarmerID, float fieldArea, int cost);

        /// <summary>
        /// Возвращает список всех фермеров.
        /// </summary>
        /// <returns>Список фермеров.</returns>
        public List<Farmer> GetAllFarmers();

        /// <summary>
        /// Возвращает список фермеров с указанным типом хозяйства.
        /// </summary>
        /// <param name="farmType">Тип хозяйства для фильтрации.</param>
        /// <returns>Список фермеров с нужным типом хозяйства.</returns>
        public List<Farmer> FarmTypeGroup(string farmType);
    }
}