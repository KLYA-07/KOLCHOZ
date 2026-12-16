using BusinessLogic;
using Microsoft.EntityFrameworkCore.Metadata;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    public class ExchangeViewModel: ViewModel
    {
        private IModel<Farmer>  model;
        private IViewModelManager VMManager;
        private FarmerDTO payerFarmer;
        private FarmerDTO sellerFarmer;
        private int fieldUnitCost = 1525;

        public override VMType type
        {
            get
            {
                return VMType.Exchange;
            }
        }

        public FarmerDTO PayerFarmer
        {
            get
            {
                return payerFarmer;
            }
            set
            {
                if(payerFarmer != null && payerFarmer != value)
                {
                    payerFarmer = value;
                    OnPropertyChanged();
                }
            }
        }

        public FarmerDTO SellerFarmer
        {
            get
            {
                return sellerFarmer;
            }
            set
            {
                if (sellerFarmer != null && sellerFarmer != value)
                {
                    sellerFarmer = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FieldLeft
        {
            get
            {
                return "Площадь имеющейся земли: " + sellerFarmer.fieldArea.ToString();
            }
        }

        public int AreaToBuy
        {
            get
            {
                return areaToBuy;
            }
            set
            {
                if(areaToBuy != value && value >= 0)
                {
                    areaToBuy = value;
                    OnPropertyChanged();
                }
            }
        }
        private int areaToBuy;

        public string TotalCost
        {
            get
            {
                return "Итоговая сумма: " + (areaToBuy * fieldUnitCost).ToString();
            }
        }

        public string FieldUnitCost
        {
            get
            {
                return "Цена за гектар: " + fieldUnitCost.ToString();
            }
        }

        public RelayCommand SwitchCommand { get; set; }
        public RelayCommand ExchangeCommand { get; set; }

        public ExchangeViewModel(IModel<Farmer> model, IViewModelManager VMManager, FarmerDTO payerFarmer, FarmerDTO sellerFarmer)
        {
            this.model = model;
            this.VMManager = VMManager;
            this.payerFarmer = payerFarmer;
            this.sellerFarmer = sellerFarmer;

            SwitchCommand = new RelayCommand(Switch);
            ExchangeCommand = new RelayCommand(Exchange);
        }

        public void Switch()
        {
            FarmerDTO payer = SellerFarmer;
            SellerFarmer = PayerFarmer;
            PayerFarmer = payer;
        }

        public void Exchange()
        {
            if(model.ExchangeField(payerFarmer.ID, sellerFarmer.ID, AreaToBuy, fieldUnitCost) == 1)
            {
                VMManager.CloseView(this);
            }
        }
    }
}
