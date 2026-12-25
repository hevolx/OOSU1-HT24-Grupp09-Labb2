using BusinessLayer;
using Entities;

namespace WebGUI
{
    public class MenuContext
    {
        public Session? session { get; set; }
        public Rental? currentRental { get; set; }
        public UserController userController { get; private set; }
        public VehicleController vehicleController { get; private set; }
        public StationController stationController { get; private set; }

        public MenuContext()
        {
            userController = new UserController();
            vehicleController = new VehicleController();
            stationController = new StationController();
        }

        public bool IsLoggedInAs(string accessLevel)
        {
            return session != null && session.User.AccessLevel == accessLevel;
        }

        public void Logout()
        {
            session = null;
            currentRental = null;
        }
    }
}
