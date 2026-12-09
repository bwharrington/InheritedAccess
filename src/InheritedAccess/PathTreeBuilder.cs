namespace InheritedAccess
{
    public class PathTreeBuilder
    {
        public Entity? Root { get; private set; }

        public Entity? AddPath(string? path, Guid userId, AccessGrant grant)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            var remainder = TrimVolumePrefix(path);
            var segments = remainder.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0)
            {
                return null;
            }

            if (Root == null)
            {
                Root = new Entity(segments[0], false, null);
            }
            else if (Root.Name != segments[0])
            {
                return null;
            }

            var current = Root;
            for (var i = 1; i < segments.Length; i++)
            {
                current = current.GetOrAddChild(segments[i]);
            }

            current.AddUserGrant(userId, grant);
            return current;
        }

        static string TrimVolumePrefix(string path)
        {
            // "C:/file1/file2" -> "file1/file2"; the first segment is the root.
            if (path.Length >= 3 && char.IsLetter(path[0]) && path[1] == ':' && path[2] == '/')
            {
                return path.Substring(3);
            }

            return path;
        }
    }
}
