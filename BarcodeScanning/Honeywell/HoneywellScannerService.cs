using Honeywell.AIDC.CrossPlatform;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel;

namespace Kodys.Maui.BarcodeScanning.Honeywell;

public class HoneywellScannerService : IScannerService
{
    public string ScannerStatus { get; set; }

    private readonly ILogger? logger;
    private BarcodeReader? mReader = default;
    private readonly Dictionary<string, object> settings;
    private string TAG => GetType().FullName!;
    public event EventHandler<Barcode>? BarcodeScannedEventHandler;
    public event EventHandler<string>? ScannerStatusChangedEventHandler;

    public HoneywellScannerService(ILogger logger) : this(logger, null)
    {
    }

    ~HoneywellScannerService()
    {
        _ = CloseReaderAsync();
    }

    public HoneywellScannerService(ILogger? logger, Dictionary<string, object>? scannerSettings)
    {
        this.logger = logger;
        settings = scannerSettings ?? GetDefaultSettings();
        _ = OpenReaderAsync();
    }

    private Dictionary<string, object> GetDefaultSettings() => new Dictionary<string, object>
        {
            {Reader.SettingKeys.TriggerScanMode, Reader.SettingValues.TriggerScanMode_OneShot },
            {Reader.SettingKeys.QrCodeEnabled, true },
            {Reader.SettingKeys.Code128Enabled, true },
            {Reader.SettingKeys.Code39Enabled, true },
            {Reader.SettingKeys.Ean8Enabled, true },
            {Reader.SettingKeys.Ean8CheckDigitTransmitEnabled, true },
            {Reader.SettingKeys.Ean13Enabled, true },
            {Reader.SettingKeys.Ean13CheckDigitTransmitEnabled, true },
            {Reader.SettingKeys.Interleaved25Enabled, true },
            {Reader.SettingKeys.Interleaved25MaximumLength, 100 },
            {Reader.SettingKeys.Postal2DMode, Reader.SettingValues.Postal2DMode_None }
        };

    private BarcodeReader Reader
    {
        get
        {
            if (mReader == default)
            {
                mReader = new BarcodeReader();
                mReader.BarcodeDataReady += MBarcodeReader_BarcodeDataReady;
            }
            return mReader;
        }
    }

    public bool IsHardwareScanner => true;

    private void MBarcodeReader_BarcodeDataReady(object? sender, BarcodeDataArgs e)
    {
        if (MainThread.IsMainThread)
        {
            BarcodeScannedEventHandler?.Invoke(null, new Barcode(e.Data, type: e.SymbologyName));
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(() => { BarcodeScannedEventHandler?.Invoke(null, new Barcode(e.Data, type: e.SymbologyName)); });
        }
    }

    public async Task OpenReaderAsync()
    {
        BarcodeReaderBase.Result result = await Reader.OpenAsync();
        if (result.Code == BarcodeReaderBase.Result.Codes.SUCCESS ||
            result.Code == BarcodeReaderBase.Result.Codes.READER_ALREADY_OPENED)
        {
            await SetScannerAndSymbologySettings();
        }
        else
        {
            logger?.LogError(TAG, $"Unable to open reader. {result.Code}, {result.Message}");
        }
    }

    public async Task CloseReaderAsync()
    {
        BarcodeReaderBase.Result result = await Reader.CloseAsync();
        if (result.Code != BarcodeReaderBase.Result.Codes.SUCCESS)
        {
            logger?.LogError(TAG, $"Unable to close reader. {result.Code}, {result.Message}");
        }
    }

    private async Task SetScannerAndSymbologySettings()
    {
        if (Reader.IsReaderOpened)
        {
            BarcodeReaderBase.Result result = await Reader.SetAsync(settings);
            if (result.Code != BarcodeReaderBase.Result.Codes.SUCCESS)
            {
                logger?.LogError(TAG, $"Unable to set config to reader. {result.Code}, {result.Message}");
            }
        }
    }

    public void DisableScanner(bool forceEnable = false)
    {
        // Honeywell did NOT provide disabling scanner
    }

    public void EnableScanner(bool forceEnable = false)
    {
        // Honeywell did NOT provide enabling scanner
    }

    public void UnreqisterBroadcastReceiver()
    {
        if (mReader is not null)
            mReader.BarcodeDataReady -= MBarcodeReader_BarcodeDataReady;
    }

    public void SoftwareTrigger(bool on)
    {
        _ = Reader.SoftwareTriggerAsync(on);
    }
}
