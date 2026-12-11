namespace InheritedAccess
{

    public class Group
    {
        public Guid Id;
        public string Name;

        public HashSet<Guid> UserIds;

        public Group(string name, HashSet<Guid>? userIds)
        {
            Id = Guid.NewGuid();
            Name = name;
            UserIds = new HashSet<Guid>();

            if (userIds != null)
            {
                UserIds.UnionWith(userIds);
            }
        }

        public void AddUser(Guid userID)
        {
            UserIds.Add(userID);
        }

        public void AddUsers(HashSet<Guid> userIds)
        {
            UserIds.UnionWith(userIds);
        }

        public void RemoveUser(Guid userID)
        {
            UserIds.Remove(userID);
        }

        public void RemoveUsers(HashSet<Guid> userIdsToRemove)
        {
            UserIds.ExceptWith(userIdsToRemove);
        }

        public bool UserInGroup(Guid UserId)
        {
            return UserIds.Contains(UserId);
        }
    }
}