namespace Model
{
    public class Farmer : IDomainObject
    {
        public int ID { get; set; }
        public string farmerName { get; set; }
        public string farmerSurname { get; set; }
        public string phoneNumber { get; set; }
        public decimal finacialCapital { get; set; }
        public float fieldArea { get; set; }
        public string farmAddress { get; set; }
        public string farmType { get; set; }
        public DateOnly registrationDate { get; set; }

        public Farmer()
        {

        }

        public Farmer(int ID, string farmerName, string farmerSurname, string phoneNumber, decimal finacialCapital, float fieldArea, string farmAddress, string farmType, DateOnly registrationDate)
        {
            this.ID = ID;
            this.farmerName = farmerName;
            this.farmerSurname = farmerSurname;
            this.phoneNumber = phoneNumber;
            this.finacialCapital = finacialCapital;
            this.fieldArea = fieldArea;
            this.farmAddress = farmAddress;
            this.farmType = farmType;
            this.registrationDate = registrationDate;
        }
    }
}
