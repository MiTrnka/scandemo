using Android.Content;
using Android.Content.PM;
using Android.OS;
using Kodys.Maui.BarcodeScanning.Honeywell;
using Kodys.Maui.BarcodeScanning.Zebra.Android;
using Kodys.Maui.BarcodeScanning.Zebra;
using Microsoft.Extensions.Logging;
using Kodys.Maui.BarcodeScanning.Camera;

namespace Kodys.Maui.BarcodeScanning;

internal static partial class IServiceCollectionExtensions
{
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings)
    {
        services.AddSingleton<IScannerService>(serviceProvider =>
        {
            var logger = serviceProvider.GetService<ILogger>();
            return new HoneywellScannerService(logger, scannerSettings);
        });
    }

    static partial void AddZebraScannerPartial(IServiceCollection services, ScannerConfig? scannerConfig)
    {
        services.AddSingleton<IScannerService>(serviceProvider =>
        {
            var logger = serviceProvider.GetService<ILogger>();
            var context = serviceProvider.GetService<Context>();
            if (context is null) throw new Exception("Can't get Android 'Context' Service");
            return new ZebraScannerService(context, scannerConfig ?? new ScannerConfig(), logger);
        });
    }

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
        services.AddSingleton<IScannerService>(serviceProvider =>
        {
            var logger = serviceProvider.GetService<ILogger>();
            IScannerService scannerService;
            if (IsDatawedgeInstaled())
            {
                scannerService = new ZebraScannerService(Platform.AppContext, new ScannerConfig(), logger);
            }
            else if (IsHoneywellTerminal())
            {
                scannerService = new HoneywellScannerService(logger, null);
            }
            else
            {
                scannerService = new CameraScannerService(logger: logger);
            }
            addMauiHandler?.Invoke(scannerService);
            return scannerService;
        });
    }

    private static bool IsHoneywellTerminal()
    {
        return Build.Manufacturer == "Honeywell";
    }

    private static bool IsDatawedgeInstaled()
    {
        var installedApplications = Platform.AppContext.PackageManager?.GetInstalledApplications(PackageInfoFlags.MetaData).Select(p => p.PackageName) ?? new List<string>();
        return installedApplications.Any(app => app?.Contains("datawedge") ?? false);
    }
}
