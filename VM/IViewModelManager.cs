using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    /// <summary>
    /// Интерфейс менеджера ViewModel: управляет созданием, открытием и закрытием экранов.
    /// </summary>
    public interface IViewModelManager
    {
        /// <summary>
        /// Событие, возникающее при открытии ViewModel.
        /// </summary>
        event Action<ViewModel> ViewModelOpened;

        /// <summary>
        /// Событие, возникающее при закрытии ViewModel.
        /// </summary>
        event Action<ViewModel> ViewModelClosed;

        /// <summary>
        /// Открывает экран со списком всех фермеров.
        /// </summary>
        public void OpenAllFarmer();

        /// <summary>
        /// Открывает экран обмена для указанного фермера-плательщика.
        /// </summary>
        /// <param name="payerFarmer">DTO фермера-плательщика.</param>
        public void OpenExchange(FarmerDTO payerFarmer);

        /// <summary>
        /// Открывает экран просмотра данных фермера (только чтение).
        /// </summary>
        /// <param name="farmer">DTO фермера для отображения.</param>
        public void OpenReadFarmer(FarmerDTO farmer);

        /// <summary>
        /// Открывает экран настройки/редактирования фермера.
        /// </summary>
        /// <param name="farmer">DTO фермера для редактирования.</param>
        public void OpenSetupFarmer(FarmerDTO farmer);

        /// <summary>
        /// Закрывает указанную ViewModel.
        /// </summary>
        /// <param name="model">Закрываемая ViewModel.</param>
        public void CloseViewModel(ViewModel model);
    }
}