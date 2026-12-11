namespace InheritedAccess
{
    public class Group
    {
        private readonly Guid _id;
        private readonly string _name;
        private readonly HashSet<Guid> _userIds;

        public Group(string name, HashSet<Guid>? userIds)
        {
            _id = Guid.NewGuid();
            _name = name;
            _userIds = new HashSet<Guid>();

            if (userIds != null)
            {
                _userIds.UnionWith(userIds);
            }
        }

        public Guid GetId()
        {
            return _id;
        }

        public string GetName()
        {
            return _name;
        }

        public void AddUser(Guid userId)
        {
            _userIds.Add(userId);
        }

        public void AddUsers(HashSet<Guid> userIds)
        {
            _userIds.UnionWith(userIds);
        }

        public void RemoveUser(Guid userId)
        {
            _userIds.Remove(userId);
        }

        public void RemoveUsers(HashSet<Guid> userIdsToRemove)
        {
            _userIds.ExceptWith(userIdsToRemove);
        }

        public bool UserInGroup(Guid userId)
        {
            return _userIds.Contains(userId);
        }
    }
}
