using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Класс бизнес-логики: выполняет обмен землёй между фермерами и фильтрацию по типу хозяйства.
    /// </summary>
    public class BusinessService : IBusinessService
    {
        public int DoFieldExchange(Farmer payer, Farmer seller, float fieldArea, int cost)
        {
            decimal sum = (decimal)(cost * fieldArea);

            if (payer.finacialCapital >= sum && seller.fieldArea >= fieldArea)
            {
                payer.finacialCapital -= sum;
                seller.finacialCapital += sum;

                payer.fieldArea += fieldArea;
                seller.fieldArea -= fieldArea;

                return 1;
            }
            else
            {
                if (seller.fieldArea < fieldArea)
                {
                    return -1;
                }
                else
                {
                    return 0;
                }
            }
        }

        public List<Farmer> GetFarmTypeGroup(List<Farmer> farmers, string farmType)
        {
            return farmers.Where(f => f.farmType == farmType).ToList();
        }
    }
}