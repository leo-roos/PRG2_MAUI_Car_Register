namespace PRG_MAUI_Car_Register.Model
{
    abstract class Car : Vehicle
    {
        private int doors;
        public Car(string registrationNumber, int yearModel, int doors) : base(registrationNumber, yearModel)
        {
            Doors = doors;
        }

        public override string GetDescription()
        {
            return $"Bil - {Manufacturer} {Model} ({YearModel}), Reg: {RegistrationNumber}, Antal dörrar: {Doors}";
        }

        public int Doors
        {
            get { return doors; }
            set
            {
                if (value < 1 || value > 6)
                {
                    throw new ArgumentException("Antal dörrar måste vara mellan 1 och 6.");
                }
                doors = value;
            }
        }
    }
}
