using System;
using System.Collections.Generic;
using System.Text;
using PCHealthCenter.Core.Models;

namespace PCHealthCenter.Core.Abstractions;

public interface IVolumeReader
{
    VolumeInfo Read(string driveName);
}