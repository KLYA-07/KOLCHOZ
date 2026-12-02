using DataAccessLayer;
using Model;
using Shared;

namespace BusinessLogic
{
    /// <summary>
    /// Класс логики для работы с фермерами. Через репозиторий сохраняет и читает данные,
    /// а через сервис выполняет обмен землёй и фильтрацию.
    /// </summary>
    public class Logic : IModel<Farmer>
    {
        public event EventHandler<FarmersEventArgs> DataChanged;
        private IRepository<Farmer> repository;
        private IBusinessService service;

        public Logic(IRepository<Farmer> repository, IBusinessService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public void AddFarmer(string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate)
        {
            Farmer farmer = new Farmer(0, farmerName, farmerSurname, phoneNumber, finacialCapital, fieldArea, farmAddress, farmType, registrationDate);

            repository.Create(farmer);

            OnDataChanged();
        }

        public void RemoveFarmer(int farmerID)
        {
            Farmer farmer = repository.ReadAll().Where(f => f.ID == farmerID).FirstOrDefault();

            if (farmer != null)
            {
                repository.Delete(farmer);

                OnDataChanged();
            }
        }

        public Farmer ReadFarmer(int farmerID)
        {
            return repository.ReadByID(farmerID);
        }

        public void ChangeFarmer(int ID, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate)
        {
            Farmer farmer = new Farmer(ID, farmerName, farmerSurname, phoneNumber, finacialCapital, fieldArea, farmAddress, farmType, registrationDate);
            repository.Update(farmer);

            OnDataChanged();
        }

        public List<Farmer> GetAllFarmers()
        {
            return repository.ReadAll().ToList();
        }

        public int ExchangeField(int payerFarmerID, int sellerFarmerID, float fieldArea, int cost)
        {
            Farmer payer = repository.ReadByID(payerFarmerID);
            Farmer seller = repository.ReadByID(sellerFarmerID);

            int result = service.DoFieldExchange(payer, seller, fieldArea, cost);

            if (result == 1)
            {
                repository.Update(payer);
                repository.Update(seller);

                OnDataChanged();
            }

            return result;
        }

        public List<Farmer> FarmTypeGroup(string farmType)
        {
            List<Farmer> farmers = repository.ReadAll().ToList();

            return service.GetFarmTypeGroup(farmers, farmType);
        }

        private void OnDataChanged()
        {
            DataChanged?.Invoke(this, new FarmersEventArgs(GetAllFarmers().Select(farmer => new FarmerDTO(farmer.ID, farmer.farmerName, farmer.farmerSurname, farmer.phoneNumber, farmer.finacialCapital, farmer.fieldArea, farmer.farmAddress, farmer.farmType, farmer.registrationDate)).ToList()));
        }
    }
}