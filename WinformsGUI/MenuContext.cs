using BusinessLayer;
using Entities;

namespace WinformsGUI
{
    public class MenuContext
    {
        public Session session { get; set; }
        public UserController userController { get; private set; }
        public VehicleController vehicleController { get; private set; }
        public StationController stationController { get; private set; }

        public MenuContext()
        {
            userController = new UserController();
            vehicleController = new VehicleController();
            stationController = new StationController();
        }
    }
}
