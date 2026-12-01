namespace Shared
{
    public interface IView
    {
        event EventHandler<EventArgs> AddFarmerEvent;
        event EventHandler<FarmerIDEventArgs> RemoveFarmerEvent;
        event EventHandler<FarmerInfoEventArgs> UpdateFarmerEvent;
        event EventHandler<FarmerIDEventArgs> ReadFarmerEvent;
        event EventHandler<ExchangeEventArgs> ExchangeEvent;
        event EventHandler<FarmTypeEventArgs> FarmTypeEvent;
        event EventHandler<FarmerIDEventArgs> GetFarmerEvent;
        event EventHandler<TradersIDsEventArgs> GetTradersEvent;

        public void ShowFarmers(IReadOnlyList<FarmerDTO> farmers);
        public void SetFarmTypes(IReadOnlyList<string> types);
        public void SetFieldUnitCost(int cost);
        public void ReadFarmer(FarmerDTO farmer);
        public void ShowError(string message);
        public void ShowFarmersGroup(IReadOnlyList<FarmerDTO> farmers);
        public void SetupFarmer(FarmerDTO farmer);
        public void MakeAnExchange(FarmerDTO payer, FarmerDTO seller);
    }
}
