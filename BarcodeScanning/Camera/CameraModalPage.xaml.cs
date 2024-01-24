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
    }
}