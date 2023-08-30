#if IOS || ANDROID
using BarcodeScanner.Mobile;
#endif
using Kodys.Maui.CommonUtils;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Kodys.Maui.BarcodeScanning.Camera;

public partial class CameraModalViewModel : BindableBase
{
    public event EventHandler<Barcode>? BarcodeScannedEventHandler;
    private bool torchOn;
    public bool TorchOn { get => torchOn; set => SetProperty(ref torchOn, value); }
    private bool isScanning;
    public bool IsScanning { get => isScanning; set => SetProperty(ref isScanning, value); }
    public ICommand TorchOnCommand { get; private set; }
    public ICommand OnDetectedCommand { get; private set; }

    public CameraModalViewModel()
    {
        TorchOnCommand = new Command(() => { TorchOn = !TorchOn; });
        IsScanning = true;
#if IOS || ANDROID
        OnDetectedCommand = new Command<OnDetectedEventArg>((e) =>
        {
            var barcodes = e.BarcodeResults
                .OrderBy(b => b.CornerPoints.First().Y)
                .Select(b => new Barcode(b.DisplayValue, b.RawValue, b.BarcodeType.ToString()))
                .ToList();
            var barcode = barcodes.FirstOrDefault();
            if (!barcode.Equals(default))
            {
                BarcodeScannedEventHandler?.Invoke(this, barcode);
            }
        });
#endif
    }
}
