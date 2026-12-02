namespace Shared
{
    /// <summary>
    /// Аргументы события обмена землёй между фермерами.
    /// Хранит ID покупателя, ID продавца и площадь земли в виде строк.
    /// </summary>
    public class ExchangeEventArgs : EventArgs
    {
        /// <summary>
        /// ID фермера-покупателя.
        /// </summary>
        public string payerFarmerID;

        /// <summary>
        /// ID фермера-продавца.
        /// </summary>
        public string sellerFarmerID;

        /// <summary>
        /// Площадь покупаемой земли.
        /// </summary>
        public string fieldArea;

        /// <summary>
        /// Создаёт аргументы события обмена. Если какое-то значение null,
        /// вместо него записывается пустая строка.
        /// </summary>
        /// <param name="payerFarmerID">ID фермера-покупателя.</param>
        /// <param name="sellerFarmerID">ID фермера-продавца.</param>
        /// <param name="fieldArea">Площадь покупаемой земли.</param>
        public ExchangeEventArgs(string payerFarmerID, string sellerFarmerID, string fieldArea)
        {
            this.payerFarmerID = payerFarmerID ?? string.Empty;
            this.sellerFarmerID = sellerFarmerID ?? string.Empty;
            this.fieldArea = fieldArea ?? string.Empty;
        }
    }
}