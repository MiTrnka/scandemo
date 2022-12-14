namespace Kodys.Maui.BarcodeScanning;

public interface IScannerService
{
    event EventHandler<Barcode> BarcodeScannedEventHandler;
    void DisableScanner();
    void EnableScanner();
    void SoftwareTrigger(bool on);
    bool IsHardwareScanner { get; }
}
