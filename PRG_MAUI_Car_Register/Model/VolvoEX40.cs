namespace PRG_MAUI_Car_Register.Model
{
    internal class VolvoEX40 : Car
    {
        private bool electric;
        private int towingCapacity;

        public VolvoEX40(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel, doors)
        {
            Manufacturer = "Volvo";
            Model = "EX40";
            electric = true;
            towingCapacity = 1800;
        }

        public override string GetDescription()
        {
            return $"Kompakt SUV - {Manufacturer} {Model} ({YearModel}), Reg: {RegistrationNumber}, Antal dörrar: {Doors}\nElektrisk: {(Electric == true ? "ja" : "nej")}";
        }

        public bool Electric
        {
            get { return electric; }
        }
        public int TowingCapacity
        {
            get { return towingCapacity; }
        }
    }
}
