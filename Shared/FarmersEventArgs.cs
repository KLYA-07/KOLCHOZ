namespace Shared
{
    /// <summary>
    /// Аргументы события, которые несут список фермеров (в виде DTO).
    /// Используется, когда во View нужно передать список всехз фермеров.
    /// </summary>
    public class FarmersEventArgs : EventArgs
    {
        /// <summary>
        /// Список фермеров для передачи.
        /// </summary>
        public IReadOnlyList<FarmerDTO> farmers;

        /// <summary>
        /// Создаёт аргументы события со списком фермеров.
        /// </summary>
        /// <param name="farmers">Список фермеров.</param>
        public FarmersEventArgs(IReadOnlyList<FarmerDTO> farmers)
        {
            this.farmers = farmers;
        }
    }
}
