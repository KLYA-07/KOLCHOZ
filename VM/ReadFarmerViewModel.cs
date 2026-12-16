using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace VM
{
    public class ReadFarmerViewModel: ViewModel
    {
        private IViewModelManager VMManager;
        public override VMType type
        {
            get
            {
                return VMType.ReadFarmer;
            }
        }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }
        public string FinancialCapital { get; set; }
        public string FieldArea { get; set; }
        public string FarmAddress { get; set; }
        public string FarmType { get; set; }
        public string RegistrationDate { get; set; }

        public FarmerDTO Farmer
        {
            get
            {
                return farmer;
            }
            set
            {

            }
        }
        private FarmerDTO farmer;

        public ReadFarmerViewModel(IViewModelManager VMManager, FarmerDTO farmer)
        {
            this.VMManager = VMManager;

            Name = "Имя фермера: " + farmer.farmerName;
            Surname = "Фамилия фермера: " + farmer.farmerSurname;
            PhoneNumber = "Номер телефона: " + farmer.phoneNumber;
            FinancialCapital = "Финансовый капитал: " + farmer.finacialCapital.ToString();
            FieldArea = "Площадь поля: " + farmer.fieldArea.ToString();
            FarmAddress = "Адрес фермы: " + farmer.farmAddress.ToString();
            FarmType = "Тип фермерства: " + farmer.farmType.ToString();
            RegistrationDate = "Дата регистрации: " +  farmer.registrationDate.ToString();
        }
    }
}
