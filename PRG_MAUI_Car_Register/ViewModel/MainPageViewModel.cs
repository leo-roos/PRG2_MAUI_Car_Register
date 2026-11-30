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
            VehicleList.Add(new Car("ABC123", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC124", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC125", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC126", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC127", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC128", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC129", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC120", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC133", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC134", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC135", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC136", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC137", "BMW", "M5", 2026, 4));
            VehicleList.Add(new Car("ABC138", "BMW", "M5", 2026, 4));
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