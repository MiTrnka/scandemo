using BarcodeScanner.Mobile;

namespace Kodys.Maui.BarcodeScanning.Demo
{
    public partial class MainPage : ContentPage
    {
        readonly IScannerService scannerService; 
        public string Status { get; set; }
        public string Text { get; set; }
        public MainPage()
        {
            InitializeComponent();
        }

        public MainPage(IScannerService scannerService) : this()
        {
            this.scannerService = scannerService;
            scannerService.BarcodeScannedEventHandler += ScannerService_BarcodeScannedEventHandler;
            scannerService.ScannerStatusChangedEventHandler += ScannerService_ScannerStatusChangedEventHandler;
            BarcodeLabel.Text = "START";
        }

        private void ScannerService_ScannerStatusChangedEventHandler(object sender, string e)
        {
            StatusLabel.Text = e;
        }

        private void ScannerService_BarcodeScannedEventHandler(object sender, Barcode e)
        {
            BarcodeLabel.Text = e.Data + '\n' + BarcodeLabel.Text;
        }

        private async void Enable_command(object sender, EventArgs e)
        {
            if (await Methods.AskForRequiredPermission())
            {
                scannerService.EnableScanner();
                //scannerService.SoftwareTrigger(true);
            }
        }

        private async void Disable_command(object sender, EventArgs e)
        {
            if (await Methods.AskForRequiredPermission())
            {
                scannerService.DisableScanner();
            }
        }
    }
}