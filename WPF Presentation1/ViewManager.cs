using VM;


namespace WPF_Presentation
{
    public class ViewManager
    {
        private IViewModelManager VMManager;
        private Dictionary<ViewModel, View> VMtoView;
        private Dictionary<VMType, Func<View>> Views;
        public ViewManager()
        {
            VMManager = new ViewModelManager();

            VMManager.ViewModelOpened += VM_Opened;
            VMManager.ViewModelClosed += VM_Closed;
            VMtoView = new Dictionary<ViewModel, View>();
            Views = new Dictionary<VMType, Func<View>>
            {
                {VMType.AllFarmers, ()=>new AllFarmersWindow()},
                {VMType.Exchange, ()=>new ExchangeWindow() },
                {VMType.ReadFarmer, ()=>new ReadFarmerWindow()  },
                {VMType.SetupFarmer,()=>new SetupFarmerWindow() }
            };

        }

        public void Start()
        {
            VMManager.OpenAllFarmer();
        }

        public void VM_Opened(ViewModel model)
        {
            View view = Views[model.type]();
            VMtoView.Add(model, view);
            view.DataContext = model;
            view.Show();
        }

        public void VM_Closed(ViewModel model)
        {
            VMtoView[model].Close();
            VMtoView.Remove(model);
        }
    }
}
