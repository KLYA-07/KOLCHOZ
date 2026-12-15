using Model;
using Ninject;
using BusinessLogic;

namespace VM
{
    public class ViewModelManager: IViewModelManager
    {
        private IModel<Farmer> model;
        public event Action<ViewModel> ViewModelOpened;
        public event Action<ViewModel> ViewModelClosed;
        public void OpenAllFarmer()
        {
            ViewModelOpened?.Invoke(new AllFarmersViewModel());

        }
        public void OpenExchange()
        {
            ViewModelOpened?.Invoke(new ExchangeViewModel());
        }
        public void OpenReadFarmer()
        {
            ViewModelOpened?.Invoke(new ReadFarmerViewModel());
        }
        public void OpenSetupFarmer()
        {
            ViewModelOpened?.Invoke(new SetupFarmerViewModel());
        }
        public void CloseView(ViewModel model)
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
