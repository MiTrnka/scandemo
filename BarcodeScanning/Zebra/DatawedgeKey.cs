namespace Kodys.Maui.BarcodeScanning.Zebra;

internal static class DatawedgeKey
{
    public const string INTENT_ACTION_BARCODE_RECEIVED = "barcodescanner.RECVR";
    public const string BROADCAST_INTENT_CATEGORY = "android.intent.category.DEFAULT";
    public const string SOURCE_TAG = "com.motorolasolutions.emdk.datawedge.source";
    public const string BARCODE_TYPE_RFID = "RFID_EPC";
    public const string SOURCE_RFID = "rfid";
    public const string SOURCE_DEFUALT = "scanner";
    public const string DATA_STRING_TAG = "com.motorolasolutions.emdk.datawedge.data_string";
    public const string LABEL_TYPE_TAG = "com.motorolasolutions.emdk.datawedge.label_type";
    public const string LABEL_TYPE_DEFAULT = "unknown";

    public const string ACTION_DATAWEDGE_FROM_6_2 = "com.symbol.datawedge.api.ACTION";
    public const string EXTRA_CREATE_PROFILE = "com.symbol.datawedge.api.CREATE_PROFILE";
    public const string EXTRA_SET_CONFIG = "com.symbol.datawedge.api.SET_CONFIG";
    public const string DEFAULT_PROFILE_NAME = "Kodys_BarcodeScanning";
}
