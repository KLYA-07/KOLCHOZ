namespace Shared
{
    /// <summary>
    /// Аргументы события, которые несут ID фермера.
    /// Используется, когда во View нужно передать только идентификатор.
    /// </summary>
    public class FarmerIDEventArgs : EventArgs
    {
        /// <summary>
        /// ID фермера.
        /// </summary>
        public string ID { get; }

        /// <summary>
        /// Создаёт аргументы события с указанным ID.
        /// Если ID равен null, записывается пустая строка.
        /// </summary>
        /// <param name="ID">ID фермера.</param>
        public FarmerIDEventArgs(string ID)
        {
            this.ID = ID ?? string.Empty;
        }
    }
}