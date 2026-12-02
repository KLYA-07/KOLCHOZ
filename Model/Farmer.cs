namespace Model
{
    /// <summary>
    /// Сущность фермера. Хранит личные данные, капитал, площадь земли,
    /// адрес, тип хозяйства и дату регистрации.
    /// </summary>
    public class Farmer : IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор фермера.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Имя фермера.
        /// </summary>
        public string farmerName { get; set; }

        /// <summary>
        /// Фамилия фермера.
        /// </summary>
        public string farmerSurname { get; set; }

        /// <summary>
        /// Номер телефона фермера.
        /// </summary>
        public string phoneNumber { get; set; }

        /// <summary>
        /// Финансовый капитал фермера.
        /// </summary>
        public decimal finacialCapital { get; set; }

        /// <summary>
        /// Площадь земли фермера.
        /// </summary>
        public float fieldArea { get; set; }

        /// <summary>
        /// Адрес хозяйства.
        /// </summary>
        public string farmAddress { get; set; }

        /// <summary>
        /// Тип хозяйства (растениеводство, скотоводство и т.д.).
        /// </summary>
        public string farmType { get; set; }

        /// <summary>
        /// Дата регистрации фермера.
        /// </summary>
        public DateOnly registrationDate { get; set; }

        /// <summary>
        /// Пустой конструктор. Нужен для EF и создания объекта без данных.
        /// </summary>
        public Farmer() { }

        /// <summary>
        /// Создаёт фермера с указанными данными.
        /// </summary>
        /// <param name="ID">Уникальный идентификатор фермера.</param>
        /// <param name="farmerName">Имя фермера.</param>
        /// <param name="farmerSurname">Фамилия фермера.</param>
        /// <param name="phoneNumber">Номер телефона.</param>
        /// <param name="finacialCapital">Финансовый капитал.</param>
        /// <param name="fieldArea">Площадь земли.</param>
        /// <param name="farmAddress">Адрес хозяйства.</param>
        /// <param name="farmType">Тип хозяйства.</param>
        /// <param name="registrationDate">Дата регистрации.</param>
        public Farmer(int ID, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate)
        {
            this.ID = ID;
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