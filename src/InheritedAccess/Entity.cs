
namespace InheritedAccess
{
    public class Entity
    {

        public Guid Id;
        public string Name;
        public Entity? Parent;

        readonly HashSet<Guid> _allowedUsers; 


        public Entity(string name, Entity? entity = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Parent = entity ?? null;
            _allowedUsers = [];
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

        public void AddUsers(IEnumerable<Guid> userIds)
        {
             _allowedUsers.UnionWith(userIds);
        }

        public bool CanAccess(Guid userId)
        {
            return _allowedUsers.Contains(userId);
        }

        public bool ResolveInheritedAccessIterative(Guid userId)
        {
            var current = this;
            while(current != null)
            {
                if(current._allowedUsers.Contains(userId))
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        public bool ResolveInheritedAccessRecursive(Guid userId)
        {
            if(_allowedUsers.Contains(userId))
            {
                return true;
            }

            if(Parent != null)
            {
                return Parent.ResolveInheritedAccessRecursive(userId);
            }

            return false;
        }

    }
}