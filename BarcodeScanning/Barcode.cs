namespace Kodys.Maui.BarcodeScanning;

public struct Barcode
{
    public string Data { get; private set; }

    public string? Type { get; private set; }

    public Barcode(string data, string? type = null)
    {
        Data = data;
        Type = type;
    }
    public override string ToString()
    {
        return $"{Data} [type:'{Type ?? "NOT SET"}']";
    }
}