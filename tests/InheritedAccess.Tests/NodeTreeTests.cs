using InheritedAccess;
using Xunit;

namespace InheritedAccess.Tests;

public class NodeTreeTests
{
    [Fact]
    public void LeafInheritsRootGrant_WhenHoldingNodesInLocals()
    {
        // Arrange: build root -> folder -> file and keep each node in a variable.
        var user = new User("bryan");
        var root = new Entity("root", rollUp: false);
        var folder = new Entity("folder", rollUp: true, root);
        var file = new Entity("file", rollUp: true, folder);
        root.AddUserGrant(user.Id, AccessGrant.Read);

        // Act: start at the leaf and climb the parents.
        var canAccess = file.ResolveInheritedAccessIterative(user.Id);

        // Assert: the grant on root is inherited by the leaf.
        Assert.True(canAccess);
    }

    [Fact]
    public void LeafInheritsRootGrant_WhenLookingUpNodeById()
    {
        // Arrange: build the same tree, then index every node by its Id,
        // like production code that only receives an entity id in a request.
        var user = new User("bryan");
        var root = new Entity("root", rollUp: false);
        var folder = new Entity("folder", rollUp: true, root);
        var file = new Entity("file", rollUp: true, folder);
        root.AddUserGrant(user.Id, AccessGrant.Read);

        var nodesById = new Dictionary<Guid, Entity>
        {
            [root.Id] = root,
            [folder.Id] = folder,
            [file.Id] = file,
        };
        var requestedEntityId = file.Id;

        // Act: O(1) lookup to find the starting node, then O(d) climb up the parents.
        var found = nodesById.TryGetValue(requestedEntityId, out var start);
        var canAccess = found && start!.ResolveInheritedAccessIterative(user.Id);

        // Assert: the lookup found the leaf, and it inherits the root grant.
        Assert.True(found);
        Assert.True(canAccess);
    }
}
