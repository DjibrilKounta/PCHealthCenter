namespace PCHealthCenter.Core.Models;

public enum VolumeError
{
    Unavailable,
    InvalidName,
    AccessDenied,
    ReadFailed,
    InvalidMeasurement
}

public sealed record VolumeResult
{
    public VolumeInfo? Volume { get; }
    public VolumeError? Error { get; }

    public VolumeResult(VolumeInfo volume)
    {
        ArgumentNullException.ThrowIfNull(volume);
        Volume = volume;
    }

    public VolumeResult(VolumeError error) => Error = error;
}
