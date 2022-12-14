using Kodys.Maui.CommonUtils;

namespace Kodys.Maui.BarcodeScanning;

internal abstract class ScannerViewModel : BindableBase
{
    private IScannerService ScannerService { get; }

    protected ScannerViewModel(IScannerService scannerService, Shell appShell)
    {
        ScannerService = scannerService;
        appShell.NavigatedTo += AppShell_NavigatedTo;
        appShell.NavigatedFrom += AppShell_NavigatedFrom;
    }

    private void AppShell_NavigatedFrom(object? sender, NavigatedFromEventArgs e)
    {
        ScannerService.BarcodeScannedEventHandler -= ScannerService_BarcodeScannedEventHandler;
        ScannerService.DisableScanner();
    }

    private void AppShell_NavigatedTo(object? sender, NavigatedToEventArgs e)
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
