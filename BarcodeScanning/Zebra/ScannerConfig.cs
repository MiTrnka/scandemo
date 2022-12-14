namespace Kodys.Maui.BarcodeScanning.Zebra;

public class ScannerConfig
{
    public string ProfileName { get; set; }
    public bool IsKeystroke_output { get; set; }

    public bool IsContinuous { get; set; }
    public TriggerType TriggerType { get; set; }

    public bool? IsAztec { get; set; }
    public bool? IsCode11 { get; set; }
    public bool? IsCode128 { get; set; }
    public bool? IsCode39 { get; set; }
    public bool? IsCode93 { get; set; }
    public bool? IsCodaBar { get; set; }
    public bool? IsD2of5 { get; set; }
    public bool? IsDataMatrix { get; set; }
    public bool? IsDotCode { get; set; }
    public bool? IsEAN13 { get; set; }
    public bool? IsEAN8 { get; set; }
    public bool? IsGridMatrix { get; set; }
    public bool? IsGS1DataBar { get; set; }
    public bool? IsGS1DataMatrix { get; set; }
    public bool? IsGS1QRCode { get; set; }
    public bool? IsI2of5 { get; set; }
    public bool? IsMicroQR { get; set; }
    public bool? IsPDF417 { get; set; }
    public bool? IsQRCode { get; set; }
    public bool? IsTLC39 { get; set; }
    public bool? IsUPCA { get; set; }
    public bool? IsUPCE0 { get; set; }
    public bool? IsUPCE1 { get; set; }
    public bool? IsWebCode { get; set; }

    #region RFID
    /// <summary>
    /// Default false. Set to true for adding RFID part while creating DataWedge profile
    /// </summary>
    public bool SetRfid { get; set; }
    /// <summary>
    /// Default true. False = DataWedge profile rfid input not checked
    /// </summary>
    public bool? rfid_input_enabled { get; set; }
    /// <summary>
    /// Default true
    /// </summary>
    public bool? rfid_beeper_enable { get; set; }
    /// <summary>
    /// Default true
    /// </summary>
    public bool? rfid_led_enable { get; set; }
    /// <summary>
    /// 5 - 30. Default 30 (dBm)
    /// </summary>
    public int? rfid_antenna_transmit_power { get; set; }
    /// <summary>
    /// Default null = None = not used
    /// </summary>
    public string rfid_memory_bank { get; set; }
    /// <summary>
    /// 0 - 3. Default 1
    /// </summary>
    public int? rfid_session { get; set; }
    /// <summary>
    /// Default 1. 0 = Immediate, 1 = Continous
    /// </summary>
    public int? rfid_trigger_mode { get; set; }
    /// <summary>
    /// true/false. Default true
    /// </summary>
    public bool? rfid_filter_duplicate_tags { get; set; }
    /// <summary>
    /// true/false. Default true
    /// </summary>
    public bool? rfid_hardware_trigger_enabled { get; set; }
    /// <summary>
    /// 100 - 60000. Default 100 ms
    /// </summary>
    public int? rfid_tag_read_duration { get; set; }
    #endregion

    public ScannerConfig()
    {
        ProfileName = DatawedgeKey.DEFAULT_PROFILE_NAME;
        IsAztec = false;
        IsCode11 = true;
        IsCode128 = true;
        IsCode39 = true;
        IsCode93 = true;
        IsCodaBar = true;
        IsD2of5 = false;
        IsDataMatrix = true;
        IsDotCode = false;
        IsEAN13 = true;
        IsEAN8 = true;
        IsGridMatrix = false;
        IsGS1DataBar = true;
        IsGS1DataMatrix = true;
        IsGS1QRCode = false;
        IsI2of5 = true;
        IsMicroQR = false;
        IsPDF417 = true;
        IsQRCode = true;
        IsTLC39 = false;
        IsUPCA = true;
        IsUPCE0 = true;
        IsUPCE1 = true;
        IsWebCode = false;

        IsKeystroke_output = false;

        IsContinuous = true;
        TriggerType = TriggerType.HARD;

        #region RFID
        SetRfid = false;
        rfid_input_enabled = true;
        rfid_beeper_enable = true;
        rfid_led_enable = true;
        rfid_antenna_transmit_power = 30;
        rfid_memory_bank = null;
        rfid_session = 1;
        rfid_trigger_mode = 1;
        rfid_filter_duplicate_tags = true;
        rfid_hardware_trigger_enabled = true;
        rfid_tag_read_duration = 100;
        #endregion
    }

    public static ScannerConfig GetEmptyConfig()
    {
        return new ScannerConfig()
        {
            ProfileName = DatawedgeKey.DEFAULT_PROFILE_NAME,
            IsAztec = null,
            IsCode11 = null,
            IsCode128 = null,
            IsCode39 = null,
            IsCode93 = null,
            IsCodaBar = null,
            IsD2of5 = null,
            IsDataMatrix = null,
            IsDotCode = null,
            IsEAN13 = null,
            IsEAN8 = null,
            IsGridMatrix = null,
            IsGS1DataBar = null,
            IsGS1DataMatrix = null,
            IsGS1QRCode = null,
            IsI2of5 = null,
            IsMicroQR = null,
            IsPDF417 = null,
            IsQRCode = null,
            IsTLC39 = null,
            IsUPCA = null,
            IsUPCE0 = null,
            IsUPCE1 = null,
            IsWebCode = null,

            IsKeystroke_output = false,

            IsContinuous = true,
            TriggerType = TriggerType.HARD
        };
    }
}
