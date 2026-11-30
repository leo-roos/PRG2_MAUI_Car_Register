using PRG_MAUI_Car_Register.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace PRG_MAUI_Car_Register.ViewModel
{
    public class MainPageViewModel
    {
        private static MainPageViewModel _instance;
        public static MainPageViewModel Instance => _instance ??= new MainPageViewModel();

        public ObservableCollection<Vehicle> VehicleList { get; set; }
        public ICommand ViewFilterCommand { get; }

        public MainPageViewModel()
        {
            VehicleList = new ObservableCollection<Vehicle>();
            VehicleList.Add(new BMWM5Sedan("ABC123", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC124", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC125", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC126", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC127", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC128", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC129", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC120", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC133", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC134", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC135", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC136", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC137", 2026, 4));
            VehicleList.Add(new BMWM5Sedan("ABC138", 2026, 4));
            VehicleList.Add(new Truck("ABC139", "Volvo", "FH 500", 2026, 15000));
            VehicleList.Add(new Truck("ABC130", "Volvo", "FH 500", 2026, 15000));
            VehicleList.Add(new MC("ABC141", "Yamaha", "MT-07", 2026, 700));
            VehicleList.Add(new MC("ABC142", "Yamaha", "MT-07", 2026, 700));

            ViewFilterCommand = new Command<string>(async (type) =>
            {
                string pageRoute = string.Empty;
                switch (type)
                {
                    case "car":
                        pageRoute = "CarsPage";
                        break;
                    case "truck":
                        pageRoute = "TrucksPage";
                        break;
                    case "mc":
                        pageRoute = "MotorCyclesPage";
                        break;
                    default:
                        break;
                }

                if (pageRoute == string.Empty)
                {
                    throw new ArgumentOutOfRangeException(nameof(type));
                }
                await Shell.Current.GoToAsync($"//{pageRoute}");
            });
        }
    }
}