using PCHealthCenter.Core.Abstractions;
using PCHealthCenter.Core.Models;

namespace PCHealthCenter.Tests.Fakes;

internal sealed class FakeVolumeReader(Func<string, VolumeInfo> read) : IVolumeReader
{
    public VolumeInfo Read(string driveName) => read(driveName);
}
