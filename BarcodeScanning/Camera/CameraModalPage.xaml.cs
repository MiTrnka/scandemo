#if IOS || ANDROID
using BarcodeScanner.Mobile.Maui;
using Microsoft.Maui.Controls;
using System.Linq;
#endif

namespace Kodys.Maui.BarcodeScanning.Camera;


public partial class CameraModalPage : ContentPage
{
    public CameraModalPage()
    {
        InitializeComponent();
    }
    public CameraModalPage(CameraModalViewModel viewModel) : this()
    {
        BindingContext = viewModel;
#if IOS || ANDROID
        CameraView camera = new()
        {
            OnDetectedCommand = viewModel.OnDetectedCommand,
            VibrationOnDetected = false,
            CaptureQuality = BarcodeScanner.Mobile.Core.CaptureQuality.High,
            
        };
        camera.SetBinding(CameraView.TorchOnProperty, nameof(CameraModalViewModel.TorchOn));
        camera.SetBinding(CameraView.IsScanningProperty, nameof(CameraModalViewModel.IsScanning));

        MainGrid.Add(camera);
#endif
    }
}