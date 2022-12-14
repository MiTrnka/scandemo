namespace Kodys.Maui.BarcodeScanning;

[AttributeUsage(AttributeTargets.Class)]
public class ScannerInitialStateAttribute : Attribute
{
    public ScannerState Enabled { get; }

    public ScannerInitialStateAttribute(ScannerState enabled)
    {
        Enabled = enabled;
    }
}
