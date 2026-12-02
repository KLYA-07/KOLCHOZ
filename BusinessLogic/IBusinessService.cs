using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{

    public interface IBusinessService
    {
        /// <summary>
        /// Метод, осуществляющий продажу земли между фермерами.
        /// </summary>
        /// <param name="payer">Фермер-покупатель.</param>
        /// <param name="seller">Фермер-продавец.</param>
        /// <param name="fieldArea">Площадь покупаемой земли.</param>
        /// <param name="cost">Стоимость единицы земли.</param>
        /// <returns>1 — успешный обмен, 0 — недостаточно средств, -1 — недостаточно земли.</returns>
        public int DoFieldExchange(Farmer payer, Farmer seller, float fieldArea, int cost);

        /// <summary>
        /// Метод, осуществляющий фильтрацию списка фермеров по типу хозяйства.
        /// </summary>
        /// <param name="farmers">Список фермеров.</param>
        /// <param name="farmType">Тип хозяйства для фильтрации.</param>
        /// <returns>Список фермеров с указанным типом хозяйства.</returns>
        public List<Farmer> GetFarmTypeGroup(List<Farmer> farmers, string farmType);
    }
}