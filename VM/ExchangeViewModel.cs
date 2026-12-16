using BusinessLogic;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace VM
{
    /// <summary>
    /// ViewModel экрана обмена (покупки/продажи земли) между двумя фермерами.
    /// </summary>
    public class ExchangeViewModel : ViewModel
    {
        private IModel<Farmer> model;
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

        /// <summary>
        /// Фермер-плательщик (покупатель).
        /// </summary>
        public FarmerDTO PayerFarmer
        {
            get
            {
                return payerFarmer;
            }
            set
            {
                if (payerFarmer != null && payerFarmer != value)
                {
                    payerFarmer = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Фермер-продавец.
        /// </summary>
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

        /// <summary>
        /// Строка с информацией об оставшейся площади земли у продавца.
        /// </summary>
        public string FieldLeft
        {
            get
            {
                return "Площадь имеющейся земли: " + sellerFarmer.fieldArea.ToString();
            }
        }

        /// <summary>
        /// Количество гектаров, которое планируется купить.
        /// </summary>
        public int AreaToBuy
        {
            get
            {
                return areaToBuy;
            }
            set
            {
                if (areaToBuy != value && value >= 0)
                {
                    areaToBuy = value;
                    OnPropertyChanged();
                }
            }
        }
        private int areaToBuy;

        /// <summary>
        /// Строка с итоговой стоимостью покупки.
        /// </summary>
        public string TotalCost
        {
            get
            {
                return "Итоговая сумма: " + (areaToBuy * fieldUnitCost).ToString();
            }
        }

        /// <summary>
        /// Строка с ценой за гектар.
        /// </summary>
        public string FieldUnitCost
        {
            get
            {
                return "Цена за гектар: " + fieldUnitCost.ToString();
            }
        }

        /// <summary>
        /// Команда смены ролей покупателя и продавца.
        /// </summary>
        public RelayCommand SwitchCommand { get; set; }

        /// <summary>
        /// Команда выполнения обмена.
        /// </summary>
        public RelayCommand ExchangeCommand { get; set; }

        /// <summary>
        /// Инициализирует ViewModel экрана обмена.
        /// </summary>
        /// <param name="model">Модель для работы с фермерами.</param>
        /// <param name="VMManager">Менеджер ViewModel для закрытия экрана.</param>
        /// <param name="payerFarmer">DTO фермера-плательщика.</param>
        /// <param name="sellerFarmer">DTO фермера-продавца.</param>
        public ExchangeViewModel(IModel<Farmer> model, IViewModelManager VMManager, FarmerDTO payerFarmer, FarmerDTO sellerFarmer)
        {
            this.model = model;
            this.VMManager = VMManager;
            this.payerFarmer = payerFarmer;
            this.sellerFarmer = sellerFarmer;

            SwitchCommand = new RelayCommand(Switch);
            ExchangeCommand = new RelayCommand(Exchange);
        }

        /// <summary>
        /// Меняет местами фермера-плательщика и фермера-продавца.
        /// </summary>
        public void Switch()
        {
            FarmerDTO payer = SellerFarmer;
            SellerFarmer = PayerFarmer;
            PayerFarmer = payer;
        }

        /// <summary>
        /// Выполняет обмен (покупку земли) и закрывает экран при успехе.
        /// </summary>
        public void Exchange()
        {
            if (model.ExchangeField(payerFarmer.ID, sellerFarmer.ID, AreaToBuy, fieldUnitCost) == 1)
            {
                VMManager.CloseViewModel(this);
            }
        }
    }
}