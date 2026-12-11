
namespace InheritedAccess
{
    public class Entity
    {
        public Guid Id;
        public string Name;
        public Entity? Parent { get; private set; } //Must use public setter to prevent cycle.

        readonly Dictionary<Guid, AccessGrant> _allowedUsers;
        readonly Dictionary<Guid, Group> _allowedGroups;

        public bool RollUp;

        public Entity(string name, bool rollUp = false, Entity? parentEntity = null)
        {
            Id = Guid.NewGuid();
            Name = name;
            Parent =  parentEntity ?? null; // Safe, no Cycle. A cycle needs this to be an ancestor of its own parent. A brand-new entity has no children
            RollUp = rollUp;
            _allowedUsers = new Dictionary<Guid, AccessGrant>();
            _allowedGroups = new Dictionary<Guid, Group>();
        }

        private bool IsCycle(Entity? parentEntity)
        {
            for (var current = parentEntity; current != null; current = current.Parent)
            {
                if (current == this)
                {
                    return true;
                }
            }
            return false;
        }

        public void SetParent(Entity? parentEntity)
        {
            if(!IsCycle(parentEntity))
            {
                Parent = parentEntity;
            }
            else
            {
                throw new ArgumentException("Parent chain contains a cycle.", nameof(parentEntity));
            }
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

        public void SetRollUp(bool rollUp)
        {
            RollUp = rollUp;
        }

        public bool GetRollUp()
        {
            return RollUp;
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

        public bool CanAccessFromGroup(Guid groupId, Guid userId)
        {
            var group = _allowedGroups[groupId];
            return group.UserInGroup(userId);
        }

        public AccessGrant? GetGrant(Guid userId)
        {
            if (_allowedUsers.TryGetValue(userId, out var grant))
            {
                return grant;
            }

            return null; // no grant on this entity for the user
        }

        public void AddGroup(Group group)
        {
            _allowedGroups[group.Id] = group;
        }

        public void RemoveGroup(Guid groupId)
        {
            _allowedGroups.Remove(groupId);
        }

        public bool HasDirectAccess(Guid userId)
        {
            return _allowedUsers.ContainsKey(userId) || _allowedGroups.Values.Any(g => g.UserInGroup(userId));
        }

        public bool ResolveInheritedAccessIterative(Guid userId)
        {
            var current = this;
            while(current != null)
            {
                if(current.HasDirectAccess(userId))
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
            if (HasDirectAccess(userId))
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