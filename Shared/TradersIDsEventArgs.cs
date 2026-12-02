namespace Shared
{
    /// <summary>
    /// Аргументы события, которые несут ID двух фермеров — покупателя и продавца.
    /// Используется при запросе данных для обмена землёй.
    /// </summary>
    public class TradersIDsEventArgs : EventArgs
    {
        /// <summary>
        /// ID фермера-покупателя.
        /// </summary>
        public string payerID { get; }

        /// <summary>
        /// ID фермера-продавца.
        /// </summary>
        public string sellerID { get; }

        /// <summary>
        /// Создаёт аргументы события с ID покупателя и продавца.
        /// Если какое-то значение равно null, вместо него записывается пустая строка.
        /// </summary>
        /// <param name="payerID">ID фермера-покупателя.</param>
        /// <param name="sellerID">ID фермера-продавца.</param>
        public TradersIDsEventArgs(string payerID, string sellerID)
        {
            this.payerID = payerID ?? string.Empty;
            this.sellerID = sellerID ?? string.Empty;
        }
    }
}