
namespace InheritedAccess
{
    public class Entity
    {

        public Guid Id;
        public string Name;
        public Entity? Parent;

        readonly Dictionary<Guid, AccessGrant> _allowedUsers;

        public bool RollUp;


        public Entity(string name, bool rollUp = false, Entity? parentEntity = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Parent = parentEntity ?? null;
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

        public void SetUserGrant(Guid userId, AccessGrant? grant)
        {
            var setGrant = grant ?? AccessGrant.Read;
            _allowedUsers[userId] = setGrant; //Replaces any existing grant for the user
        }

        public bool CanAccess(Guid userId)
        {
            return _allowedUsers.ContainsKey(userId);
        }

        public AccessGrant? GetGrant(Guid userId)
        {
            if (_allowedUsers.TryGetValue(userId, out var grant))
            {
                return grant;
            }

            return null; // no grant on this entity for the user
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

        public override string ToString()
        {
            return $"{Name} (Id: {Id}, Parent: {Parent?.Name ?? "none"}, RollUp: {RollUp})";
        }
    }
}