namespace Kodys.Maui.BarcodeScanning;

internal static partial class IServiceCollectionExtensions
{
    public static void AddHoneywellScanner(this IServiceCollection services, Dictionary<string, object>? scannerSettings = null)
        => AddHoneywellScannerPartial(services, scannerSettings);
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings = null);

    public static void AddZebraScanner(this IServiceCollection services, Zebra.ScannerConfig? scannerConfig = null)
        => AddZebraScannerPartial(services, scannerConfig);
    static partial void AddZebraScannerPartial(IServiceCollection services, Zebra.ScannerConfig? scannerConfig = null);

    public static void AddCameraScanner(this IServiceCollection services, Camera.CamerScannerOptions? scannerOptions = null)
        => AddCameraScannerPartial(services, scannerOptions);
    static partial void AddCameraScannerPartial(IServiceCollection services, Camera.CamerScannerOptions? scannerOptions = null);

    internal static void AddScanner(this IServiceCollection services, Action<IScannerService> addMauiHandler)
        => AddScannerPartial(services, addMauiHandler);
    static partial void AddScannerPartial(IServiceCollection services, Action<IScannerService> addMauiHandler);
}