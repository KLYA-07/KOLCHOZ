using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VM
{
    /// <summary>
    /// Перечисление типов ViewModel, определяющее назначение конкретной VM в приложении.
    /// </summary>
    public enum VMType
    {
        /// <summary>ViewModel для экрана со списком всех фермеров.</summary>
        AllFarmers,

        /// <summary>ViewModel для экрана обмена/операций.</summary>
        Exchange,

        /// <summary>ViewModel для экрана просмотра данных фермера (только чтение).</summary>
        ReadFarmer,

        /// <summary>ViewModel для экрана настройки/редактирования фермера.</summary>
        SetupFarmer
    }
}