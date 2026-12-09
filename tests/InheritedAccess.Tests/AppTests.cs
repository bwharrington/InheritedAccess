namespace InheritedAccess.Tests;

public class AppTests
{
    [Fact]
    public void Run_WritesGreeting_AndReturnsZero()
    {
        var output = new StringWriter();
        var app = new App(output);

        var exitCode = app.Run([]);

        Assert.Equal(0, exitCode);
        Assert.Equal("Hello, World!", output.ToString().Trim());
    }

    [Fact]
    public void AddPath_BuildsSharedTree_AndGrantsLeaf()
    {
        var userId = Guid.NewGuid();
        var builder = new PathTreeBuilder();

        var leaf = builder.AddPath("C:/file1/file2/file3", userId, AccessGrant.Read);

        Assert.NotNull(leaf);
        var root = builder.Root;
        Assert.NotNull(root);
        Assert.Equal("file1", root.Name);
        Assert.Null(root.Parent);

        Assert.Equal("file3", leaf.Name);
        var file2 = leaf.Parent;
        Assert.NotNull(file2);
        Assert.Equal("file2", file2.Name);
        Assert.Same(root, file2.Parent);
        Assert.Null(file2.Parent!.Parent);

        Assert.True(leaf.CanAccess(userId));
        Assert.False(root.CanAccess(userId));
        Assert.False(file2.CanAccess(userId));

        var other = builder.AddPath("C:/file1/file2/other", userId, AccessGrant.Write);

        Assert.NotNull(other);
        Assert.Equal("other", other.Name);
        Assert.Same(leaf.Parent, other.Parent);
        Assert.Same(root, other.Parent!.Parent);
        Assert.NotSame(leaf, other);
        Assert.True(other.CanAccess(userId));
        Assert.False(root.CanAccess(userId));
        Assert.Same(root, builder.Root);

        Assert.Null(builder.AddPath(null, userId, AccessGrant.Read));
        Assert.Null(builder.AddPath("", userId, AccessGrant.Read));
        Assert.Null(builder.AddPath("C:/", userId, AccessGrant.Read));
        Assert.Same(root, builder.Root);
        Assert.True(leaf.CanAccess(userId));
    }
}
