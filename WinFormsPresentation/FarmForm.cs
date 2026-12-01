using Model;
using BusinessLogic;
using Shared;

namespace WinFormsPresentation
{
    public partial class FarmForm : Form, IView
    {
        public event EventHandler<EventArgs> AddFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> RemoveFarmerEvent;
        public event EventHandler<FarmerInfoEventArgs> UpdateFarmerEvent;
        public event EventHandler<FarmerIDEventArgs> ReadFarmerEvent;
        public event EventHandler<ExchangeEventArgs> ExchangeEvent;
        public event EventHandler<FarmTypeEventArgs> FarmTypeEvent;

        private ReadDialog readDialog;
        private SetupDialog SetupDialog;
        private ExchangeDialog exchangeDialog;

        private List<int> farmersIDs;
        private bool hasError;
        private ReadPurpose readPurpose;

        /// <summary>
        /// Конструктор, который инициализирует основную форму: обновляет список фермеров
        /// </summary>
        /// <param name="logic"></param>
        public FarmForm()
        {
            InitializeComponent();

            farmType.SelectedIndex = 0;
            farmersIDs = new List<int>();

            readDialog = new ReadDialog();
        }

        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers)
        {
            farmType.SelectedIndex = 0;

            farmerList.Items.Clear();
            farmersIDs.Clear();
            foreach (FarmerDTO farmer in farmers)
            {
                farmerList.Items.Add($"{farmer.farmerName} {farmer.farmerSurname} ({farmer.finacialCapital})");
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
            if (readPurpose == ReadPurpose.Setup)
            {
                SetupDialog.Show(farmer);
            }
            else if(readPurpose == ReadPurpose.Read)
            {
                readDialog.Show(farmer);
            }
            else if(readPurpose == ReadPurpose.Exchange)
            {

            }
        }

        public void ShowError(string message)
        {
            hasError = true;

            DialogResult result = MessageBox.Show(message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers)
        {
            farmerList.Items.Clear();
            farmersIDs.Clear();
            foreach (FarmerDTO farmer in farmers)
            {
                farmerList.Items.Add($"{farmer.farmerName} {farmer.farmerSurname} ({farmer.finacialCapital})");
                farmersIDs.Add(farmer.ID);
            }
        }

        /// <summary>
        /// Метод события нажатия кнопки добавления фермера, который осуществляет бизнес-логику добавления фермера, открывает диалог настройки фермера и обновляет ListBox фермеров
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void addButton_Click(object sender, EventArgs e)
        {
            AddFarmerEvent?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Метод события нажатия кнопки изменения фермера, который открывает диалог настройки фермера и осуществляет бизнес-функцию изменения фермера
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void changeFarmer_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите одного фермера для настройки.", "Ошибка выбора", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            readToSetup = true;
            int id = farmersIDs[farmerList.SelectedIndex];

            ReadFarmerEvent?.Invoke(this, new FarmerIDEventArgs(id.ToString()));
        }

        /// <summary>
        /// Метод события нажатия кнопки удаления фермера, который осуществляет бизнес-функцию удаления фермера и обновляет ListBox фермеров
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// Метод события нажатия кнопки чтения фермера, который осуществляет бизнес-функцию чтения фермера и открывает диалог чтения фермера
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void readFarmer_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите одного фермера для настройки.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            readToSetup = false;
            int id = farmersIDs[farmerList.SelectedIndex];

            ReadFarmerEvent?.Invoke(this, new FarmerIDEventArgs(id.ToString()));
        }

        /// <summary>
        /// Метод события нажатия кнопки продажи урожая фермеров, который открывает диалог купли-продажи урожая фермеров и после подтверждения продажи осуществляет бизнес-функцию продажи в логике
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exchangeProduct_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count != 2)
            {
                MessageBox.Show("Выберите двух фермеров для осуществления купли-продажи.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int payerIndex = farmerList.SelectedIndices[0];
            int sellerIndex = farmerList.SelectedIndices[1];

            if (farmersCut != null)
            {
                payerIndex = farmersCut[farmerList.SelectedIndices[0]];
                sellerIndex = farmersCut[farmerList.SelectedIndices[1]];
            }

            Farmer payer = logic.ReadFarmer(payerIndex);
            Farmer seller = logic.ReadFarmer(sellerIndex);

            ExchangeDialog exchangeDialog = new ExchangeDialog(payer, seller);
            exchangeDialog.ShowDialog(this);

            do
            {
                if (exchangeDialog.DialogResult == DialogResult.OK)
                {
                    if (exchangeDialog.isOppositeOrder)
                    {
                        exchangeDialog.exchangeResult = logic.ExchangeField(sellerIndex, payerIndex, exchangeDialog.exchangeArea);
                    }
                    else
                    {
                        exchangeDialog.exchangeResult = logic.ExchangeField(payerIndex, sellerIndex, exchangeDialog.exchangeArea);
                    }

                    exchangeDialog.ShowDialog(this);
                }
            }
            while (exchangeDialog.DialogResult == DialogResult.OK);
        }

        /// <summary>
        /// Метод события нажатия на кнопку отображения группы фермеров по типу фермерства
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void groupByType_Click(object sender, EventArgs e)
        {
            if(farmType.SelectedIndex > 0)
            {
                farmersCut = logic.FarmTypeGroup(farmType.Text);
                farmersGroup = farmType.Text;
            }
            else
            {
                farmersCut = null;
                farmersGroup = null;
            }

            RefreshFarmersList();
        }
    }

    public enum ReadPurpose
    {
        Read, Setup, Exchange
    }
}
