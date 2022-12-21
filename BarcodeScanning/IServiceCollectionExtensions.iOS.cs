using Kodys.Maui.BarcodeScanning.Camera;
using Kodys.Maui.BarcodeScanning.Honeywell;
using Kodys.Maui.BarcodeScanning.Zebra;
using Microsoft.Extensions.Logging;

namespace Kodys.Maui.BarcodeScanning;

internal static partial class IServiceCollectionExtensions
{
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings)
        => throw new Exception("Can't init Honeywell scanner on iOS");

    static partial void AddZebraScannerPartial(IServiceCollection services, ScannerConfig? scannerConfig)
        => throw new Exception("Can't init Zebra scanner on iOS");

    static partial void AddCameraScannerPartial(IServiceCollection services, CamerScannerOptions? scannerOptions)
    {
        services.AddSingleton<IScannerService>(serviceProvider =>
        {
            var logger = serviceProvider.GetService<ILogger>();
            return new CameraScannerService(scannerOptions, logger);
        });
    }

    static partial void AddScannerPartial(IServiceCollection services, Action<IScannerService> addMauiHandler)
    {
        AddCameraScannerPartial(services, null);
    }
}
