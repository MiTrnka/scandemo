using Kodys.Maui.CommonUtils;
using Microsoft.Extensions.Logging;

namespace Kodys.Maui.BarcodeScanning;

public abstract class ScannerViewModel : BindableBase
{
    protected IScannerService ScannerService { get; }
    protected ILogger? Logger { get; }

    protected ScannerViewModel(IScannerService scannerService, ILogger? logger)
    {
        ScannerService = scannerService;
        Logger = logger;
    }

    internal void OnDisappearing(object? sender, EventArgs e)
    {
        ScannerService.BarcodeScannedEventHandler -= ScannerService_BarcodeScannedEventHandler;
        ScannerService.DisableScanner();
    }

    internal void OnAppearing(object? sender, EventArgs e)
    {
        ScannerService.BarcodeScannedEventHandler += ScannerService_BarcodeScannedEventHandler;
        if (IsScannerInitialStateAttributeSet())
            ScannerService.EnableScanner();
    }

    private void ScannerService_BarcodeScannedEventHandler(object? _, Barcode barcode)
    {
        OnScan(barcode);
    }

    protected abstract void OnScan(Barcode barcode);

    protected void SoftwareTrigger(bool on)
    {
        ScannerService.SoftwareTrigger(on);
    }

    private bool IsScannerInitialStateAttributeSet()
    {
        var customAttribute = (ScannerInitialStateAttribute?)Attribute.GetCustomAttribute(GetType(), typeof(ScannerInitialStateAttribute));
        return (customAttribute?.Enabled ?? ScannerState.Enable) == ScannerState.Enable;
    }
}
