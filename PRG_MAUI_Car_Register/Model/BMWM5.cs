namespace PRG_MAUI_Car_Register.Model
{
    abstract class BMWM5 : Car
    {
        private bool hybrid;
        private int hybridRange;

        public BMWM5(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel, doors)
        {
            Manufacturer = "BMW";
            Model = "M5";
        }

        public override string GetDescription()
        {
            return $"Sedan - {Manufacturer} {Model} ({YearModel}), Reg: {RegistrationNumber}, Antal dörrar: {Doors}\nHybrid: {(hybrid == true ? "ja" : "nej")}, Räckvidd hybrid: {hybridRange}km";
        }

        public bool Hybrid
        {
            get
            {
                return hybrid;
            }
            set
            {
                if (hybrid != value)
                {
                    hybrid = value;
                }
            }
        }
        public int HybridRange
        {
            get
            {
                return hybridRange;
            }
            set
            {
                if (hybridRange != value)
                {
                    hybridRange = value;
                }
            }
        }
    }
}
