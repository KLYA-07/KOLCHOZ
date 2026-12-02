namespace Shared
{
    /// <summary>
    /// Аргументы события выбора типа хозяйства.
    /// Хранит выбранный тип хозяйства в виде строки.
    /// </summary>
    public class FarmTypeEventArgs : EventArgs
    {
        /// <summary>
        /// Выбранный тип хозяйства.
        /// </summary>
        public string farmType;

        /// <summary>
        /// Создаёт аргументы события с указанным типом хозяйства.
        /// Если тип равен null, записывается пустая строка.
        /// </summary>
        /// <param name="farmType">Тип хозяйства.</param>
        public FarmTypeEventArgs(string farmType)
        {
            this.farmType = farmType ?? string.Empty;
        }
    }
}