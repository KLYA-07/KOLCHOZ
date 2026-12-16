using Model;
using Ninject;
using BusinessLogic;
using Shared;
using System.Text.Unicode;

namespace VM
{
    public class ViewModelManager: IViewModelManager
    {
        private IModel<Farmer> model;
        public event Action<ViewModel> ViewModelOpened;
        public event Action<ViewModel> ViewModelClosed;
        public void OpenAllFarmer()
        {
            ViewModelOpened?.Invoke(new AllFarmersViewModel(model, this));
        }
        public void OpenExchange(FarmerDTO payerFarmer)
        {
            List<Farmer> farmers = model.GetAllFarmers().Where(f => f.ID != payerFarmer.ID).ToList();
            Farmer sellerFarmer = farmers[new Random().Next(0, farmers.Count)];
            FarmerDTO sellerDTO = new FarmerDTO(sellerFarmer.ID, sellerFarmer.farmerName, sellerFarmer.farmerSurname, sellerFarmer.phoneNumber, sellerFarmer.finacialCapital, sellerFarmer.fieldArea, sellerFarmer.farmAddress, sellerFarmer.farmType, sellerFarmer.registrationDate);

            ViewModelOpened?.Invoke(new ExchangeViewModel(model, this, payerFarmer, sellerDTO));
        }
        public void OpenReadFarmer(FarmerDTO farmer)
        {
            ViewModelOpened?.Invoke(new ReadFarmerViewModel(this, farmer));
        }
        public void OpenSetupFarmer(FarmerDTO farmer)
        {
            ViewModelOpened?.Invoke(new SetupFarmerViewModel(model, this, farmer));
        }
        public void CloseViewModel(ViewModel model)
        {
            ViewModelClosed?.Invoke(model);
        }
        public ViewModelManager()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            model = kernel.Get<IModel<Farmer>>();
        }
    }
}
