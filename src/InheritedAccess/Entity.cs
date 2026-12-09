
namespace InheritedAccess
{
    public class Entity
    {

        public Guid Id;
        public string Name;
        public Entity? Parent;

        readonly Dictionary<Guid, AccessGrant> _allowedUsers;

        public bool RollUp;


        public Entity(string name, bool rollUp = false, Entity? entity = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Parent = entity ?? null;
            RollUp = rollUp;
            _allowedUsers = new Dictionary<Guid, AccessGrant>();
        }

        public Entity? GetParent()
        {
            return Parent;
        }

        public Guid GetId()
        {
            return Id;
        }

        public string GetName()
        {
            return Name;
        }

        public void AddUserGrant(Guid userId, AccessGrant grant)
        {
            _allowedUsers[userId] = grant; //Replaces any existing grant for the user
        }

        public bool CanAccess(Guid userId)
        {
            return _allowedUsers.ContainsKey(userId);
        }

        public bool ResolveInheritedAccessIterative(Guid userId)
        {
            var current = this;
            while(current != null)
            {
                if(current._allowedUsers.ContainsKey(userId))
                {
                    return true;
                }
                //Stop if rollUp is false at the current node
                if (!current.RollUp)
                {
                    break;
                }

                current = current.Parent;
            }

            return false;
        }

        public bool ResolveInheritedAccessRecursive(Guid userId)
        {
            if (_allowedUsers.ContainsKey(userId))
            {
                return true;
            }

            //Stop if rollUp is false at the current node
            if (!RollUp || Parent == null)
            {
                return false;
            }

            return Parent.ResolveInheritedAccessRecursive(userId);        
        }

    }
}