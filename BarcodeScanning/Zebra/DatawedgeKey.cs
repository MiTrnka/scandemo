namespace Kodys.Maui.BarcodeScanning.Zebra;

internal static class DatawedgeKey
{
    public const string INTENT_ACTION_BARCODE_RECEIVED = "barcodescanner.RECVR";
    public const string INTENT_ACTION_NOTIFICATION = "com.symbol.datawedge.api.NOTIFICATION_ACTION";
    public const string INTENT_ACTION_REGISTER_FOR_NOTIFICATION = "com.symbol.datawedge.api.REGISTER_FOR_NOTIFICATION";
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
    public const string EXTRA_APPLICATION_NAME = "com.symbol.datawedge.api.APPLICATION_NAME";
    public const string EXTRA_NOTIFICATION = "com.symbol.datawedge.api.NOTIFICATION";
    public const string EXTRA_NOTIFICATION_TYPE_FULL = "com.symbol.datawedge.api.NOTIFICATION_TYPE";
    public const string EXTRA_NOTIFICATION_TYPE = "NOTIFICATION_TYPE";
    public const string NOTIFICATION_TYPE_SCANNER_STATUS = "SCANNER_STATUS";
    public const string EXTRA_STATUS = "STATUS";
    public const string DEFAULT_PROFILE_NAME = "Kodys_BarcodeScanning";

    public const string SCANNER_STATUS_WAITING = "WAITING";
    public const string SCANNER_STATUS_SCANNING = "SCANNING";
    public const string SCANNER_STATUS_IDLE = "IDLE";
}
