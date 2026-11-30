using Model;
using BusinessLogic;
using Shared;

namespace WinFormsPresentation
{
    public partial class FarmForm : Form, IView
    {
        private IModel logic;

        private List<int> farmersCut;
        private string farmersGroup;

        /// <summary>
        /// Конструктор, который инициализирует основную форму: обновляет список фермеров
        /// </summary>
        /// <param name="logic"></param>
        public FarmForm()
        {
            InitializeComponent();

            this.logic = logic;

            farmType.SelectedIndex = 0;

            RefreshFarmersList();
        }

        /// <summary>
        /// Метод, который обновляет ListBox фермеров
        /// </summary>
        public void RefreshFarmersList()
        {
            farmerList.Items.Clear();

            if(farmersCut == null)
            {
                foreach (string farmer in logic.AllFarmers)
                {
                    farmerList.Items.Add(farmer);
                }
            }
            else
            {
                foreach (int index in farmersCut)
                {
                    farmerList.Items.Add(logic.AllFarmers[index]);
                }
            }
        }

        /// <summary>
        /// Метод события нажатия кнопки добавления фермера, который осуществляет бизнес-логику добавления фермера, открывает диалог настройки фермера и обновляет ListBox фермеров
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void addButton_Click(object sender, EventArgs e)
        {
            Farmer farmer = new Farmer();
            logic.AddFarmer(farmer);

            SetupFarmer(logic.AllFarmers.Count - 1, true);

            if(farmersCut != null)
            {
                farmersCut = logic.FarmTypeGroup(farmersGroup);
            }
            RefreshFarmersList();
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
                MessageBox.Show("Выберите одного фермера для настройки.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetupFarmer(farmerList.SelectedIndex, false);

            if (farmersCut != null)
            {
                farmersCut = logic.FarmTypeGroup(farmersGroup);
            }
            RefreshFarmersList();
        }

        /// <summary>
        /// Метод, который инициализирует и открывает форму настройки фермера и после её закрытия изменяет фермера в логике
        /// </summary>
        /// <param name="index">Индекс выбранного фермера (сущности)</param>
        private void SetupFarmer(int index, bool isNew)
        {
            Farmer neededfarmer;

            if (isNew)
            {
                neededfarmer = logic.ReadFarmer(index);
            }
            else
            {
                if(farmersCut != null)
                {
                    neededfarmer = logic.ReadFarmer(farmersCut[index]);
                }
                else
                {
                    neededfarmer = logic.ReadFarmer(index);
                }
            }

            Farmer sendFarmer = new Farmer()
            {
                ID = neededfarmer.ID,
                farmerName = neededfarmer.farmerName,
                farmerSurname = neededfarmer.farmerSurname,
                registrationDate = neededfarmer.registrationDate,
                finacialCapital = neededfarmer.finacialCapital,
                farmAddress = neededfarmer.farmAddress,
                farmType = neededfarmer.farmType,
                fieldArea = neededfarmer.fieldArea,
                phoneNumber = neededfarmer.phoneNumber
            };

            SetupDialog setupDialog = new SetupDialog(sendFarmer);
            setupDialog.ShowDialog(this);

            logic.ChangeFarmer(sendFarmer);

            RefreshFarmersList();
        }

        /// <summary>
        /// Метод события нажатия кнопки удаления фермера, который осуществляет бизнес-функцию удаления фермера и обновляет ListBox фермеров
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void removeButton_Click(object sender, EventArgs e)
        {
            if (farmerList.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранных фермеров?", "Ошибка ввода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    for (int i = farmerList.SelectedItems.Count - 1; i >= 0; i--)
                    {
                        if(farmersCut != null)
                        {
                            logic.RemoveFarmer(farmersCut[farmerList.Items.IndexOf(farmerList.SelectedItems[i])]);
                        }
                        else
                        {
                            logic.RemoveFarmer(farmerList.Items.IndexOf(farmerList.SelectedItems[i]));
                        }
                    }
                }

                if (farmersCut != null)
                {
                    farmersCut = logic.FarmTypeGroup(farmersGroup);
                }
                RefreshFarmersList();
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

            Farmer farmer;

            if(farmersCut != null)
            {
                farmer = logic.ReadFarmer(farmersCut[farmerList.SelectedIndex]);
            }
            else
            {
                farmer = logic.ReadFarmer(farmerList.SelectedIndex);
            }

            ReadDialog readDialog = new ReadDialog(farmer);
            readDialog.ShowDialog(this);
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
}
