using Android.Content;
using Kodys.Maui.BarcodeScanning;
using Kodys.Maui.BarcodeScanning.Zebra;

namespace Kodys.Maui.BarcodeScanning.Zebra.Android;

[BroadcastReceiver]
internal class ScannerBroadcastReceiver : BroadcastReceiver
{
    public event EventHandler<Barcode>? ScanDataReceived;
    public override void OnReceive(Context context, Intent intent)
    {
        if (intent.Action?.Equals(DatawedgeKey.INTENT_ACTION_BARCODE_RECEIVED) ?? false)
        {
            var source = intent.GetStringExtra(DatawedgeKey.SOURCE_TAG) ?? DatawedgeKey.SOURCE_DEFUALT;
            var barcodeType = intent.GetStringExtra(DatawedgeKey.LABEL_TYPE_TAG)?[11..] ?? DatawedgeKey.LABEL_TYPE_DEFAULT;
            var barcodeData = intent.GetStringExtra(DatawedgeKey.DATA_STRING_TAG);

            if (source.Equals(DatawedgeKey.SOURCE_RFID))
                barcodeType = DatawedgeKey.BARCODE_TYPE_RFID;

            ScanDataReceived?.Invoke(this, new Barcode(barcodeData, barcodeData, barcodeType));
        }
    }
}
