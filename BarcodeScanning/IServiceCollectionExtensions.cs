namespace Kodys.Maui.BarcodeScanning;

public static partial class IServiceCollectionExtensions
{
    public static void AddHoneywellScanner(this IServiceCollection services, Dictionary<string, object>? scannerSettings = null)
        => AddHoneywellScannerPartial(services, scannerSettings);
    static partial void AddHoneywellScannerPartial(IServiceCollection services, Dictionary<string, object>? scannerSettings = null);

    public static void AddZebraScanner(this IServiceCollection services, Kodys.Maui.BarcodeScanning.Zebra.ScannerConfig? scannerConfig = null)
        => AddZebraScannerPartial(services, scannerConfig);
    static partial void AddZebraScannerPartial(IServiceCollection services, Kodys.Maui.BarcodeScanning.Zebra.ScannerConfig? scannerConfig = null);

    public static void AddScanner(this IServiceCollection services)
        => AddScannerPartial(services);
    static partial void AddScannerPartial(IServiceCollection services);
}