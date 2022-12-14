namespace Kodys.Maui.BarcodeScanning;

internal static partial class IServiceCollectionExtensions
{
    public static void AddHoneywellScanner(this IServiceCollection services, Dictionary<string, object>? scannerSettings = null)
        => AddHoneywellScannerPartial(services, scannerSettings);
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings = null);

    static void AddZebraScanner(IServiceCollection services, Kodys.Maui.BarcodeScanning.Zebra.ScannerConfig? scannerConfig = null)
        => AddZebraScannerPartial(services, scannerConfig);
    static partial void AddZebraScannerPartial(IServiceCollection services, Kodys.Maui.BarcodeScanning.Zebra.ScannerConfig? scannerConfig = null);

    static void AddScanner(IServiceCollection services)
        => AddScannerPartial(services);
    static partial void AddScannerPartial(IServiceCollection services);
}