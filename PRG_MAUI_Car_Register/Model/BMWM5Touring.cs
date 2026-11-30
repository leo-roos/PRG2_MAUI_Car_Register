namespace PRG_MAUI_Car_Register.Model
{
    internal class BMWM5Touring : BMWM5
    {
        public BMWM5Touring(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel, doors)
        {
            Model = "M5 (G90)";
            Doors = 5;
            Hybrid = true;
            HybridRange = 65;
        }
    }
}
