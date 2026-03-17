namespace APBD_TASK2.Models
{
    public class User
    {
        private static int _nextid = 1;
        public int IdUser { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserType Type { get; set; }
        public User(string firstName, string lastName, UserType type)
        {
            IdUser = _nextid++;
            FirstName = firstName;
            LastName = lastName;
            Type = type;
        }
    }
}