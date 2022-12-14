namespace Kodys.Maui.BarcodeScanning.Honeywell;

public static class BarcodeReaderSettingKeys
{
    /// <summary>
    ///     Setting key to enable or disable the Aztec symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string AztecEnabled = "DEC_AZTEC_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Aztec barcodes. Barcodes exceeding
    ///     the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string AztecMaximumLength = "DEC_AZTEC_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Aztec barcodes. Barcodes that
    ///     don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string AztecMininumLength = "DEC_AZTEC_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable scanning only near the aimer center. When set to false,
    ///     the scanner decodes any bar code in view. When set to true, the scanner only
    ///     decodes bar codes that are detected near scan window. By default, the scan window
    ///     is a small region near the aimer center. It can be customized through the DecodeWindow
    ///     properties.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CenterDecodeEnabled = "DEC_WINDOW_MODE";

    /// <summary>
    ///     Setting key to enable or disable the China Post symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string ChinaPostEnabled = "DEC_HK25_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding China Post barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string ChinaPostMaximumLength = "DEC_HK25_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding China Post barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string ChinaPostMinimumLength = "DEC_HK25_MIN_LENGTH";

    /// <summary>
    ///     Setting key to set the check digit mode for Codabar barcodes.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.CodabarCheckDigitMode_Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.CodabarCheckDigitMode_CheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.CodabarCheckDigitMode_NoCheck
    /// </summary>
    public const string CodabarCheckDigitMode = "DEC_CODABAR_CHECK_DIGIT_MODE";

    /// <summary>
    ///     Setting key to enable or disable Codabar concatenation.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CodabarConcatEnabled = "DEC_CODABAR_CONCAT_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the Codabar symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CodabarEnabled = "DEC_CODABAR_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Codabar barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodabarMaximumLength = "DEC_CODABAR_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Codabar barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodabarMinimumLength = "DEC_CODABAR_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the start/stop transmission for Codabar.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CodabarStartStopTransmitEnabled = "DEC_CODABAR_START_STOP_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the Codablock-A symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CodablockAEnabled = "DEC_CODABLOCK_A_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Codablock-A barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodablockAMaximumLength = "DEC_CODABLOCK_A_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Codablock-A barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodablockAMinimumLength = "DEC_CODABLOCK_A_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Codablock-F symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CodablockFEnabled = "DEC_CODABLOCK_F_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Codablock-F barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodablockFMaximumLength = "DEC_CODABLOCK_F_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Codablock-F barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CodablockFMinimumLength = "DEC_CODABLOCK_F_MIN_LENGTH";

    /// <summary>
    ///     Setting key to set the check digit mode for Code 11 barcodes.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code11CheckDigitMode_DoubleDigitCheck
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code11CheckDigitMode_DoubleDigitCheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code11CheckDigitMode_SingleDigitCheck
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code11CheckDigitMode_SingleDigitCheckAndStrip
    /// </summary>
    public const string Code11CheckDigitMode = "DEC_CODE11_CHECK_DIGIT_MODE";

    /// <summary>
    ///     Setting key to enable or disable the Code 11 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code11Enabled = "DEC_CODE11_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Code 11 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code11MaximumLength = "DEC_CODE11_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Code 11 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code11MinimumLength = "DEC_CODE11_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Code 128 symbology.
    /// </summary>
    public const string Code128Enabled = "DEC_CODE128_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Code 128 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code128MaximumLength = "DEC_CODE128_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Code 128 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code128MinimumLength = "DEC_CODE128_MIN_LENGTH";

    /// <summary>
    ///     Setting key to specify whether substandard length margins (i.e. quiet zones)
    ///     should be allowed for Code 128 symbols during the execution of decode.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code128ShortMargin_Disabled
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code128ShortMargin_EnableBothEnds
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code128ShortMargin_Enabled
    /// </summary>
    public const string Code128ShortMargin = "DEC_C128_SHORT_MARGIN";

    /// <summary>
    ///     Setting key to enable or disable Base 32 conversion for Code 39.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code39Base32Enabled = "DEC_CODE39_BASE32_ENABLED";

    /// <summary>
    ///     Setting key to set the check digit mode for Code 39 barcodes.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code39CheckDigitMode_Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code39CheckDigitMode_CheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Code39CheckDigitMode_NoCheck
    /// </summary>
    public const string Code39CheckDigitMode = "DEC_CODE39_CHECK_DIGIT_MODE";

    /// <summary>
    ///     Setting key to enable or disable the Code 39 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code39Enabled = "DEC_CODE39_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable full ASCII Code 39.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code39FullAsciiEnabled = "DEC_CODE39_FULL_ASCII_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Code 39 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code39MaximumLength = "DEC_CODE39_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Code 39 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code39MinimumLength = "DEC_CODE39_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the start/stop transmission for Code 39.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code39StartStopTransmitEnabled = "DEC_CODE39_START_STOP_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the Code 93 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code93Enabled = "DEC_CODE93_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Code 93 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code93MaximumLength = "DEC_CODE93_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Code 93 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Code93MinimumLength = "DEC_CODE93_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable high density decoding improvements for Code
    ///     93.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Code93HighDensity = "DEC_CODE93_HIGH_DENSITY";

    /// <summary>
    ///     Setting key to enable or disable the combination of parts of composite codes
    ///     symbology before returning data.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CombineComposites = "DEC_COMBINE_COMPOSITES";

    /// <summary>
    ///     Setting key to enable or disable the GS1 Composite symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CompositeEnabled = "DEC_COMPOSITE_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding GS1 Composite barcodes. Codes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CompositeMaximumLength = "DEC_COMPOSITE_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding GS1 Composite barcodes. Codes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string CompositeMinimumLength = "DEC_COMPOSITE_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable UPC code to be read with PDF417 or MicroPDF417
    ///     composite.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string CompositeWithUpcEnabled = "DEC_COMPOSITE_WITH_UPC_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the Datamatrix symbology.
    /// </summary>
    public const string DatamatrixEnabled = "DEC_DATAMATRIX_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Datamatrix barcodes. Codes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DatamatrixMaximumLength = "DEC_DATAMATRIX_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set Minimum code length for decoding Datamatrix barcodes. Codes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DatamatrixMinimumLength = "DEC_DATAMATRIX_MIN_LENGTH";

    /// <summary>
    ///     Setting key to specify the charset used to interpret the barcode byte data.
    ///     The value for this setting should be a string containing a charset name supported
    ///     by Android.
    /// </summary>
    public const string DataProcessorCharset = "DPR_CHARSET";

    /// <summary>
    ///     Setting key to specify the plug-in to modify the barcode data before it is delivered
    ///     in Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.BarcodeDataReady event. Normally
    ///     the application can manipulate the barcode data in the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.BarcodeDataReady
    ///     event handler. You may use this setting if your application provides generic
    ///     scanning feature and allows a customer to provide a data editing plug-in to edit
    ///     the data according to their requirements.
    ///     The value for this setting should be a string in the format of AppPackageName/.PluginClassName.
    /// </summary>
    public const string DataProcessorEditDataPlugin = "DPR_EDIT_DATA_PLUGIN";

    /// <summary>
    ///     Setting key to specify whether scanning barcodes containing URLs will open the
    ///     web browser. Barcodes containing URLs will not cause a Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.BarcodeDataReady
    ///     event if this setting is true. This setting is true by default on Honeywell Android
    ///     computers.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string DataProcessorLaunchBrowser = "DPR_LAUNCH_BROWSER";

    /// <summary>
    ///     Setting key to specify whether scanning barcodes generated by EZ Config for Mobility
    ///     will launch EZ Config on the mobile computer to apply settings. Aztec barcodes
    ///     with "ecfg" near the beginning will not cause a Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.BarcodeDataReady
    ///     event if this setting is true. This setting is true by default on Honeywell Android
    ///     computers.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string DataProcessorLaunchEZConfig = "DPR_LAUNCH_EZ_CONFIG";

    /// <summary>
    ///     Setting key to specify the data added to the beginning of the barcode data. This
    ///     is often referred to as the preamble.
    ///     The value for this setting should be a string.
    /// </summary>
    public const string DataProcessorPrefix = "DPR_PREFIX";

    /// <summary>
    ///     Setting key to specify whether barcodes starting with "//" will attempt to open
    ///     an application. If the setting value is true, barcodes with the format "//NAME"
    ///     or "//NAME$DATA" will launch an application listening for an intent with the
    ///     action "com.honeywell.scantointent.intent.action.NAME". Data if present will
    ///     be included as an extra. The extra key for the data is "com.honeywell.scantointent.intent.extra.DATA".
    ///     Barcodes starting with "//" will not cause a Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.BarcodeDataReady
    ///     event if this setting is true. This setting is true by default on Honeywell Android
    ///     computers.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string DataProcessorScanToIntent = "DPR_SCAN_TO_INTENT";

    /// <summary>
    ///     Setting key to specify the data added to the end of the barcode data. This is
    ///     often referred to as the postamble.
    ///     The value for this setting should be a string.
    /// </summary>
    public const string DataProcessorSuffix = "DPR_SUFFIX";

    /// <summary>
    ///     Setting key to specify the data added to the beginning of the barcode data to
    ///     indicate the symbology. This is added before the data, but after the prefix specified
    ///     in Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingKeys.DataProcessorPrefix.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.DataProcessorSymbologyPrefix_AIM
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.DataProcessorSymbologyPrefix_Honeywell
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.DataProcessorSymbologyPrefix_None
    /// </summary>
    public const string DataProcessorSymbologyPrefix = "DPR_SYMBOLOGY_PREFIX";

    /// <summary>
    ///     Setting key to set the bottom edge of the scan window within the scanner's overall
    ///     image window. A value of 50 is the center of the image window, and 100 is the
    ///     bottom.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DecodeWindowBottom = "DEC_WINDOW_BOTTOM";

    /// <summary>
    ///     Setting key to set the left edge of the scan window within the scanner's overall
    ///     image window. A value of 0 is the left edge of the image window, and 50 is the
    ///     center.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DecodeWindowLeft = "DEC_WINDOW_LEFT";

    /// <summary>
    ///     Setting key to set the right edge of the scan window within the scanner's overall
    ///     image window. A value of 50 is the center of the image window, and 100 is the
    ///     right edge.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DecodeWindowRight = "DEC_WINDOW_RIGHT";

    /// <summary>
    ///     Setting key to set the top edge of the scan window within the scanner's overall
    ///     image window. A value of 0 is the top of the image window, and 50 is the center.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DecodeWindowTop = "DEC_WINDOW_TOP";

    /// <summary>
    ///     Setting key to enable or disable the DotCode symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string DotCodeEnabled = "DEC_DOTCODE_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding DotCode barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DotCodeMaximumLength = "DEC_DOTCODE_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding DotCode barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string DotCodeMinimumLength = "DEC_DOTCODE_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the requirement for EAN-13 add-on 2 or add-on
    ///     5 to be enabled. If enabled, only codes with add-on enabled will be decoded.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13AddendaRequiredEnabled = "DEC_EAN13_ADDENDA_REQUIRED";

    /// <summary>
    ///     Setting key to enable or disable adding a space separation between the EAN-13
    ///     bar code data and the add-on characters in the decode result.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13AddendaSeparatorEnabled = "DEC_EAN13_ADDENDA_SEPARATOR";

    /// <summary>
    ///     Setting key to enable or disable EAN-13 check digit transmission.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13CheckDigitTransmitEnabled = "DEC_EAN13_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the EAN-13 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13Enabled = "DEC_EAN13_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable reading the 5 chars addendum of EAN-13 barcodes.
    ///     Failure to decode the full add-on will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13FiveCharAddendaEnabled = "DEC_EAN13_5CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable reading the 2 chars addendum of EAN-13 barcode.
    ///     Failure to decode the full add-on will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean13TwoCharAddendaEnabled = "DEC_EAN13_2CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the requirement for EAN-8 add-on 2 or add-on
    ///     5 to be enabled. If enabled, only codes with add-on enabled will be decoded.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8AddendaRequiredEnabled = "DEC_EAN8_ADDENDA_REQUIRED";

    /// <summary>
    ///     Setting key to enable or disable adding a space separation between the EAN-8
    ///     bar code data and the add-on characters in the decode result.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8AddendaSeparatorEnabled = "DEC_EAN8_ADDENDA_SEPARATOR";

    /// <summary>
    ///     Setting key to enable or disable EAN-8 check digit transmission.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8CheckDigitTransmitEnabled = "DEC_EAN8_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the EAN-8 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8Enabled = "DEC_EAN8_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable reading the 5 chars addendum of EAN-8 barcodes.
    ///     Failure to decode the full add-on will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8FiveCharAddendaEnabled = "DEC_EAN8_5CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable reading the 2 chars addendum of EAN-8 barcodes.
    ///     Failure to decode the full add-on will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Ean8TwoCharAddendaEnabled = "DEC_EAN8_2CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to set EANUCC emulation mode.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.EanUccEmulationMode_Gs1128Emulation
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.EanUccEmulationMode_Gs1CodeExpansionOff
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.EanUccEmulationMode_Gs1DatabarEmulation
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.EanUccEmulationMode_Gs1Ean8toEan13Conversion
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.EanUccEmulationMode_Gs1EmulationOff
    /// </summary>
    public const string EanUccEmulationMode = "DEC_EANUCC_EMULATION_MODE";

    /// <summary>
    ///     Setting key to enable or disable the Grid Matrix symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string GridMatrixEnabled = "DEC_GRIDMATRIX_ENABLED";

    /// <summary>
    ///     Setting key to set the maximum length for decoding Grid Matrix barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string GridMatrixMaximumLength = "DEC_GRIDMATRIX_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set the minimum length for decoding Grid Matrix barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string GridMatrixMinimumLength = "DEC_GRIDMATRIX_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the GS1-128 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Gs1128Enabled = "DEC_GS1_128_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding GS1-128 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Gs1128MaximumLength = "DEC_GS1_128_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding GS1-128 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Gs1128MinimumLength = "DEC_GS1_128_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Han Xin symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string HanXinEnabled = "DEC_HANXIN_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Han Xin barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string HanXinMaximumLength = "DEC_HANXIN_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Han Xin barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string HanXinMinimumLength = "DEC_HANXIN_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the International Air Transportation Association
    ///     (IATA) 2 of 5 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Iata25Enabled = "DEC_IATA25_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding IATA 2 of 5 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Iata25MaximumLength = "DEC_IATA25_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding IATA 2 of 5 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Iata25MinimumLength = "DEC_IATA25_MIN_LENGTH";

    /// <summary>
    ///     Setting key to set the check digit mode for Interleaved 2 of 5 barcodes.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Interleaved25CheckDigitMode_Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Interleaved25CheckDigitMode_CheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Interleaved25CheckDigitMode_NoCheck
    /// </summary>
    public const string Interleaved25CheckDigitMode = "DEC_I25_CHECK_DIGIT_MODE";

    /// <summary>
    ///     Setting key to enable or disable the Interleaved 2 of 5 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Interleaved25Enabled = "DEC_I25_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Interleaved 2 of 5 barcodes.
    ///     Barcodes exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Interleaved25MaximumLength = "DEC_I25_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Interleaved 2 of 5 barcodes.
    ///     Barcodes that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Interleaved25MinimumLength = "DEC_I25_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the ISBT 128 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Isbt128Enabled = "DEC_C128_ISBT_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the Korean Post symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string KoreanPostEnabled = "DEC_KOREA_POST_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Korean Post barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string KoreanPostMaximumLength = "DEC_KOREA_POST_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Korean Post barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string KoreanPostMinimumLength = "DEC_KOREA_POST_MIN_LENGTH";

    /// <summary>
    ///     Setting key for enabling this function when scanning damaged or badly printed
    ///     1-D bar codes. This setting enhances the ability to read these types of bar codes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string LinearDamageImprovements = "DEC_LINEAR_DAMAGE_IMPROVEMENTS";

    /// <summary>
    ///     Setting key to enable or disable the Matrix 2 of 5 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Matrix25Enabled = "DEC_M25_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Matrix 2 of 5 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Matrix25MaximumLength = "DEC_M25_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Matrix 2 of 5 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Matrix25MinimumLength = "DEC_M25_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Maxicode symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string MaxicodeEnabled = "DEC_MAXICODE_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Maxicode barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MaxicodeMaximumLength = "DEC_MAXICODE_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Maxicode barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MaxicodeMinimumLength = "DEC_MAXICODE_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Micro PDF417 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string MicroPdf417Enabled = "DEC_MICROPDF_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Micro PDF417 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MicroPdf417MaximumLength = "DEC_MICROPDF_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Micro PDF417 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MicroPdf417MinimumLength = "DEC_MICROPDF_MIN_LENGTH";

    /// <summary>
    ///     Setting key to set the check digit mode for MSI barcodes.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_DoubleMod10Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_DoubleMod10CheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_NoCheck
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_SingleMod10Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_SingleMod10CheckAndStrip
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_SingleMod11PlusMod10Check
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.MsiCheckDigitMode_SingleMod11PlusMod10CheckAndStrip
    /// </summary>
    public const string MsiCheckDigitMode = "DEC_MSI_CHECK_DIGIT_MODE";

    /// <summary>
    ///     Setting key to enable or disable the MSI symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string MsiEnabled = "DEC_MSI_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding MSI barcodes. Barcodes that
    ///     don't meet the maximum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MsiMaximumLength = "DEC_MSI_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding MSI barcodes. Barcodes that
    ///     don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string MsiMinimumLength = "DEC_MSI_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable out of spec MSI codes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string MsiOutOfSpecSymbol = "DEC_PROP_MSIP_OUT_OF_SPEC_SYMBOL";

    /// <summary>
    ///     Setting key to enable or disable reading MSI with short margin
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string MsiShortMargin = "DEC_MSIP_SHORT_MARGIN";

    /// <summary>
    ///     Setting key to enable or disable the bad read notifications. This setting determines
    ///     whether the bad read beep will play when no bar code is decoded.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string NotificationBadReadEnabled = "NTF_BAD_READ_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable good read notifications. This setting determines
    ///     whether the good read beep will play on successful decode.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string NotificationGoodReadEnabled = "NTF_GOOD_READ_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable vibration during notifications. This setting
    ///     determines whether the device will vibrate when a notification occurs. Note that
    ///     this setting is ignored if the device's ringer mode is set to SILENT.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string NotificationVibrateEnabled = "NTF_VIBRATE_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the PDF417 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Pdf417Enabled = "DEC_PDF417_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding PDF417 barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Pdf417MaximumLength = "DEC_PDF417_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding PDF417 barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Pdf417MinimumLength = "DEC_PDF417_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable one or more 2D postal symbologies. Enabling one grouping
    ///     option means disabling the previously selected grouping.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Australia
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Bpo
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Canada
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Dutch
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_InfoMail
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_InfoMailAndBpo
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Japan
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_None
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Planet
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnet
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUpu
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUpuAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUpuAndUspsPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUpuPlusBnB
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetAndUspsPlusBnB
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndPostnetPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndUpu
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndUpuAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PlanetAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Postnet
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUpu
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUpuAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUpuAndUspsPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUpuPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetAndUspsPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_PostnetPlusBnb
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Upu
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_UpuAndUsps
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.Postal2DMode_Usps
    /// </summary>
    public const string Postal2DMode = "DEC_POSTAL_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the check digit transmission for PLANET barcodes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string PlanetCheckDigitTransmitEnabled = "DEC_PLANETCODE_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the check digit transmission for POSTNET barcodes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string PostnetCheckDigitTransmitEnabled = "DEC_POSTNET_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the QR Code symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string QrCodeEnabled = "DEC_QR_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding QR Code barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string QrCodeMaximumLength = "DEC_QR_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding QR Code barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string QrCodeMinimumLength = "DEC_QR_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the GS1 DataBar Omnidirectional symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string RssEnabled = "DEC_RSS_14_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the GS1 DataBar Expanded symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string RssExpandedEnabled = "DEC_RSS_EXPANDED_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding GS1 DataBar Expanded barcodes.
    ///     Barcodes exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string RssExpandedMaximumLength = "DEC_RSS_EXPANDED_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding GS1 DataBar Expanded barcodes.
    ///     Barcodes that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string RssExpandedMinimumLength = "DEC_RSS_EXPANDED_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the GS1 DataBar Limited symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string RssLimitedEnabled = "DEC_RSS_LIMITED_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the Standard 2 of 5 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Standard25Enabled = "DEC_S25_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Standard 2 of 5 barcodes.
    ///     Barcodes exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Standard25MaximumLength = "DEC_S25_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Standard 2 of 5 barcodes.
    ///     Barcodes that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string Standard25MinimumLength = "DEC_S25_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable the Telepen symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string TelepenEnabled = "DEC_TELEPEN_ENABLED";

    /// <summary>
    ///     Setting key to set maximum code length for decoding Telepen barcodes. Barcodes
    ///     exceeding the maximum length will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string TelepenMaximumLength = "DEC_TELEPEN_MAX_LENGTH";

    /// <summary>
    ///     Setting key to set minimum code length for decoding Telepen barcodes. Barcodes
    ///     that don't meet the minimum length requirement will not be decoded.
    ///     The value for this setting should be an integer.
    /// </summary>
    public const string TelepenMinimumLength = "DEC_TELEPEN_MIN_LENGTH";

    /// <summary>
    ///     Setting key to enable or disable old-style Telepen.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string TelepenOldStyleEnabled = "DEC_TELEPEN_OLD_STYLE";

    /// <summary>
    ///     Setting key to enable or disable the TLC 39 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string Tlc39Enabled = "DEC_TLC39_ENABLED";

    /// <summary>
    ///     Setting key to set the delay before starting to scan after the aimer is turned
    ///     on.
    ///     The value for this setting should be an integer (in milliseconds).
    /// </summary>
    public const string TriggerScanDelay = "TRIG_SCAN_DELAY";

    /// <summary>
    ///     Setting key to set the trigger scan mode.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_Continuous
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_OneShot
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_ReadOnRelease
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_ReadOnSecondTriggerPress
    /// </summary>
    public const string TriggerScanMode = "TRIG_SCAN_MODE";

    /// <summary>
    ///     Setting key to set the time period before the scanner can reread the same barcode
    ///     in continuous trigger scan mode.
    ///     The value for this setting should be an integer (in milliseconds).
    ///     Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingKeys.TriggerScanMode Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_Continuous
    /// </summary>
    public const string TriggerScanSameSymbolTimeout = "TRIG_SCAN_SAME_SYMBOL_TIMEOUT";

    /// <summary>
    ///     Setting key to enable or disable same symbol timeout. If the setting value is
    ///     true, you may specify the Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingKeys.TriggerScanSameSymbolTimeout
    ///     to allow the scanner to reread the same barcode in continuous trigger scan mode.
    ///     The value for this setting should be boolean.
    ///     Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingKeys.TriggerScanMode Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.TriggerScanMode_Continuous
    /// </summary>
    public const string TriggerScanSameSymbolTimeoutEnabled = "TRIG_SCAN_SAME_SYMBOL_TIMEOUT_ENABLED";

    /// <summary>
    ///     Setting key to set the trigger timeout. The behavior depends on the scanner.
    ///     For Honeywell internal scanners, this setting indicates how long the scanner
    ///     will remain on while the scan trigger is pressed. Once this timeout has expired,
    ///     the scanner will be automatically turned off to save power.
    ///     The value for this setting should be an integer (in seconds).
    /// </summary>
    public const string TriggerTimeout = "TRIG_AUTO_MODE_TIMEOUT";

    /// <summary>
    ///     Setting key to enable or disable the Trioptic symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string TriopticEnabled = "DEC_TRIOPTIC_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the requirement for UPCA add-on 2 or add-on
    ///     5 to be enabled. If enabled, only codes with add-on enabled will be decoded.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcAAddendaRequiredEnabled = "DEC_UPCA_ADDENDA_REQUIRED";

    /// <summary>
    ///     Setting key to enable or disable adding a space separation between the UPCA bar
    ///     code data and the add-on characters in the decode result.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcAAddendaSeparatorEnabled = "DEC_UPCA_ADDENDA_SEPARATOR";

    /// <summary>
    ///     Setting key to enable or disable the check digit transmission for UPCA barcodes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcACheckDigitTransmitEnabled = "DEC_UPCA_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable UPC-A Coupon Extended Code. If enabled, the
    ///     primary UPC-A coupon code with a supplemental barcode can be decoded and the
    ///     data are combined.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcACombineCouponCodeModeEnabled = "DEC_COMBINE_COUPON_CODES";

    /// <summary>
    ///     Setting key to enable or disable UPC-A Coupon Code.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcACouponCodeModeEnabled = "DEC_COUPON_CODE_MODE";

    /// <summary>
    ///     Setting key to enable or disable the UPC-A symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcAEnable = "DEC_UPCA_ENABLE";

    /// <summary>
    ///     Setting key to enable or disable UPC-A add-on 5. Failure to decode the full add-on
    ///     will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcAFiveCharAddendaEnabled = "DEC_UPCA_5CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable UPC-A number system transmission.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcANumberSystemTransmitEnabled = "DEC_UPCA_NUMBER_SYSTEM_TRANSMIT";

    /// <summary>
    ///     Setting key to translate UPC-A to EAN13.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcATranslateEan13 = "DEC_UPCA_TRANSLATE_TO_EAN13";

    /// <summary>
    ///     Setting key to enable or disable UPC-A add-on 2. Failure to decode the full add-on
    ///     will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcATwoCharAddendaEnabled = "DEC_UPCA_2CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the requirement for UPC-E add-on 2 or add-on
    ///     5 to be enabled. If enabled, only codes with add-on enabled will be decoded.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcEAddendaRequiredEnabled = "DEC_UPCE_ADDENDA_REQUIRED";

    /// <summary>
    ///     Setting key to enable or disable adding a space separation between the UPC-E
    ///     barcode data and the add-on characters in the decode result.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcEAddendaSeparatorEnabled = "DEC_UPCE_ADDENDA_SEPARATOR";

    /// <summary>
    ///     Setting key to enable or disable the check digit transmission for UPC-E barcodes.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcECheckDigitTransmitEnabled = "DEC_UPCE_CHECK_DIGIT_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable the UPC-E1 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcE1Enabled = "DEC_UPCE1_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable the UPC-E0 symbology.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcEEnabled = "DEC_UPCE0_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable expanding a UPC-E barcode into a UPC-A standard
    ///     code.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcEExpandToUpcA = "DEC_UPCE_EXPAND";

    /// <summary>
    ///     Setting key to enable or disable UPC-E add-on 5. Failure to decode the full add-on
    ///     will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcEFiveCharAddendaEnabled = "DEC_UPCE_5CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to enable or disable UPC-E number system transmission.
    ///     The value for this setting should be boolean.
    /// </summary>
    public const string UpcENumberSystemTransmitEnabled = "DEC_UPCE_NUMBER_SYSTEM_TRANSMIT";

    /// <summary>
    ///     Setting key to enable or disable UPC-E add-on 2. Failure to decode the full add-on
    ///     will result in an overall decode failure.
    ///     The value for this setting should be boolean.
    ///     
    /// </summary>
    public const string UpcETwoCharAddendaEnabled = "DEC_UPCE_2CHAR_ADDENDA_ENABLED";

    /// <summary>
    ///     Setting key to specify whether normal or inverse decoding for linear symbologies
    ///     is enabled during the execution of decode. By default normal video is enabled.
    ///     The value for this setting should be one of the values below. Use the Honeywell.AIDC.CrossPlatform.BarcodeReaderBase.SettingValues
    ///     property of the Honeywell.AIDC.CrossPlatform.BarcodeReader instance to reference
    ///     these predefined values.
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.VideoReverseEnabled_Inverse
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.VideoReverseEnabled_Normal
    ///     • Honeywell.AIDC.CrossPlatform.BarcodeReaderSettingValues.VideoReverseEnabled_NormalAndInverse
    /// </summary>
    public const string VideoReverseEnabled = "DEC_VIDEO_REVERSE_ENABLED";

}
