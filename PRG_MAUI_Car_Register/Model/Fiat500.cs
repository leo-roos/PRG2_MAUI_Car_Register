namespace PRG_MAUI_Car_Register.Model
{
    internal class Fiat500 : Car
    {
        public Fiat500(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel, doors)
        {
            Manufacturer = "Fiat";
            Model = "500";
        }

        public override string GetDescription()
        {
            return $"Mikrobil / Småbil - {Manufacturer} {Model} ({YearModel}), Reg: {RegistrationNumber}, Antal dörrar: {Doors}";
        }
    }
}
