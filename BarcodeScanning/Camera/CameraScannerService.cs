using Microsoft.Extensions.Logging;

namespace Kodys.Maui.BarcodeScanning.Camera
{
    public class CameraScannerService : IScannerService
    {

        public string ScannerStatus { get; set; }

        private bool scannerEnabled;
        private readonly CamerScannerOptions? scannerOptions;
        private readonly ILogger? logger;

        public bool IsHardwareScanner => false;

        public event EventHandler<Barcode>? BarcodeScannedEventHandler;
        public event EventHandler<string>? ScannerStatusChangedEventHandler;

        public CameraScannerService(CamerScannerOptions? scannerOptions = null, ILogger? logger = null)
        {
            this.scannerOptions = scannerOptions;
            this.logger = logger;
        }

        public void DisableScanner(bool forceEnable = false)
        {
            scannerEnabled = false;
            logger?.LogDebug("Scanner disabled");
        }

        public void EnableScanner(bool forceEnable = false)
        {
            scannerEnabled = true;
            logger?.LogDebug("Scanner enabled");
        }

        private bool guard;
        public async void SoftwareTrigger(bool on)
        {
            if (on && scannerEnabled && !guard)
            {
                guard = true;
                logger?.LogDebug("ZXingService Soft trigger");
                try
                {
#if ANDROID
                    if (!await BarcodeScanner.Mobile.Methods.AskForRequiredPermission()) return;
#endif
                    CameraModalViewModel viewModel = new();
                    viewModel.BarcodeScannedEventHandler += async (sender, barcode) =>
                    {
                        await Shell.Current.Navigation.PopModalAsync();
                        BarcodeScannedEventHandler?.Invoke(this, barcode);

                    };
                    await Shell.Current.Navigation.PushModalAsync(new CameraModalPage(viewModel));
                }
                finally
                {
                    guard = false;
                }
            }
        }
    }
}
