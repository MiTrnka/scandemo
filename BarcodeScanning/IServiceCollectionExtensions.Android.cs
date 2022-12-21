using Android.Content;
using Android.Content.PM;
using Android.OS;
using Kodys.Maui.BarcodeScanning.Honeywell;
using Kodys.Maui.BarcodeScanning.Zebra.Android;
using Kodys.Maui.BarcodeScanning.Zebra;
using Microsoft.Extensions.Logging;
using Kodys.Maui.BarcodeScanning.Camera;

namespace Kodys.Maui.BarcodeScanning;

public static partial class IServiceCollectionExtensions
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

    static partial void AddScannerPartial(IServiceCollection services)
    {
        services.AddSingleton<IScannerService>(serviceProvider =>
        {
            var logger = serviceProvider.GetService<ILogger>();
            var context = serviceProvider.GetService<Context>();
            if (context is null) throw new Exception("Can't get Android 'Context' Service");

            if (IsDatawedgeInstaled(context))
            {
                return new ZebraScannerService(context, new ScannerConfig(), logger);
            }
            else if (IsHoneywellTerminal())
            {
                return new HoneywellScannerService(logger, null);
            }
            else
            {
                return new CameraScannerService(logger: logger);
            }
        });
    }

    private static bool IsHoneywellTerminal()
    {
        return Build.Manufacturer == "Honeywell";
    }

    private static bool IsDatawedgeInstaled(Context context)
    {
        var installedApplications = context.PackageManager?.GetInstalledApplications(PackageInfoFlags.MetaData).Select(p => p.PackageName) ?? new List<string>();
        return installedApplications.Any(app => app?.Contains("datawedge") ?? false);
    }
}
