using Model;
using Shared;

namespace WinFormsPresentation
{
    public partial class ReadDialog : Form
    {
        /// <summary>
        /// Конструктор, который инициализирует форму чтения фермера: представляет информацию о фермере в удобный пользователю вид
        /// </summary>
        /// <param name="farmer"></param>
        public ReadDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Метод, настраивающий и отображающий форму чтения фермера
        /// </summary>
        /// <param name="farmer">Экземпляр фермера для чтения</param>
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
