using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Microsoft.Extensions.Logging;

namespace Kodys.Maui.BarcodeScanning.Zebra.Android;

public class ZebraScannerService : IScannerService
{
    private string TAG => GetType().FullName!;

    public string ScannerStatus { get; set; }
    //private bool IsSuspended { get; set; }

    public bool IsHardwareScanner => true;

    private readonly Context context;
    private readonly ILogger? logger;
    private readonly ScannerConfig scannerConfig;
    private ScannerBroadcastReceiver scannerBroadcastReceiver;
    ScannerStatusChangedResultBroadcastReceiver statusBroadcastReceiver;
    public event EventHandler<Barcode> BarcodeScannedEventHandler;
    public event EventHandler<string> ScannerStatusChangedEventHandler;

    public ZebraScannerService(Context context, ScannerConfig scannerConfig, ILogger? logger)
    {
        this.context = context;
        this.logger = logger;
        this.scannerConfig = scannerConfig ?? GetConfigAndTryFillFromManifest();
        scannerBroadcastReceiver = new ScannerBroadcastReceiver();
        scannerBroadcastReceiver.ScanDataReceived += (sender, barcode) =>
        {
            this.logger?.LogDebug($"Broadcast receiver get code '{barcode}'");
            BarcodeScannedEventHandler?.Invoke(sender, barcode);
        };

        scannerBroadcastReceiver.ScannerStatusChanged += ScannerBroadcastReceiver_ScannerStatusChanged;

        statusBroadcastReceiver = new ScannerStatusChangedResultBroadcastReceiver();

        CreateProfile(this.scannerConfig);
        RegisterToReceiveScannerNotifications();
        ReqisterScannerStatusChangedResultReceiver();
        ReqisterBroadcastReceiver();
        DisableScanner();
    }

    ~ZebraScannerService()
    {
    }

    private ScannerConfig GetConfigAndTryFillFromManifest()
    {
        var config = new ScannerConfig();
        var ai = context.PackageManager?.GetApplicationInfo(context.PackageName, PackageInfoFlags.MetaData);
        bool? GetMetadataBoolean(string key, bool? oldValue)
        {
            if (ai.MetaData?.ContainsKey(key) ?? false)
                return ai.MetaData.GetBoolean(key);
            return oldValue;
        }
        int? GetMetadataInt(string key, int? oldValue)
        {
            if (ai.MetaData?.ContainsKey(key) ?? false)
                return ai.MetaData.GetInt(key);
            return oldValue;
        }
        if (ai.MetaData != null)
        {
            config.IsAztec = GetMetadataBoolean("decoder_aztec", config.IsAztec);
            config.IsCode11 = GetMetadataBoolean("decoder_code11", config.IsCode11);
            config.IsCode128 = GetMetadataBoolean("decoder_code128", config.IsCode128);
            config.IsCode39 = GetMetadataBoolean("decoder_code39", config.IsCode39);
            config.IsCode93 = GetMetadataBoolean("decoder_code93", config.IsCode93);
            config.IsCodaBar = GetMetadataBoolean("decoder_codabar", config.IsCodaBar);
            config.IsD2of5 = GetMetadataBoolean("decoder_d2of5", config.IsD2of5);
            config.IsDataMatrix = GetMetadataBoolean("decoder_datamatrix", config.IsDataMatrix);
            config.IsDotCode = GetMetadataBoolean("decoder_dotcode", config.IsDotCode);
            config.IsEAN13 = GetMetadataBoolean("decoder_ean13", config.IsEAN13);
            config.IsEAN8 = GetMetadataBoolean("decoder_ean8", config.IsEAN8);
            config.IsGridMatrix = GetMetadataBoolean("decoder_grid_matrix", config.IsGridMatrix);
            config.IsGS1DataBar = GetMetadataBoolean("decoder_gs1_databar", config.IsGS1DataBar);
            config.IsGS1DataMatrix = GetMetadataBoolean("decoder_gs1_datamatrix", config.IsGS1DataMatrix);
            config.IsGS1QRCode = GetMetadataBoolean("decoder_gs1_qrcode", config.IsGS1QRCode);
            config.IsI2of5 = GetMetadataBoolean("decoder_i2of5", config.IsI2of5);
            config.IsMicroQR = GetMetadataBoolean("decoder_microqr", config.IsMicroQR);
            config.IsPDF417 = GetMetadataBoolean("decoder_pdf417", config.IsPDF417);
            config.IsQRCode = GetMetadataBoolean("decoder_qrcode", config.IsQRCode);
            config.IsTLC39 = GetMetadataBoolean("decoder_tlc39", config.IsTLC39);
            config.IsUPCA = GetMetadataBoolean("decoder_upca", config.IsUPCA);
            config.IsUPCE0 = GetMetadataBoolean("decoder_upce0", config.IsUPCE0);
            config.IsUPCE1 = GetMetadataBoolean("decoder_upce1", config.IsUPCE1);
            config.IsWebCode = GetMetadataBoolean("decoder_webcode", config.IsWebCode);

            #region RFID
            config.rfid_input_enabled = GetMetadataBoolean(nameof(config.rfid_input_enabled), config.rfid_input_enabled);
            config.rfid_beeper_enable = GetMetadataBoolean(nameof(config.rfid_beeper_enable), config.rfid_beeper_enable);
            config.rfid_led_enable = GetMetadataBoolean(nameof(config.rfid_led_enable), config.rfid_led_enable);
            config.rfid_antenna_transmit_power = GetMetadataInt(nameof(config.rfid_antenna_transmit_power), config.rfid_antenna_transmit_power);
            if (ai.MetaData?.ContainsKey(nameof(config.rfid_memory_bank)) ?? false)
            {
                config.rfid_memory_bank = ai?.MetaData?.GetString(nameof(config.rfid_memory_bank));
            }
            config.rfid_session = GetMetadataInt(nameof(config.rfid_session), config.rfid_session);
            config.rfid_trigger_mode = GetMetadataInt(nameof(config.rfid_trigger_mode), config.rfid_trigger_mode);
            config.rfid_filter_duplicate_tags = GetMetadataBoolean(nameof(config.rfid_filter_duplicate_tags), config.rfid_filter_duplicate_tags);
            config.rfid_hardware_trigger_enabled = GetMetadataBoolean(nameof(config.rfid_hardware_trigger_enabled), config.rfid_hardware_trigger_enabled);
            config.rfid_tag_read_duration = GetMetadataInt(nameof(config.rfid_tag_read_duration), config.rfid_tag_read_duration);
            #endregion
        }
        return config;
    }

    private void ReqisterBroadcastReceiver()
    {
        var filter = new IntentFilter();
        filter.AddCategory(Intent.CategoryDefault);
        filter.AddAction(DatawedgeKey.INTENT_ACTION_NOTIFICATION);
        filter.AddAction(DatawedgeKey.INTENT_ACTION_BARCODE_RECEIVED);

        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            context.RegisterReceiver(scannerBroadcastReceiver, filter, ReceiverFlags.Exported);
        }
        else
        {
            context.RegisterReceiver(scannerBroadcastReceiver, filter);
        }
    }


    private void ReqisterScannerStatusChangedResultReceiver()
    {
        var filter = new IntentFilter();
        filter.AddCategory(Intent.CategoryDefault);
        filter.AddAction("com.symbol.datawedge.api.RESULT_ACTION");

        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            context.RegisterReceiver(statusBroadcastReceiver, filter, ReceiverFlags.Exported);
        }
        else
        {
            context.RegisterReceiver(statusBroadcastReceiver, filter);
        }
    }

    /// <summary>
    /// If Scanner state is SCANNING or WAITING, scanner is suspended, else scanner is diabled, which can lead to longer enable time
    /// </summary>
    /// <param name="forceDisable">Forces scanner disable</param>
    public void DisableScanner(bool forceDisable = false)
    {
        //if (!forceDisable && (ScannerStatus == DatawedgeKey.SCANNER_STATUS_WAITING 
        //    || ScannerStatus == DatawedgeKey.SCANNER_STATUS_SCANNING))
        //{
        //    IsSuspended = true;
        //    ChangeScannerStatus(IntentActionKey.SCANNER_PLUGIN_SUSPEND);
        //}
        //else 
        //{
        //    if (ScannerStatus != DatawedgeKey.SCANNER_STATUS_IDLE || forceDisable)
        //    {
                ChangeScannerStatus(IntentActionKey.SCANNER_PLUGIN_DISABLE);
        //    }
        //}
    }

    /// <summary>
    /// Resumes scanner, if scanner is suspended, otherwise enables scanner, which can lead to longer enable time
    /// </summary>
    /// <param name="forceEnable">Forces scanner enable</param>
    public void EnableScanner(bool forceEnable = false)
    {
        //try
        //{
        //    if (ScannerStatus == DatawedgeKey.SCANNER_STATUS_IDLE)
        //    {
        //        ChangeScannerStatus(IntentActionKey.SCANNER_PLUGIN_RESUME);
        //    }
        //    else
        //    {
                ChangeScannerStatus(IntentActionKey.SCANNER_PLUGIN_ENABLE);
        //    }
        //}
        //finally 
        //{
        //    IsSuspended = false;
        //}
    }

    // Possible values:
    //   IntentActionKey.SCANNER_PLUGIN_ENABLE
    //   IntentActionKey.SCANNER_PLUGIN_DISABLE
    //   IntentActionKey.SCANNER_PLUGIN_RESUME
    //   IntentActionKey.SCANNER_PLUGIN_SUSPEND
    private void ChangeScannerStatus(string newStatus)
    {
        logger?.LogDebug($"Changing scanner status to '{newStatus}'");
        var dwIntent = new Intent();
        dwIntent.SetAction(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2);
        dwIntent.PutExtra(IntentActionKey.INTENT_ACTION_DATAWEDGE_SCANNER_PLUGIN, newStatus);
        dwIntent.PutExtra("SEND_RESULT", "true");
        dwIntent.PutExtra("COMMAND_IDENTIFIER", "KODYS_SCANNER");
        context.SendOrderedBroadcast(dwIntent, null);
    }

    public void SoftwareTrigger(bool on)
    {
        logger?.LogDebug($"Software toggle scanner enable: '{on}'");
        var action = on
            ? IntentActionKey.INTENT_ACTION_DATAWEDGE_TYPE_SCANNING_START
            : IntentActionKey.INTENT_ACTION_DATAWEDGE_TYPE_SCANNING_STOP;
        SendIntentWithExtra(
            IntentActionKey.INTENT_ACTION_DATAWEDGE_ACTION_SOFTSCANTRIGGER,
            IntentActionKey.INTENT_ACTION_DATAWEDGE_EXTRA_PARAMETER,
            action);
    }

    private void CreateProfile(ScannerConfig config)
    {
        #region CreateProfile
        string profileName = config.ProfileName;
        logger?.LogDebug($"Creating (or updating) profile '{profileName}'");
        SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_CREATE_PROFILE, profileName);

        //  Now configure that created profile to apply to our application
        Bundle profileConfig = new Bundle();
        profileConfig.PutString("PROFILE_NAME", profileName);
        profileConfig.PutString("PROFILE_ENABLED", "true"); //  Seems these are all strings
        profileConfig.PutString("CONFIG_MODE", "UPDATE");
        #endregion

        #region app
        Bundle appConfig = new Bundle();
        appConfig.PutString("PACKAGE_NAME", context.PackageName);      //  Associate the profile with this app
        appConfig.PutStringArray("ACTIVITY_LIST", new string[] { "*" });
        #endregion

        #region keystroke
        Bundle keystrokeConfig = new Bundle();
        keystrokeConfig.PutString("PLUGIN_NAME", "KEYSTROKE");
        keystrokeConfig.PutString("RESET_CONFIG", "true"); //  This is the default but never hurts to specify

        Bundle keystrokeProps = new Bundle();
        keystrokeProps.PutString("keystroke_output_enabled", "false");
        keystrokeConfig.PutBundle("PARAM_LIST", keystrokeProps);
        #endregion

        #region intent
        Bundle intentConfig = new Bundle();
        intentConfig.PutString("PLUGIN_NAME", "INTENT");
        intentConfig.PutString("RESET_CONFIG", "true");

        Bundle intentProps = new Bundle();
        intentProps.PutString("intent_output_enabled", "true");
        intentProps.PutString("intent_action", DatawedgeKey.INTENT_ACTION_BARCODE_RECEIVED);
        intentProps.PutString("intent_delivery", "2");
        intentConfig.PutBundle("PARAM_LIST", intentProps);
        #endregion

        #region barcode
        var barcodeConfig = new Bundle();
        barcodeConfig.PutString("PLUGIN_NAME", "BARCODE");
        barcodeConfig.PutString("RESET_CONFIG", "false"); //  This is the default but never hurts to specify

        var barcodeProps = new Bundle();
        void SetValueToBundle(string key, bool? value)
        {
            if (value.HasValue)
                barcodeProps.PutString(key, value.Value ? "true" : "false");
        }
        barcodeProps.PutString("scanner_input_enabled", "true");
        barcodeProps.PutString("scanner_selection", "auto"); //  Could also specify a number here, the id returned from ENUMERATE_SCANNERS.
                                                             //  Do NOT use "Auto" here (with a capital 'A'), it must be lower case.
        SetValueToBundle("decoder_aztec", config.IsAztec);
        SetValueToBundle("decoder_code11", config.IsCode11);
        SetValueToBundle("decoder_code128", config.IsCode128);
        SetValueToBundle("decoder_code39", config.IsCode39);
        SetValueToBundle("decoder_code93", config.IsCode93);
        SetValueToBundle("decoder_codabar", config.IsCodaBar);
        SetValueToBundle("decoder_d2of5", config.IsD2of5);
        SetValueToBundle("decoder_datamatrix", config.IsDataMatrix);
        SetValueToBundle("decoder_dotcode", config.IsDotCode);
        SetValueToBundle("decoder_ean13", config.IsEAN13);
        SetValueToBundle("decoder_ean8", config.IsEAN8);
        SetValueToBundle("decoder_grid_matrix", config.IsGridMatrix);
        SetValueToBundle("decoder_gs1_databar", config.IsGS1DataBar);
        SetValueToBundle("decoder_gs1_datamatrix", config.IsGS1DataMatrix);
        SetValueToBundle("decoder_gs1_qrcode", config.IsGS1QRCode);
        SetValueToBundle("decoder_i2of5", config.IsI2of5);
        SetValueToBundle("decoder_microqr", config.IsMicroQR);
        SetValueToBundle("decoder_pdf417", config.IsPDF417);
        SetValueToBundle("decoder_qrcode", config.IsQRCode);
        SetValueToBundle("decoder_tlc39", config.IsTLC39);
        SetValueToBundle("decoder_upca", config.IsUPCA);
        SetValueToBundle("decoder_upce0", config.IsUPCE0);
        SetValueToBundle("decoder_upce1", config.IsUPCE1);
        SetValueToBundle("decoder_webcode", config.IsWebCode);

        barcodeProps.PutString("keystroke_output_enabled", config.IsKeystroke_output ? "true" : "false");

        barcodeConfig.PutBundle("PARAM_LIST", barcodeProps);
        #endregion

        #region rfid
        Bundle rfidConfig = new Bundle();
        if (config.SetRfid)
        {
            rfidConfig.PutString("PLUGIN_NAME", "RFID");
            rfidConfig.PutString("RESET_CONFIG", "true");

            Bundle rfidProps = new Bundle();

            rfidProps.PutString(nameof(config.rfid_input_enabled), config.rfid_input_enabled.ToString().ToLower());
            rfidProps.PutString(nameof(config.rfid_beeper_enable), config.rfid_beeper_enable.ToString().ToLower());
            rfidProps.PutString(nameof(config.rfid_led_enable), config.rfid_led_enable.ToString().ToLower());
            rfidProps.PutString(nameof(config.rfid_antenna_transmit_power), config.rfid_antenna_transmit_power.ToString());
            if (config.rfid_memory_bank != null)
            {
                rfidProps.PutString(nameof(config.rfid_memory_bank), config.rfid_memory_bank);
            }
            rfidProps.PutString(nameof(config.rfid_session), config.rfid_session.ToString());
            rfidProps.PutString(nameof(config.rfid_trigger_mode), config.rfid_trigger_mode.ToString());
            rfidProps.PutString(nameof(config.rfid_filter_duplicate_tags), config.rfid_filter_duplicate_tags.ToString().ToLower());
            rfidProps.PutString(nameof(config.rfid_hardware_trigger_enabled), config.rfid_hardware_trigger_enabled.ToString().ToLower());
            rfidProps.PutString(nameof(config.rfid_tag_read_duration), config.rfid_tag_read_duration.ToString());

            rfidConfig.PutBundle("PARAM_LIST", rfidProps);
        }
        #endregion

        #region SetProfile
        //profileConfig.PutParcelableArray("APP_LIST", new Bundle[] { appConfig });

        //var pluginList = new List<Bundle>{
        //    keystrokeConfig,
        //    appConfig,
        //    intentConfig,
        //    barcodeConfig
        //};

        //if (config.SetRfid)
        //{
        //    pluginList.Add(rfidConfig);
        //}
        //profileConfig.PutParcelableArray("PLUGIN_CONFIG", pluginList.ToArray());

        ////SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);

        //Intent i = new Intent();
        //i.SetAction(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2);
        //i.PutExtra(DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);

        //context.SendBroadcast(i);
        #endregion

        #region SetProfile
        profileConfig.PutParcelableArray("APP_LIST", new Bundle[] { appConfig });

        profileConfig.PutBundle("PLUGIN_CONFIG", keystrokeConfig);
        SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);

        profileConfig.Remove("PLUGIN_CONFIG");
        profileConfig.PutBundle("PLUGIN_CONFIG", intentConfig);
        SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);

        profileConfig.Remove("PLUGIN_CONFIG");
        profileConfig.PutBundle("PLUGIN_CONFIG", barcodeConfig);
        SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);

        if (config.SetRfid)
        {
            profileConfig.Remove("PLUGIN_CONFIG");
            profileConfig.PutBundle("PLUGIN_CONFIG", rfidConfig);
            SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.EXTRA_SET_CONFIG, profileConfig);
        }
        #endregion
    }


    private void RegisterToReceiveScannerNotifications()
    {
        Bundle extras = new Bundle();
        extras.PutString(DatawedgeKey.EXTRA_APPLICATION_NAME, context.PackageName); //  The package name of this application
        extras.PutString(DatawedgeKey.EXTRA_NOTIFICATION_TYPE_FULL, DatawedgeKey.NOTIFICATION_TYPE_SCANNER_STATUS);  //  Register for changes to scanner status.
        SendIntentWithExtra(DatawedgeKey.ACTION_DATAWEDGE_FROM_6_2, DatawedgeKey.INTENT_ACTION_REGISTER_FOR_NOTIFICATION, extras);
    }

    private void ScannerBroadcastReceiver_ScannerStatusChanged(object? sender, ScannerStatus e)
    {
        ScannerStatus = e.Status;
        ScannerStatusChangedEventHandler?.Invoke(this, ScannerStatus);
    }

    private void SendIntentWithExtra(string action, string extraKey, Bundle extras, string package = null)
    {
        try
        {
            var intent = new Intent();
            intent.SetAction(action);


            if (!string.IsNullOrEmpty(package))
            {
                intent.SetPackage(package);
            }

            intent.PutExtra(extraKey, extras);
            context.SendOrderedBroadcast(intent, null);
        }
        catch(Exception ex) 
        {
        
        }
    }

    private void SendIntentWithExtra(string action, string extraKey, string extraValue, string package = null)
    {
        var intent = new Intent();
        intent.SetAction(action);

        if (!string.IsNullOrEmpty(package))
        {
            intent.SetPackage(package);
        }

        intent.PutExtra(extraKey, extraValue);
        context.SendOrderedBroadcast(intent, null);
    }
}
