namespace PRG_MAUI_Car_Register.Model
{
    internal class BMWM5Sedan : BMWM5
    {
        public BMWM5Sedan(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel, doors)
        {
            Model = "M5 (G99)";
            Doors = 4;
            Hybrid = true;
            HybridRange = 68;
        }
    }
}
