using BarcodeScanner.Mobile.Core;

namespace Kodys.Maui.BarcodeScanning.Demo
{
    public partial class MainPage : ContentPage
    {
        IScannerService scannerService;
        public string Text { get; set; }
        public MainPage()
        {
            InitializeComponent();
        }

        public MainPage(IScannerService scannerService) : this()
        {
            this.scannerService = scannerService;
            scannerService.BarcodeScannedEventHandler += ScannerService_BarcodeScannedEventHandler;
        }

        private void ScannerService_BarcodeScannedEventHandler(object sender, Barcode e)
        {
            Text = e.Data;
        }

        //private void FlashlightButton_Clicked(object sender, EventArgs e)
        //{
        //    Camera.TorchOn = !Camera.TorchOn;
        //}

        //private async void CameraView_OnDetected(object sender, OnDetectedEventArg e)
        //{
        //    List<BarcodeResult> obj = e.BarcodeResults;

        //    string result = string.Empty;
        //    for (int i = 0; i < obj.Count; i++)
        //    {
        //        result += $"Type : {obj[i].BarcodeType}, Value : {obj[i].DisplayValue}{Environment.NewLine}";
        //    }
        //    this.Dispatcher.Dispatch(async () =>
        //    {
        //        await DisplayAlert("Result", result, "OK");
        //        //GoogleVisionBarCodeScanner.Methods.SetIsScanning(true);
        //        //await Navigation.PopModalAsync();
        //        Camera.IsScanning = true;
        //    });

        //}
        //private void StartScanningButton_Clicked(object sender, EventArgs e)
        //{
        //    Camera.IsScanning = true;
        //}

        private async void Test_command(object sender, EventArgs e)
        {
            if (await BarcodeScanner.Mobile.Maui.Methods.AskForRequiredPermission())
            {
                scannerService.EnableScanner();
                scannerService.SoftwareTrigger(true);
            }
            //await Shell.Current.Navigation.PushModalAsync(new Camera.CameraModalPage(new Camera.CameraModalViewModel()));

        }
    }
}