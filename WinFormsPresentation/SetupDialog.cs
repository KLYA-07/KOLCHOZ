using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using Model;
using Shared;

namespace WinFormsPresentation
{
    public partial class SetupDialog : Form
    {
        private Action<FarmerInfoEventArgs> onUpdate;
        private int farmerID;
        /// <summary>
        /// Конструктор, который инициализирует форму настройки фермера: устанавливает изначальные значения всех полей формы
        /// </summary>
        /// <param name="farmer">Фермер, на основе которого инициализируется форма</param>
        public SetupDialog(Action<FarmerInfoEventArgs> onUpdate)
        {
            this.onUpdate = onUpdate;
            InitializeComponent();
        }

        /// <summary>
        /// Метод, настраивающий и отображающий форму настройки фермера
        /// </summary>
        /// <param name="farmer">Экземпляр фермера для настройки</param>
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
        /// Метод события нажатия на кнопку сохранения фермера, который в экземпляре переданного фермера обновляет все свойства
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveFarmer_Click(object sender, EventArgs e)
        {
            onUpdate?.Invoke(new FarmerInfoEventArgs(farmerID, farmerName.Text, farmerSurname.Text, phoneNumber.Text, financialCapital.Text, fieldSize.Text, farmAddress.Text, farmType.Text, DateOnly.FromDateTime(registrationDate.Value).ToString()));

            Close();
        }

        /// <summary>
        /// Метод события нажатия на клавишу всех полей формы, который принудительно подтвержает ввод при нажатии на Enter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// Метод события нажатия кнопки мыши по форме, который принудительно подтверждает ввод при нажатии вне данного поля
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeaveEditingOnMouseClick(object sender, MouseEventArgs e)
        {
            if (Validate())
            {
                ActiveControl = null;
            }
        }
    }
}
