using PCHealthCenter.Core.Collectors;
using PCHealthCenter.Core.Models;
using PCHealthCenter.Tests.Fakes;

namespace PCHealthCenter.Tests;

public class VolumeCollectorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Collect_WithInvalidDriveName_ReturnsInvalidName(string? driveName)
    {
        // Arrange
        var reader = new FakeVolumeReader(_ =>
            throw new InvalidOperationException("Un nom invalide ne doit déclencher aucune lecture."));
        var collector = new VolumeCollector(reader);

        // Act
        var result = collector.Collect(driveName);

        // Assert
        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.InvalidName, result.Error);
    }

    [Fact]
    public void Collect_WhenAccessIsDenied_ReturnsAccessDenied()
    {
        // Arrange
        var reader = new FakeVolumeReader(_ => throw new UnauthorizedAccessException());
        var collector = new VolumeCollector(reader);

        // Act
        var result = collector.Collect(@"C:\");

        // Assert
        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.AccessDenied, result.Error);
    }

    [Fact]
    public void Collect_WhenDriveIsMissing_ReturnsUnavailable()
    {
        var reader = new FakeVolumeReader(_ => throw new DriveNotFoundException());
        var result = new VolumeCollector(reader).Collect(@"Z:\");

        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.Unavailable, result.Error);
    }

    [Fact]
    public void Collect_WhenReadFails_ReturnsReadFailed()
    {
        var reader = new FakeVolumeReader(_ => throw new IOException());
        var result = new VolumeCollector(reader).Collect(@"C:\");

        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.ReadFailed, result.Error);
    }

    [Fact]
    public void Collect_WhenReaderRejectsName_ReturnsInvalidName()
    {
        var reader = new FakeVolumeReader(_ => throw new ArgumentException());
        var result = new VolumeCollector(reader).Collect("?");

        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.InvalidName, result.Error);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 0)]
    [InlineData(100, -1)]
    [InlineData(100, 101)]
    public void Collect_WithInvalidValues_ReturnsInvalidMeasurement(long total, long free)
    {
        var reader = new FakeVolumeReader(name => new VolumeInfo(name, total, free));
        var result = new VolumeCollector(reader).Collect(@"C:\");

        Assert.Null(result.Volume);
        Assert.Equal(VolumeError.InvalidMeasurement, result.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(40)]
    [InlineData(100)]
    public void Collect_WithValidValues_ReturnsRequestedVolume(long free)
    {
        var reader = new FakeVolumeReader(name => new VolumeInfo(name, 100, free));
        var result = new VolumeCollector(reader).Collect(@"D:\");

        Assert.Null(result.Error);
        Assert.Equal(new VolumeInfo(@"D:\", 100, free), result.Volume);
    }
}
