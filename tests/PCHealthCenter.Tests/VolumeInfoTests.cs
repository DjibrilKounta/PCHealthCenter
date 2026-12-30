using PCHealthCenter.Core.Models;

namespace PCHealthCenter.Tests;

public class VolumeInfoTests
{
    [Theory]
    [InlineData(500, 200, 300, 60.0)]
    [InlineData(500, 0, 500, 100.0)]
    [InlineData(500, 500, 0, 0.0)]
    [InlineData(8, 7, 1, 12.5)]
    [InlineData(1000, 250, 750, 75.0)]
    public void Usage_WithPositiveCapacity_ReturnsExpectedValues(
        long total, long free, long expectedUsed, double expectedPercentage)
    {
        var volume = new VolumeInfo("Test", total, free);

        Assert.Equal(expectedUsed, volume.UsedBytes);
        Assert.Equal(expectedPercentage, volume.UsagePercentage);
    }

    [Fact]
    public void UsagePercentage_WithZeroCapacity_ReturnsNull()
    {
        var volume = new VolumeInfo("Test", 0, 0);

        Assert.Null(volume.UsagePercentage);
    }
}
