using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public interface IModel<T> where T : class
    {
        public event EventHandler DataChanged;
        /// <summary>
        /// Метод, добавляющий фермера в список фермеров
        /// </summary>
        /// <param name="farmer"></param>
        public void AddFarmer(string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate);

        /// <summary>
        /// Метод, удаляющий фермера из списка по заданному индексу
        /// </summary>
        /// <param name="farmerID">ID фермера</param>
        public void RemoveFarmer(int farmerID);

        /// <summary>
        /// Метод, предоставляющий доступ для чтения фермера
        /// </summary>
        /// <param name="farmerID">ID выбранного фермера</param>
        /// <returns></returns>
        public Farmer ReadFarmer(int farmerID);

        /// <summary>
        /// Метод, меняющий фермера в списке путем замены
        /// </summary>
        /// <param name="farmer">Экземпляр фермера, на которого нужно заменить</param>
        public void ChangeFarmer(int ID, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate);

        /// <summary>
        /// Метод, осуществляющий продажу земли между фермерами
        /// </summary>
        /// <param name="payerFarmerID">ID фермера-покупателя</param>
        /// <param name="sellerFarmerID">ID фермера-продавца</param>
        /// <param name="fieldArea">Площадь покупаемой земли</param>
        /// <returns>1:успешный обмен, 0:недостаточно средств, -1:недостаточно земли</returns>
        /// 
        public int ExchangeField(int payerFarmerID, int sellerFarmerID, float fieldArea, int cost);

        /// <summary>
        /// Метод, возвращающий список всех фермеров
        /// </summary>
        /// <returns>Список фермеров</returns>
        public List<Farmer> GetAllFarmers();

        /// <summary>
        /// Метод, осуществляющий сортировку списка фермеров по финансовому капиталу
        /// </summary>
        public List<Farmer> FarmTypeGroup(string farmType);
    }
}
