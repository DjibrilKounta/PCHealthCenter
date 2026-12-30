namespace PCHealthCenter.Core.Models;

public sealed record VolumeInfo(
    string Name,
    long TotalBytes,
    long FreeBytes
)
{
    public long UsedBytes => TotalBytes - FreeBytes;

    public double? UsagePercentage =>
        TotalBytes > 0 ? UsedBytes * 100.0 / TotalBytes : null;
}
