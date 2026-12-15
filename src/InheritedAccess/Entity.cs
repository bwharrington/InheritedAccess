
namespace InheritedAccess
{
    public class Entity
    {

        private readonly Guid _id;
        private readonly string _name;
        private Entity? _parent; // Only SetParent changes this, so cycles are always checked.
        private bool _rollUp;

        private readonly HashSet<Entity> _children;

        private readonly Dictionary<Guid, AccessGrant> _allowedUsers;
        private readonly Dictionary<Guid, Group> _allowedGroups;

        public Entity(string name, bool rollUp = false, Entity? parentEntity = null)
        {
            _id = Guid.NewGuid();
            _name = name;
            _parent = parentEntity; // Safe, no cycle: a cycle needs this to be an ancestor of its own parent, and a brand-new entity has no children.
            _rollUp = rollUp;
            _children = new HashSet<Entity>();
            _allowedUsers = new Dictionary<Guid, AccessGrant>();
            _allowedGroups = new Dictionary<Guid, Group>();
        }

        public Guid GetId()
        {
            return _id;
        }

        public string GetName()
        {
            return _name;
        }

        public Entity? GetParent()
        {
            return _parent;
        }

        public void SetParent(Entity? parentEntity)
        {
            if (IsCycle(parentEntity))
            {
                throw new ArgumentException("Parent chain contains a cycle.", nameof(parentEntity));
            }

            _parent = parentEntity;
        }

        private bool IsCycle(Entity? parentEntity)
        {
            for (var current = parentEntity; current != null; current = current._parent)
            {
                if (current == this)
                {
                    return true;
                }
            }
            return false;
        }


        public bool GetRollUp()
        {
            return _rollUp;
        }

        public void SetRollUp(bool rollUp)
        {
            _rollUp = rollUp;
        }

        public void SetUserGrant(Guid userId, AccessGrant? grant)
        {
            var setGrant = grant ?? AccessGrant.Read;
            _allowedUsers[userId] = setGrant; // Replaces any existing grant for the user
        }

        public AccessGrant? GetGrant(Guid userId)
        {
            if (_allowedUsers.TryGetValue(userId, out var grant))
            {
                return grant;
            }

            return null; // No grant on this entity for the user
        }

        public bool CanAccess(Guid userId)
        {
            return _allowedUsers.ContainsKey(userId);
        }

        public void AddGroup(Group group)
        {
            _allowedGroups[group.GetId()] = group;
        }

        public void RemoveGroup(Guid groupId)
        {
            _allowedGroups.Remove(groupId);
        }

        public bool CanAccessFromGroup(Guid groupId, Guid userId)
        {
            return _allowedGroups.TryGetValue(groupId, out var group)
                && group.UserInGroup(userId);
        }

        public bool HasDirectAccess(Guid userId)
        {
            return _allowedUsers.ContainsKey(userId)
                || _allowedGroups.Values.Any(group => group.UserInGroup(userId));
        }

        public bool ResolveInheritedAccessIterative(Guid userId)
        {
            var current = this;
            while (current != null)
            {
                if (current.HasDirectAccess(userId))
                {
                    return true;
                }

                // Stop if rollUp is false at the current node
                if (!current._rollUp)
                {
                    break;
                }

                current = current._parent;
            }

            return false;
        }

        public bool ResolveInheritedAccessRecursive(Guid userId)
        {
            if (HasDirectAccess(userId))
            {
                return true;
            }

            // Stop if rollUp is false at the current node
            if (!_rollUp || _parent == null)
            {
                return false;
            }

            return _parent.ResolveInheritedAccessRecursive(userId);
        }

        public void AddChild(Entity child)
        {
            //Duplicates?
            _children.Add(child);
        }

        public void RemoveChild(Entity child)
        {
            _children.Remove(child);
        }
        
        public bool AnyChildCanAccess(Guid userId)
        {
            if (HasDirectAccess(userId))
            {
                return true;
            }
            foreach (var child in _children)
            {
                if (child.AnyChildCanAccess(userId))
                {
                    return true;
                }
            }
            return false;
        }

        public List<Entity> CollectAccessible(Guid userId)
        {
            var found = new List<Entity>();
            Collect(userId, inheritedAccess: false, found);
            return found;
        }

        private void Collect(Guid userId, bool inheritedAccess, List<Entity> found)
        {
            bool canAccess = HasDirectAccess(userId) || (_rollUp && inheritedAccess);

            if (canAccess)
            {
                found.Add(this);
            }

            foreach (var child in _children)
            {
                child.Collect(userId, canAccess, found);
            }
        }

        public List<Entity> CollectAccessibleIterative(Guid userId)
        {
            var found = new List<Entity>();
            var stack = new Stack<(Entity node, bool inheritedAccess)>();
            stack.Push((this, false));

            while (stack.Count > 0)
            {
                var (node, inheritedAccess) = stack.Pop();
                bool canAccess = node.HasDirectAccess(userId) || (node._rollUp && inheritedAccess);

                if (canAccess)
                {
                    found.Add(node);
                }

                foreach (var child in node._children)
                {
                    stack.Push((child, canAccess));
                }
            }

            return found;
        }

        public override string ToString()
        {
            return $"{_name} (Id: {_id}, Parent: {_parent?._name ?? "none"}, RollUp: {_rollUp})";
        }
    }
}
