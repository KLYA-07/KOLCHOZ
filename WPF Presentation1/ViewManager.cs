using VM;

namespace WPF_Presentation
{
    public class ViewManager
    {
        private IViewModelManager VMManager;
        private Dictionary<ViewModel, View> VMtoView;
        public ViewManager()
        {
            VMManager = new ViewModelManager();

            VMManager.ViewModelOpened += VM_Opened;
            VMManager.ViewModelClosed += VM_Closed;


        }

        public void VM_Opened(ViewModel model)
        {

        }

        public void VM_Closed(ViewModel model)
        {

        }
    }
}
