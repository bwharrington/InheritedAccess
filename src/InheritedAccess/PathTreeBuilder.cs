namespace InheritedAccess
{
    public class PathTreeBuilder
    {
        readonly Dictionary<string, Entity> _nodes = new Dictionary<string, Entity>();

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

            if (Root != null && Root.Name != segments[0])
            {
                return null;
            }

            Entity? current = null;
            var prefix = "";
            foreach (var segment in segments)
            {
                prefix = prefix.Length == 0 ? segment : prefix + "/" + segment;
                if (!_nodes.TryGetValue(prefix, out var node))
                {
                    node = new Entity(segment, false, current);
                    _nodes[prefix] = node;
                }

                current = node;
                if (Root == null)
                {
                    Root = current;
                }
            }

            if (current == null)
            {
                return null;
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
