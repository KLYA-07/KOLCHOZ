namespace Shared
{
    /// <summary>
    /// Аргументы события с полными данными фермера.
    /// Используется при обновлении фермера: все поля приходят строками из View.
    /// </summary>
    public class FarmerInfoEventArgs : EventArgs
    {
        /// <summary>
        /// ID фермера.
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
        /// Финансовый капитал в виде строки.
        /// </summary>
        public string finacialCapital { get; }

        /// <summary>
        /// Площадь земли в виде строки.
        /// </summary>
        public string fieldArea { get; }

        /// <summary>
        /// Адрес хозяйства.
        /// </summary>
        public string farmAddress { get; }

        /// <summary>
        /// Тип хозяйства.
        /// </summary>
        public string farmType { get; }

        /// <summary>
        /// Дата регистрации в виде строки.
        /// </summary>
        public string registrationDate { get; }

        /// <summary>
        /// Создаёт аргументы события с данными фермера.
        /// Если какое-то строковое поле равно null, вместо него записывается пустая строка.
        /// </summary>
        /// <param name="ID">ID фермера.</param>
        /// <param name="farmerName">Имя фермера.</param>
        /// <param name="farmerSurname">Фамилия фермера.</param>
        /// <param name="phoneNumber">Номер телефона.</param>
        /// <param name="finacialCapital">Финансовый капитал в виде строки.</param>
        /// <param name="fieldArea">Площадь земли в виде строки.</param>
        /// <param name="farmAddress">Адрес хозяйства.</param>
        /// <param name="farmType">Тип хозяйства.</param>
        /// <param name="registrationDate">Дата регистрации в виде строки.</param>
        public FarmerInfoEventArgs(int ID, string farmerName, string farmerSurname, string phoneNumber, string finacialCapital, string fieldArea, string farmAddress, string farmType, string registrationDate)
        {
            this.ID = ID;
            this.farmerName = farmerName ?? string.Empty;
            this.farmerSurname = farmerSurname ?? string.Empty;
            this.phoneNumber = phoneNumber ?? string.Empty;
            this.finacialCapital = finacialCapital ?? string.Empty;
            this.fieldArea = fieldArea ?? string.Empty;
            this.farmAddress = farmAddress ?? string.Empty;
            this.farmType = farmType ?? string.Empty;
            this.registrationDate = registrationDate ?? string.Empty;
        }
    }
}