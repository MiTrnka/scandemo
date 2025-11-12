namespace Kodys.Maui.BarcodeScanning;

public interface IScannerService
{
    public string ScannerStatus { get; set; }

    event EventHandler<Barcode> BarcodeScannedEventHandler;
    event EventHandler<string> ScannerStatusChangedEventHandler;
    void DisableScanner(bool forceEnable = false);
    void EnableScanner(bool forceEnable = false);
    void SoftwareTrigger(bool on);
    bool IsHardwareScanner { get; }
}
