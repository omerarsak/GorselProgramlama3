using GorselProgramlama3.Services;

namespace GorselProgramlama3.Pages;

public partial class RatesPage : ContentPage
{
    private readonly CurrencyService _service = new();

    public RatesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Busy.IsVisible = true;
        Busy.IsRunning = true;

        var items = await _service.GetRatesAsync();
        RatesList.ItemsSource = items;

        Busy.IsRunning = false;
        Busy.IsVisible = false;
    }
}
