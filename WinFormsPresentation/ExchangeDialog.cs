using Shared;

namespace WinFormsPresentation
{
    /// <summary>
    /// Форма обмена землёй между двумя фермерами. Показывает данные покупателя
    /// и продавца, позволяет выбрать площадь и отправить запрос на обмен.
    /// </summary>
    public partial class ExchangeDialog : Form
    {
        private FarmerDTO payer;
        private FarmerDTO seller;

        private int cost;
        private Action<ExchangeEventArgs> onExchange;

        /// <summary>
        /// Конструктор формы обмена. Сохраняет делегат обмена, инициализирует
        /// компоненты формы и ставит площадь обмена в 0.
        /// </summary>
        /// <param name="onExchange">Делегат, который вызывается при подтверждении обмена.</param>
        public ExchangeDialog(Action<ExchangeEventArgs> onExchange)
        {
            this.onExchange = onExchange;

            InitializeComponent();

            fieldArea.Text = "0";
        }

        /// <summary>
        /// Заполняет форму данными покупателя, продавца и стоимостью единицы земли,
        /// затем показывает её.
        /// </summary>
        /// <param name="cost">Цена за гектар земли.</param>
        /// <param name="payer">Данные фермера-покупателя.</param>
        /// <param name="seller">Данные фермера-продавца.</param>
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
        /// Обработчик нажатия кнопки переворота сделки. Меняет местами покупателя
        /// и продавца и обновляет форму.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void switchButton_Click(object sender, EventArgs e)
        {
            FarmerDTO temp = payer;

            payer = seller;
            seller = temp;

            Refresh();
        }

        /// <summary>
        /// Обновляет все поля формы: имена фермеров, капитал покупателя,
        /// площадь земли продавца и итоговую сумму.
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
        /// Пересчитывает итоговую сумму обмена по введённой площади и стоимости.
        /// Если площадь введена неправильно, показывает «Ошибка ввода».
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
        /// Обработчик нажатия кнопки обмена. Отправляет через делегат ID фермеров
        /// и площадь и закрывает форму.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void exchangeButton_Click(object sender, EventArgs e)
        {
            onExchange?.Invoke(new ExchangeEventArgs(payer.ID.ToString(), seller.ID.ToString(), fieldArea.Text));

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

        /// <summary>
        /// Обработчик изменения текста в поле площади. Пересчитывает итоговую сумму.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void fieldArea_TextChanged(object sender, EventArgs e)
        {
            UpdateSum();
        }
    }
}