using Shared;

namespace WinFormsPresentation
{
    /// <summary>
    /// Форма чтения данных фермера. Показывает информацию о выбранном фермере
    /// в удобном для пользователя виде (только для просмотра).
    /// </summary>
    public partial class ReadDialog : Form
    {
        /// <summary>
        /// Конструктор формы чтения фермера. Инициализирует компоненты формы.
        /// </summary>
        public ReadDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Заполняет поля формы данными фермера и открывает её.
        /// Внимание: текстовые поля дополняются через +=, поэтому при повторном
        /// показе формы без пересоздания текст будет накапливаться.
        /// </summary>
        /// <param name="farmer">Данные фермера для отображения.</param>
        public void Show(FarmerDTO farmer)
        {
            farmerName.Text += farmer.farmerName;
            farmerSurname.Text += farmer.farmerSurname;
            phoneNumber.Text += farmer.phoneNumber;
            financialCapital.Text += farmer.finacialCapital;
            fieldArea.Text += farmer.fieldArea;
            farmType.Text += farmer.farmType;
            farmAddress.Text += farmer.farmAddress;
            registrationDate.Text += farmer.registrationDate.ToString();

            Show();
        }
    }
}