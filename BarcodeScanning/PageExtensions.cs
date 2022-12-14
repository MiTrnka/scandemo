using Kodys.Maui.CommonUtils;

namespace Kodys.Maui.BarcodeScanning;

public static class PageExtensions
{
    public static void SetViewModel<TViewModel>(this Page page, TViewModel viewModel) where TViewModel : BindableBase
    {
        if (viewModel is ScannerViewModel vm)
            page.Behaviors.Add(new ScannerViewModelBehavior(vm));
        page.BindingContext = viewModel;
    }
}