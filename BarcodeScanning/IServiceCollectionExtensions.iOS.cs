using Kodys.Maui.BarcodeScanning.Zebra;

namespace Kodys.Maui.BarcodeScanning;

internal static partial class IServiceCollectionExtensions
{
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings)
        => throw new Exception("Can't init Honeywell scanner on iOS");

    static partial void AddZebraScannerPartial(IServiceCollection services, ScannerConfig? scannerConfig)
        => throw new Exception("Can't init Zebra scanner on iOS");

    static partial void AddScannerPartial(IServiceCollection services)
    {
        // TODO: Add ZXing scanner
    }
}
