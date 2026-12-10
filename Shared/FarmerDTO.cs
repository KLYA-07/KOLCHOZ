using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>
    /// DTO с данными фермера. Используется для передачи данных между View и презентером.
    /// </summary>
    public class FarmerDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private int _ID;
        private string _farmerName;
        private string _farmerSurname;
        private string _phoneNumber;
        private decimal _finacialCapital;
        private float _fieldArea;
        private string _farmAddress;
        private string _farmType;
        private DateOnly _registrationDate;

        /// <summary>
        /// Уникальный идентификатор фермера.
        /// </summary>
        public int ID { 
            get { return _ID; }
            set { _ID = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Имя фермера.
        /// </summary>
        public string farmerName
        {
            get { return _farmerName; }
            set { _farmerName = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Фамилия фермера.
        /// </summary>
        public string farmerSurname
        {
            get { return _farmerSurname; }
            set { _farmerSurname = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Номер телефона.
        /// </summary>
        public string phoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Финансовый капитал.
        /// </summary>
        public decimal finacialCapital
        {
            get { return _finacialCapital; }
            set { _finacialCapital = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Площадь земли.
        /// </summary>
        public float fieldArea
        {
            get { return _fieldArea; }
            set { _fieldArea = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Адрес хозяйства.
        /// </summary>
        public string farmAddress
        {
            get { return _farmAddress; }
            set { _farmAddress = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Тип хозяйства.
        /// </summary>
        public string farmType
        {
            get { return _farmType; }
            set { _farmType = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Дата регистрации.
        /// </summary>
        public DateOnly registrationDate
        {
            get { return _registrationDate; }
            set { _registrationDate = value; OnPropertyChanged(); }
        }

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
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}