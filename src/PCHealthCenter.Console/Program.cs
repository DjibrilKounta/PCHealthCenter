using PCHealthCenter.Core.Collectors;
using PCHealthCenter.Core.Models;
using PCHealthCenter.Core.Readers;

const double bytesPerGiB = 1024d * 1024 * 1024;

var root = Path.GetPathRoot(Environment.SystemDirectory);
var collector = new VolumeCollector(new DriveVolumeReader());
var result = collector.Collect(root);

if (result.Volume is not { } volume)
{
    var message = result.Error switch
    {
        VolumeError.InvalidName => "Nom de lecteur invalide",
        VolumeError.AccessDenied => "Accès refusé",
        VolumeError.ReadFailed => "Erreur de lecture",
        VolumeError.InvalidMeasurement => "Mesure incohérente",
        _ => "Indisponible"
    };

    Console.WriteLine($"Volume système {root} : {message}");
    return;
}

var usage = volume.UsagePercentage is double percent
    ? $"{percent:F2} %"
    : "Indisponible";

Console.WriteLine($"Volume système  : {volume.Name}");
Console.WriteLine($"Capacité totale : {volume.TotalBytes / bytesPerGiB:F2} Gio");
Console.WriteLine($"Espace libre    : {volume.FreeBytes / bytesPerGiB:F2} Gio");
Console.WriteLine($"Espace utilisé  : {volume.UsedBytes / bytesPerGiB:F2} Gio");
Console.WriteLine($"Occupation      : {usage}");
