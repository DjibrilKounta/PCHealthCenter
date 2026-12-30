using PCHealthCenter.Core.Abstractions;
using PCHealthCenter.Core.Models;

namespace PCHealthCenter.Core.Collectors;

public sealed class VolumeCollector(IVolumeReader reader)
{
    public VolumeResult Collect(string? driveName)
    {
        if (string.IsNullOrWhiteSpace(driveName))
            return new VolumeResult(VolumeError.InvalidName);

        try
        {
            var volume = reader.Read(driveName);
            long total = volume.TotalBytes;
            long free = volume.FreeBytes;

            if (total <= 0 || free < 0 || free > total)
                return new VolumeResult(VolumeError.InvalidMeasurement);

            return new VolumeResult(volume);
        }
        catch (ArgumentException)
        {
            return new VolumeResult(VolumeError.InvalidName);
        }
        catch (UnauthorizedAccessException)
        {
            return new VolumeResult(VolumeError.AccessDenied);
        }
        catch (DriveNotFoundException)
        {
            return new VolumeResult(VolumeError.Unavailable);
        }
        catch (IOException)
        {
            return new VolumeResult(VolumeError.ReadFailed);
        }
    }
}
