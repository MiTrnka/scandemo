namespace Kodys.Maui.BarcodeScanning.Zebra;

internal static class IntentActionKey
{
    public const string INTENT_ACTION_DATAWEDGE_ACTION_SOFTSCANTRIGGER = "com.motorolasolutions.emdk.datawedge.api.ACTION_SOFTSCANTRIGGER";
    public const string INTENT_ACTION_DATAWEDGE_EXTRA_PARAMETER = "com.motorolasolutions.emdk.datawedge.api.EXTRA_PARAMETER";
    public const string INTENT_ACTION_DATAWEDGE_TYPE_SCANNING_START = "START_SCANNING";
    public const string INTENT_ACTION_DATAWEDGE_TYPE_SCANNING_STOP = "STOP_SCANNING";
    public const string INTENT_ACTION_DATAWEDGE_SCANNER_PLUGIN = "com.symbol.datawedge.api.SCANNER_INPUT_PLUGIN";

    public const string SCANNER_PLUGIN_ENABLE = "ENABLE_PLUGIN";
    public const string SCANNER_PLUGIN_DISABLE = "DISABLE_PLUGIN";
    public const string SCANNER_PLUGIN_RESUME = "RESUME_PLUGIN";
    public const string SCANNER_PLUGIN_SUSPEND = "SUSPEND_PLUGIN";
}
