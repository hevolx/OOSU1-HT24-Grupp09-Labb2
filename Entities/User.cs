namespace Entities
{
    public class User
    {
        // Egenskaper
        private string emailAddress { get; set; }
        private string password { get; set; }
        private string firstName { get; set; }
        private string lastName { get; set; }
        private string accessLevel { get; set; }
        private List<Rental> rentalHistory { get; set; }
        
        // Konstruktor
        public User(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            this.emailAddress = emailAddress;
            this.password = password;
            this.firstName = firstName;
            this.lastName = lastName;
            this.accessLevel = accessLevel;
            rentalHistory = new List<Rental>();
        }
        #region "Full properties"       
        public string EmailAddress
        {
            get { return emailAddress; }
            set { emailAddress = value; }
        }
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }
        public string AccessLevel
        {
            get { return accessLevel; }
            set { accessLevel = value; }
        }
        public List<Rental> RentalHistory
        {
            get { return rentalHistory; }
            set { rentalHistory = value; }
        }
        #endregion

        #region "Metoder"
        /// <summary>
        /// Verifierar om det angivna lösenordet matchar det lagrade lösenordet.
        /// </summary>
        /// <param name="enteredPassword">Det lösenord som ska verifieras mot det lagrade lösenordet.</param>
        /// <returns>Returerar true om lösenorden matchar, annars false.</returns>
        public bool VerifyPassword(string enteredPassword)
        {
            return password == enteredPassword;
        }

        /// <summary>
        /// Lägger till en ny hyrning i hyreshistoriken.
        /// </summary>
        /// <param name="rental">Instansen av hyresobjektet som ska läggas till i historiken.</param>
        public void AddRentalHistory(Rental rental)
        {
            RentalHistory.Add(rental);
        }
        #endregion
    }
}
