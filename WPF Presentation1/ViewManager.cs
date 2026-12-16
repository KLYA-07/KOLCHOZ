using System;
using System.Collections.Generic;
using VM;

namespace WPF_Presentation
{
    /// <summary>
    /// Менеджер представлений: связывает ViewModel с соответствующими окнами (View),
    /// открывает и закрывает окна при событиях ViewModelManager.
    /// </summary>
    public class ViewManager
    {
        private IViewModelManager VMManager;
        private Dictionary<ViewModel, View> VMtoView;
        private Dictionary<VMType, Func<View>> Views;

        /// <summary>
        /// Инициализирует менеджер представлений, создаёт ViewModelManager,
        /// подписывается на события открытия/закрытия ViewModel и регистрирует окна по типам VM.
        /// </summary>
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

        /// <summary>
        /// Запускает приложение, открывая экран со списком всех фермеров.
        /// </summary>
        public void Start()
        {
            VMManager.OpenAllFarmer();
        }

        /// <summary>
        /// Обработчик события открытия ViewModel: создаёт соответствующее окно,
        /// связывает его с ViewModel через DataContext и показывает.
        /// </summary>
        /// <param name="model">Открываемая ViewModel.</param>
        public void VM_Opened(ViewModel model)
        {
            View view = Views[model.type]();
            VMtoView.Add(model, view);
            view.DataContext = model;
            view.Show();
        }

        /// <summary>
        /// Обработчик события закрытия ViewModel: закрывает соответствующее окно и удаляет связь.
        /// </summary>
        /// <param name="model">Закрываемая ViewModel.</param>
        public void VM_Closed(ViewModel model)
        {
            VMtoView[model].Close();
            VMtoView.Remove(model);
        }
    }
}