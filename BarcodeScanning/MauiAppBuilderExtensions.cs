#if IOS || ANDROID
using BarcodeScanner.Mobile.Maui;
using Kodys.Maui.BarcodeScanning.Camera;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
#endif

namespace Kodys.Maui.BarcodeScanning;

public static class MauiAppBuilderExtensions
{
    public static MauiAppBuilder AddHoneywellScanner(this MauiAppBuilder builder, Dictionary<string, object>? scannerSettings = null)
    {
        builder.Services.AddHoneywellScanner(scannerSettings);
        return builder;
    }

    public static MauiAppBuilder AddZebraScanner(this MauiAppBuilder builder, Zebra.ScannerConfig? scannerConfig = null)
    {
        builder.Services.AddZebraScanner(scannerConfig);
        return builder;
    }

    public static MauiAppBuilder AddCameraScanner(this MauiAppBuilder builder, Camera.CamerScannerOptions? scannerOptions = null)
    {
        builder.Services.AddCameraScanner(scannerOptions);
#if IOS || ANDROID
        builder.ConfigureMauiHandlers(handlers =>
         {
             handlers.AddBarcodeScannerHandler();
         });
#endif
        return builder;
    }

    public static MauiAppBuilder AddScanner(this MauiAppBuilder builder)
    {
        var addMauiHandler = new Action<IScannerService>((scanner) =>
        {
#if IOS || ANDROID
            if (scanner is CameraScannerService)
            {
                builder.ConfigureMauiHandlers(handlers =>
                {
                    handlers.AddBarcodeScannerHandler();
                });
            }
#endif
        });
        builder.Services.AddScanner(addMauiHandler);
        return builder;
    }
}
