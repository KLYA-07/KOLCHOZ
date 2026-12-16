using Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VM
{
    /// <summary>
    /// Базовый класс для всех ViewModel. Реализует INotifyPropertyChanged
    /// и предоставляет общий механизм уведомления об изменении свойств.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Тип ViewModel, определяющий её назначение.
        /// </summary>
        public abstract VMType type { get; }

        /// <summary>
        /// Событие, возникающее при изменении значения свойства.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства. По умолчанию подставляется имя вызывающего члена.</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// Вызывается при закрытии ViewModel для освобождения ресурсов или отписки от событий.
        /// </summary>
        public virtual void OnClosed()
        {

        }
    }
}