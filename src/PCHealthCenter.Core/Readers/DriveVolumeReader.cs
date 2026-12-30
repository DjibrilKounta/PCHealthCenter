using PCHealthCenter.Core.Abstractions;
using PCHealthCenter.Core.Models;

namespace PCHealthCenter.Core.Readers;

public sealed class DriveVolumeReader : IVolumeReader
{
    public VolumeInfo Read(string driveName)
    {
        var drive = new DriveInfo(driveName);

        return new VolumeInfo(
            drive.Name,
            drive.TotalSize,
            drive.TotalFreeSpace
        );
    }
}
