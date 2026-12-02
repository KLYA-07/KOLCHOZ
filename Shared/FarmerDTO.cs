namespace Shared
{
    /// <summary>
    /// DTO с данными фермера. Используется для передачи данных между View и презентером.
    /// </summary>
    public class FarmerDTO
    {
        /// <summary>
        /// Уникальный идентификатор фермера.
        /// </summary>
        public int ID { get; }

        /// <summary>
        /// Имя фермера.
        /// </summary>
        public string farmerName { get; }

        /// <summary>
        /// Фамилия фермера.
        /// </summary>
        public string farmerSurname { get; }

        /// <summary>
        /// Номер телефона.
        /// </summary>
        public string phoneNumber { get; }

        /// <summary>
        /// Финансовый капитал.
        /// </summary>
        public decimal finacialCapital { get; }

        /// <summary>
        /// Площадь земли.
        /// </summary>
        public float fieldArea { get; }

        /// <summary>
        /// Адрес хозяйства.
        /// </summary>
        public string farmAddress { get; }

        /// <summary>
        /// Тип хозяйства.
        /// </summary>
        public string farmType { get; }

        /// <summary>
        /// Дата регистрации.
        /// </summary>
        public DateOnly registrationDate { get; }

        /// <summary>
        /// Конструктор, создающий DTO только с ID.
        /// Нужен, когда во View передаётся только идентификатор фермера (например, для удаления).
        /// </summary>
        /// <param name="id">ID фермера.</param>
        public FarmerDTO(int id)
        {
            ID = id;
        }

        /// <summary>
        /// Конструктор для создания фермера
        /// </summary>
        /// <param name="farmerName">Имя</param>
        /// <param name="farmerSurname">Фамилия</param>
        /// <param name="phoneNumber">Телефон</param>
        /// <param name="finacialCapital">Финансовый капитал</param>
        /// <param name="fieldArea">Размер поля</param>
        /// <param name="farmAddress">Адрес</param>
        /// <param name="farmType">Тип хоз-ва</param>
        /// <param name="registrationDate">Дата регистрации</param>
        public FarmerDTO(int id, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate)
        {
            this.ID = id;
            this.farmerName = farmerName;
            this.farmerSurname = farmerSurname;
            this.phoneNumber = phoneNumber;
            this.finacialCapital = finacialCapital;
            this.fieldArea = fieldArea;
            this.farmAddress = farmAddress;
            this.farmType = farmType;
            this.registrationDate = registrationDate;
        }
    }
}