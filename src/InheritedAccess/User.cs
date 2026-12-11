namespace InheritedAccess
{
    public class User
    {
        private readonly Guid _id;
        private readonly string _name;

        public User(string name)
        {
            _id = Guid.NewGuid();
            _name = name;
        }

        public Guid GetId()
        {
            return _id;
        }

        public string GetName()
        {
            return _name;
        }
    }
}
