using GorselProgramlama3.Models;
using GorselProgramlama3.Services;
using System.Collections.ObjectModel;

namespace GorselProgramlama3.Pages;

public partial class WeatherPage : ContentPage
{
    private readonly WeatherStorageService _store = new();
    private readonly ObservableCollection<WeatherCity> _cities = new();

    public WeatherPage()
    {
        InitializeComponent();
        CityList.ItemsSource = _cities;

        // async lambda şart:
        CityList.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection?.FirstOrDefault() is WeatherCity c)
            {
                // Burada await gerekirse güvenle kullanabilirsin.
                // Şimdilik sadece WebView güncelliyoruz.
                MgmWeb.Source = c.Source;

                // seçimden sonra highlight kalmasın
                CityList.SelectedItem = null;
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _cities.Clear();
        var loaded = await _store.LoadAsync();
        foreach (var c in loaded)
            _cities.Add(c);

        if (_cities.Count > 0)
            MgmWeb.Source = _cities[0].Source;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = CityEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Uyarı", "Şehir adı boş olamaz.", "Tamam");
            return;
        }

        var normalized = WeatherStorageService.NormalizeCity(name);
        var city = new WeatherCity { Name = name, Normalized = normalized };

        _cities.Add(city);
        CityEntry.Text = "";
        MgmWeb.Source = city.Source;

        await _store.SaveAsync(_cities.ToList());
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not WeatherCity city) return;

        var ok = await DisplayAlert("Sil", $"{city.Name} silinsin mi?", "Evet", "Hayır");
        if (!ok) return;

        _cities.Remove(city);
        await _store.SaveAsync(_cities.ToList());
    }
    private async void OnCitySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not WeatherCity c) return;

        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new WeatherDetailPage(c));
    }

}
