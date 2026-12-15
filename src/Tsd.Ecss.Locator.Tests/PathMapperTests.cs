using Tsd.Ecss.Locator.Configuration;
using Tsd.Ecss.Locator.PathMapping;

namespace Tsd.Ecss.Locator.Tests;

public class PathMapperTests
{
    private static PathMapper CreateMapper() => new(
    [
        new PathMapEntry { UncPrefix = @"\\fileserver\locator\", MountPath = "/mnt/locator/" },
        new PathMapEntry { UncPrefix = @"\\172.16.4.244\prod_share\test\Locator\", MountPath = "/mnt/locator-test/" }
    ]);

    [Fact]
    public void Resolve_MapsUncPrefix_LongestMatch()
    {
        var mapper = CreateMapper();
        var resolved = mapper.Resolve(@"\\172.16.4.244\prod_share\test\Locator\");
        Assert.Equal("/mnt/locator-test/", resolved);
    }

    [Fact]
    public void Resolve_LinuxAbsolute_PassThrough()
    {
        var mapper = CreateMapper();
        Assert.Equal("/tmp/locator/", mapper.Resolve("/tmp/locator"));
        Assert.Equal("/tmp/locator/", mapper.Resolve("/tmp/locator/"));
    }

    [Fact]
    public void Resolve_UnmappedUnc_Throws()
    {
        var mapper = CreateMapper();
        Assert.Throws<InvalidOperationException>(() => mapper.Resolve(@"\\unknown\share\path\"));
    }
}
