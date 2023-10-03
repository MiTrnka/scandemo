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

    internal void OnNavigatedTo(object? sender, NavigatedToEventArgs e)
    {
        ScannerService.BarcodeScannedEventHandler += ScannerService_BarcodeScannedEventHandler;
        if (IsScannerInitialStateAttributeSet())
            ScannerService.EnableScanner();
        NavigatedTo();
    }

    internal void OnNavigatedFrom(object? sender, NavigatedFromEventArgs e)
    {
        NavigatedFrom();
        ScannerService.BarcodeScannedEventHandler -= ScannerService_BarcodeScannedEventHandler;
        ScannerService.DisableScanner();
    }

    protected virtual void NavigatedTo()
    {

    }

    protected virtual void NavigatedFrom()
    {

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
