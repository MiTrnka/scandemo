namespace Kodys.Maui.BarcodeScanning;

internal class ScannerViewModelBehavior : Behavior<Page>
{
    readonly ScannerViewModel _viewMode;
    public ScannerViewModelBehavior(ScannerViewModel viewModel)
    {
        _viewMode = viewModel;
    }
    protected override void OnAttachedTo(Page bindable)
    {
        base.OnAttachedTo(bindable);
        bindable.NavigatedTo += _viewMode.OnNavigatedTo;
        bindable.NavigatedFrom += _viewMode.OnNavigatedFrom;
    }

    protected override void OnDetachingFrom(Page bindable)
    {
        base.OnDetachingFrom(bindable);
        bindable.NavigatedTo -= _viewMode.OnNavigatedTo;
        bindable.NavigatedFrom -= _viewMode.OnNavigatedFrom;
    }
}
