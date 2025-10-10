namespace Kodys.Maui.BarcodeScanning;

public interface IScannerService
{
    event EventHandler<Barcode> BarcodeScannedEventHandler;
    void DisableScanner(bool forceEnable = false);
    void EnableScanner(bool forceEnable = false);
    void SoftwareTrigger(bool on);
    bool IsHardwareScanner { get; }
}
