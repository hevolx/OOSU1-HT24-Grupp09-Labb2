using BusinessLayer;
using Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Vi använder en menykontext för att användaren inte ska nå innehåller i databasen direkt,
    /// istället går det indirekt till en kontroller som använder en repository för att nå databasen.
    /// Man kan kortfattat säga att MenyKontext används för att logiken mellan programmet ska fungera.
    /// </summary>
    public class MenuContext
    {
        public Session session { get; set; }
        public UserController userController { get; set; }
        public PersonController personController { get; set; }
        public AccountController accountController { get; set; }
        public StationController stationController { get; set; }
        public VehicleController vehicleController { get; set; }
        public ValidationController validationController { get; set; }

        public MenuContext()
        {
            userController = new UserController();
            personController = new PersonController();
            accountController = new AccountController();
            stationController = new StationController();
            vehicleController = new VehicleController();
            validationController = new ValidationController();
        }
    }
}
