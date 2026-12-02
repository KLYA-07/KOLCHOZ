using Shared;

namespace WinFormsPresentation
{
    /// <summary>
    /// Главная форма WinForms-представления. Реализует интерфейс IView:
    /// показывает список фермеров и отправляет события презентеру при действиях пользователя.
    /// </summary>
    public partial class FarmForm : Form, IView
    {
        public event EventHandler<EventArgs> AddFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> RemoveFarmerEvent;
        public event EventHandler<FarmerInfoEventArgs> UpdateFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> ReadFarmerEvent;
        public event EventHandler<ExchangeEventArgs> ExchangeEvent;
        public event EventHandler<FarmTypeEventArgs> FarmTypeEvent;
        public event EventHandler<FarmerIDEventArgs> GetFarmerEvent;
        public event EventHandler<TradersIDsEventArgs> GetTradersEvent;

        private List<int> farmersIDs;
        private int fieldUnitCost;

        /// <summary>
        /// Конструктор формы. Инициализирует компоненты, выбирает первый тип хозяйства
        /// в списке и создаёт пустой список ID фермеров.
        /// </summary>
        public FarmForm()
        {
            InitializeComponent();

            farmType.SelectedIndex = 0;
            farmersIDs = new List<int>();
        }

        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers)
        {
            farmType.SelectedIndex = 0;

            farmerList.Items.Clear();
            farmersIDs.Clear();
            foreach (FarmerDTO farmer in farmers)
            {
                farmerList.Items.Add($"{farmer.farmerName} {farmer.farmerSurname} ({farmer.finacialCapital}) - {farmer.farmType}");
                farmersIDs.Add(farmer.ID);
            }
        }

        public void SetFarmTypes(IReadOnlyList<string> types)
        {
            farmType.Items.Clear();

            foreach(string type in types)
            {
                farmType.Items.Add(type);
            }
        }

        public void ReadFarmer(FarmerDTO farmer)
        {
            ReadDialog readDialog = new ReadDialog();
            readDialog.Show(farmer);
        }

        public void SetupFarmer(FarmerDTO farmer)
        {
            SetupDialog setupDialog = new SetupDialog((FarmerInfoEventArgs farmerArgs) => UpdateFarmerEvent?.Invoke(this, farmerArgs));
            setupDialog.Show(farmer);
        }

        public void ShowError(string message)
        {
            DialogResult result = MessageBox.Show(message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers)
        {
            farmerList.Items.Clear();
            farmersIDs.Clear();
            foreach (FarmerDTO farmer in farmers)
            {
                farmerList.Items.Add($"{farmer.farmerName} {farmer.farmerSurname} ({farmer.finacialCapital}) - {farmer.farmType}");
                farmersIDs.Add(farmer.ID);
            }
        }

        public void MakeAnExchange(FarmerDTO payer, FarmerDTO seller)
        {
            ExchangeDialog exchangeDialog = new ExchangeDialog((ExchangeEventArgs exchangeArgs) => ExchangeEvent?.Invoke(this, exchangeArgs));
            exchangeDialog.Show(fieldUnitCost, payer, seller);
        }

        public void SetFieldUnitCost(int cost)
        {
            fieldUnitCost = cost;
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления фермера. Вызывает событие добавления,
        /// которое обрабатывает презентер.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void addButton_Click(object sender, EventArgs e)
        {
            AddFarmerEvent?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обработчик нажатия кнопки изменения фермера. Проверяет, что выбран ровно один фермер,
        /// и вызывает событие запроса фермера для настройки.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void changeFarmer_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите одного фермера для настройки.", "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = farmersIDs[farmerList.SelectedIndex];

            GetFarmerEvent?.Invoke(this, new FarmerIDEventArgs(id.ToString()));
        }

        /// <summary>
        /// Обработчик нажатия кнопки удаления фермера. Проверяет выбор, спрашивает подтверждение
        /// и вызывает событие удаления фермера.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void removeButton_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count == 1)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранного фермера?", "Подтверждение выбора", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int id = farmersIDs[farmerList.SelectedIndex];

                    RemoveFarmerEvent?.Invoke(this, new FarmerIDEventArgs(id.ToString()));
                }
            }
            else
            {
                MessageBox.Show("Выберите одного фермера для удаления.", "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки чтения фермера. Проверяет, что выбран ровно один фермер,
        /// и вызывает событие чтения фермера.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void readFarmer_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите одного фермера для настройки.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = farmersIDs[farmerList.SelectedIndex];

            ReadFarmerEvent?.Invoke(this, new FarmerIDEventArgs(id.ToString()));
        }

        /// <summary>
        /// Обработчик нажатия кнопки обмена землёй. Проверяет, что выбраны два фермера,
        /// и вызывает событие запроса данных для обмена.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void exchangeProduct_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 2)
            {
                MessageBox.Show("Выберите двух фермеров для осуществления купли-продажи.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int payerID = farmersIDs[farmerList.SelectedIndices[0]];
            int sellerID = farmersIDs[farmerList.SelectedIndices[1]];

            GetTradersEvent?.Invoke(this, new TradersIDsEventArgs(payerID.ToString(), sellerID.ToString()));
        }

        /// <summary>
        /// Обработчик нажатия кнопки фильтрации. Вызывает событие выбора типа хозяйства,
        /// передавая выбранный тип из списка.
        /// </summary>
        /// <param name="sender">Объект отправителя</param>
        /// <param name="e">Аргументы события</param>
        private void groupByType_Click(object sender, EventArgs e)
        {
            FarmTypeEvent?.Invoke(this, new FarmTypeEventArgs(farmType.Text));
        }
    }
}
