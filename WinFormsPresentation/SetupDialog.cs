using Shared;

namespace WinFormsPresentation
{
    /// <summary>
    /// Форма настройки фермера. Позволяет изменить данные фермера и сохранить их
    /// через переданный делегат обновления.
    /// </summary>
    public partial class SetupDialog : Form
    {
        private Action<FarmerInfoEventArgs> onUpdate;
        private int farmerID;

        /// <summary>
        /// Конструктор формы настройки фермера. Сохраняет делегат обновления
        /// и инициализирует компоненты формы.
        /// </summary>
        /// <param name="onUpdate">Делегат, который вызывается при сохранении изменений.</param>
        public SetupDialog(Action<FarmerInfoEventArgs> onUpdate)
        {
            this.onUpdate = onUpdate;
            InitializeComponent();
        }

        /// <summary>
        /// Заполняет поля формы данными фермера и открывает её.
        /// </summary>
        /// <param name="farmer">Данные фермера для настройки.</param>
        public void Show(FarmerDTO farmer)
        {
            farmerName.Text = farmer.farmerName;
            farmerSurname.Text = farmer.farmerSurname;
            phoneNumber.Text = farmer.phoneNumber;
            financialCapital.Text = farmer.finacialCapital.ToString();
            fieldSize.Text = farmer.fieldArea.ToString();
            farmAddress.Text = farmer.farmAddress;
            farmType.SelectedIndex = farmType.FindStringExact(farmer.farmType);
            registrationDate.Value = farmer.registrationDate.ToDateTime(TimeOnly.MinValue);

            farmerID = farmer.ID;

            Show();
        }

        /// <summary>
        /// Обработчик нажатия кнопки сохранения. Передаёт введённые данные через
        /// делегат обновления и закрывает форму.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void saveFarmer_Click(object sender, EventArgs e)
        {
            onUpdate?.Invoke(new FarmerInfoEventArgs(farmerID, farmerName.Text, farmerSurname.Text, phoneNumber.Text, financialCapital.Text, fieldSize.Text, farmAddress.Text, farmType.Text, DateOnly.FromDateTime(registrationDate.Value).ToString()));

            Close();
        }

        /// <summary>
        /// Обработчик нажатия клавиш в полях формы. По Enter подтверждает ввод
        /// и снимает фокус с поля.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события клавиатуры</param>
        private void LeaveEditingOnEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Validate())
                {
                    ActiveControl = null;
                    e.SuppressKeyPress = true;
                }
            }
        }

        /// <summary>
        /// Обработчик клика мышью по форме. Подтверждает ввод и снимает фокус с поля.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события мыши</param>
        private void LeaveEditingOnMouseClick(object sender, MouseEventArgs e)
        {
            if (Validate())
            {
                ActiveControl = null;
            }
        }
    }
}