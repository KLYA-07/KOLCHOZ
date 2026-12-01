using System.ComponentModel;
using BusinessLogic;
using Model;
using Shared;

namespace WinFormsPresentation
{
    public partial class ExchangeDialog : Form
    {
        private FarmerDTO payer;
        private FarmerDTO seller;

        private int cost;
        private Action<ExchangeEventArgs> onExchange;

        /// <summary>
        /// Конструктор, который инициализирует форму осуществления купли-продажи между двумя фермерами: устанавливает изначальные значения всех полей формы
        /// </summary>
        /// <param name="payer">Фермер-покупатель</param>
        /// <param name="seller">Фермер-продавец</param>
        public ExchangeDialog(Action<ExchangeEventArgs> onExchange)
        {
            this.onExchange = onExchange;

            InitializeComponent();

            fieldArea.Text = "0";
        }

        /// <summary>
        /// Метод, настраивающий и отображающий форму обмена землей фермеров
        /// </summary>
        /// <param name="cost">Цена за гектар земли</param>
        /// <param name="payer">Экземпляр фермера-покупателя</param>
        /// <param name="seller">Экземпляр фермера-продавца</param>
        public void Show(int cost, FarmerDTO payer, FarmerDTO seller)
        {
            this.payer = payer;
            this.seller = seller;

            this.cost = cost;

            Refresh();

            fieldCost.Text = fieldCost.Text.Split(":").First() + ": " + cost.ToString();

            Show();
        }

        /// <summary>
        /// Метод события нажатия кнопки переворота продажи, который меняет местами фермеров и обновляет форму
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void switchButton_Click(object sender, EventArgs e)
        {
            FarmerDTO temp = payer;

            payer = seller;
            seller = temp;

            Refresh();
        }

        /// <summary>
        /// Метод, который обновляет форму и корректирует значение количества выбранного продукта
        /// </summary>
        private void Refresh()
        {
            payerName.Text = payerName.Text.Split(':').First() + ": " + payer.farmerName;
            sellerName.Text = sellerName.Text.Split(':').First() + ": " + seller.farmerName;

            financialCapital.Text = financialCapital.Text.Split(':').First() + ": " + payer.finacialCapital.ToString();

            totalFieldArea.Text = totalFieldArea.Text.Split(":").First() + ":\n" + seller.fieldArea.ToString();

            UpdateSum();
        }


        /// <summary>
        /// Метод, который обновляет итоговую сумму покупки
        /// </summary>
        private void UpdateSum()
        {
            if (int.TryParse(fieldArea.Text, out int exchangeArea))
            {
                exchangeSum.Text = exchangeSum.Text.Split(':').First() + ": " + (cost * exchangeArea).ToString();
            }
            else
            {
                exchangeSum.Text = exchangeSum.Text.Split(':').First() + ": " + "Ошибка ввода";
            }
        }

        /// <summary>
        /// Метод события нажатия кнопки продажи, который переводит выполнение кода на основную форму, где выполняется логика продажи и возвращение в эту форму
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exchangeButton_Click(object sender, EventArgs e)
        {
            onExchange?.Invoke(new ExchangeEventArgs(payer.ID.ToString(), seller.ID.ToString(), fieldArea.Text));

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

        private void fieldArea_TextChanged(object sender, EventArgs e)
        {
            UpdateSum();
        }
    }
}
