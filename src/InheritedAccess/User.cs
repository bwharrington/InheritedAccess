namespace InheritedAccess
{

    public class User
    {
        public Guid Id;
        public string Name;

        public User(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }
    }
}
