namespace Kodys.Maui.BarcodeScanning;

public struct Barcode: IEquatable<Barcode>
{
    public string Data { get; private set; }
    public string RawData { get; private set; }

    public string? Type { get; private set; }

    public Barcode(string data, string? rawData = null, string? type = null)
    {
        Data = data;
        RawData = rawData ?? data;
        Type = type;
    }
    public override string ToString()
    {
        return $"{Data} [type:'{Type ?? "NOT SET"}']";
    }

    public bool Equals(Barcode other)
    {
        return Data == other.Data && RawData == other.RawData && Type == other.Type;
    }
}