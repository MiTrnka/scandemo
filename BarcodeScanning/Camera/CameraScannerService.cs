using Microsoft.Extensions.Logging;

namespace Kodys.Maui.BarcodeScanning.Camera
{
    internal class CameraScannerService : IScannerService
    {
        private bool scannerEnabled;
        private readonly CamerScannerOptions? scannerOptions;
        private readonly ILogger? logger;

        public bool IsHardwareScanner => false;

        public event EventHandler<Barcode>? BarcodeScannedEventHandler;

        public CameraScannerService(CamerScannerOptions? scannerOptions = null, ILogger? logger = null)
        {
            this.scannerOptions = scannerOptions;
            this.logger = logger;
        }

        public void DisableScanner()
        {
            scannerEnabled = false;
            logger?.LogDebug("Scanner disabled");
        }

        public void EnableScanner()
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
                    CameraModalViewModel viewModel = new();
                    viewModel.BarcodeScannedEventHandler += async (sender, barcode) =>
                    {
                        await Shell.Current.Navigation.PopModalAsync();
                        BarcodeScannedEventHandler?.Invoke(this, barcode);

                    };
#if ANDROID
                    await Shell.Current.Navigation.PushModalAsync(new CameraModalPage(viewModel));
#endif
                }
                finally
                {
                    guard = false;
                }
            }
        }
    }
}
