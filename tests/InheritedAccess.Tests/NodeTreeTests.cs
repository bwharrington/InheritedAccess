using InheritedAccess;
using Xunit;
using Xunit.Abstractions;

namespace InheritedAccess.Tests;

public class NodeTreeTests
{
    private readonly ITestOutputHelper _output;

    public NodeTreeTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void LeafInheritsRootGrant_WhenHoldingNodesInLocals()
    {
        // Arrange: build root -> folder -> file and keep each node in a variable.
        var user = new User("bryan");
        var root = new Entity("root", rollUp: false);
        var folder = new Entity("folder", rollUp: true, root);
        var file = new Entity("file", rollUp: true, folder);
        root.SetUserGrant(user.Id, AccessGrant.Read);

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
        root.SetUserGrant(user.Id, AccessGrant.Read);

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

    [Fact]
    public void LeafInheritsRootGrant_WhenBuildingTreeFromPath()
    {
        string fileDirectory = "root/folder/file0/file1/file2";
        var entityMap = EntityBuilderFromFileTree(fileDirectory);
        Entity? last = entityMap.Values.LastOrDefault();
        var hasGrant = last?.CanAccess(last.Id);
        Assert.True(hasGrant);
    }

    [Fact]
    public void LeafHasAccessGrant_WhenBuildingTreeFromPath()
    {
        string fileDirectory = "root/folder/";
        var accessGrant = AccessGrant.Write;
        var entityMap = EntityBuilderFromFileTree(fileDirectory, accessGrant);
        
        Entity? last = entityMap.Values.LastOrDefault();
        
        var lastHasAccess = last?.CanAccess(last.Id);
        var lastHasGrant = last?.GetGrant(last.Id);

        Assert.True(lastHasAccess);
        Assert.True(lastHasGrant == AccessGrant.Write);
    }

    [Fact]
    public void SetParent_Throws_WhenParentChainHasCycle()
    {
        var item1 = new Entity("Item1");
        var item2 = new Entity("Item2");
        var item3 = new Entity("Item3");
        var item4 = new Entity("Item4");

        item2.SetParent(item1);
        item3.SetParent(item2);
        item4.SetParent(item3);

        var ex = Assert.Throws<ArgumentException>(() => item2.SetParent(item4));
        Assert.Equal("parentEntity", ex.ParamName);
    }

    [Fact]
    public void GetGrant_Returns_null_WhenNoGrantExist()
    {
        var item1 = new Entity("Item1");
        var user1 = new User("Bryan");

        var grant = item1.GetGrant(user1.Id);
        Assert.Null(grant);
    }

    [Fact]
    public void SetParent_Throws_WhenEntityIsItsOwnParent()
    {
        var item1 = new Entity("Item1");

        var ex = Assert.Throws<ArgumentException>(() => item1.SetParent(item1));
        Assert.Equal("parentEntity", ex.ParamName);
    }

    [Fact]
    public void Inheritance_Stops_when_is_rollup_is_false()
    {
        var user1 = new User("User1");
        var grant = AccessGrant.Read;
        
        var item1 = new Entity("Item1");
        item1.SetUserGrant(user1.Id, grant);
        

        var item2 = new Entity("Item2");
        item2.SetParent(item1);

        var item3 = new Entity("Item3");
        item3.SetParent(item2);

        var item4 = new Entity("Item4");
        item4.SetParent(item3);

        item1.SetRollUp(true);        
        item2.SetRollUp(false);        
        item3.SetRollUp(true);
        item4.SetRollUp(true);

        Assert.False(item4.ResolveInheritedAccessIterative(user1.Id));
        Assert.False(item4.ResolveInheritedAccessRecursive(user1.Id));
    }

    [Fact]
    public void Inheritance_Continues_when_rollup_is_true()
    {
        var user1 = new User("User1");
        var grant = AccessGrant.Read;
        
        var item1 = new Entity("Item1");
        item1.SetUserGrant(user1.Id, grant);
        

        var item2 = new Entity("Item2");
        item2.SetParent(item1);

        var item3 = new Entity("Item3");
        item3.SetParent(item2);

        var item4 = new Entity("Item4");
        item4.SetParent(item3);

        item1.SetRollUp(true);
        item2.SetRollUp(true);
        item3.SetRollUp(true);
        item4.SetRollUp(true);

        Assert.True(item4.ResolveInheritedAccessIterative(user1.Id));
        Assert.True(item4.ResolveInheritedAccessRecursive(user1.Id));
    }

    [Fact]
    public void UserGrants_Should_Note_Overwrite()
    {
        var user1 = new User("user1");
        var user2 = new User("user2");
        var root = new Entity("root", rollUp: false);

        var read = AccessGrant.Read;
        var write = AccessGrant.Write;
        var admin = AccessGrant.Admin;

        root.SetUserGrant(user1.Id, read);
        root.SetUserGrant(user2.Id, write);

        Assert.Equal(root.GetGrant(user1.Id), read);
        Assert.Equal(root.GetGrant(user2.Id), write);

        root.SetUserGrant(user2.Id, admin);
        Assert.Equal(root.GetGrant(user2.Id), admin);
    }

    [Fact]
    public void Null_Grant_Is_Read()
    {
        var user1 = new User("user1");
        var root = new Entity("root", rollUp: false);

        root.SetUserGrant(user1.Id, null);

        Assert.Equal(root.GetGrant(user1.Id), AccessGrant.Read);
    }

    [Fact]
    public void User_In_Group_Can_Access()
    {
        var user1 = new User("user1");
        var group1 = new Group("root", new HashSet<Guid> { user1.Id });
        var root = new Entity("root", rollUp: false);
        root.AddGroup(group1);

        Assert.True(root.HasDirectAccess(user1.Id));
    }


    private Dictionary<Guid, Entity> EntityBuilderFromFileTree(string fileDirectory, AccessGrant? accessGrant = null)
    {
        var directories = new List<string>(fileDirectory.Split('/'));
        var entityMap = new Dictionary<Guid, Entity>();
        Entity? parentEntity = null;
        foreach (string directory in directories)
        {
            //Set the parent rollup to true, everyone else false.
            var rollUp = parentEntity == null ? true : false;

            var currentEntity = new Entity(directory, rollUp: rollUp, parentEntity: parentEntity);

            //Add a default grant
            var setAccessGrant = accessGrant ?? AccessGrant.Read;
            currentEntity.SetUserGrant(currentEntity.Id, setAccessGrant);

            entityMap.Add(currentEntity.Id, currentEntity);
            parentEntity = currentEntity;
        }

        foreach (var entity in entityMap.Values)
        {
            _output.WriteLine(entity.ToString());
        }

        return entityMap;
    }
}
