using GorselProgramlama3.Models;
using GorselProgramlama3.Services;
using System.Collections.ObjectModel;

namespace GorselProgramlama3.Pages;

public partial class NewsPage : ContentPage
{
    private readonly NewsService _svc = new();
    private readonly ObservableCollection<NewsItem> _items = new();
    private string _currentKey = "Gündem";

    public NewsPage()
    {
        InitializeComponent();
        NewsList.ItemsSource = _items;

        NewsList.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection?.FirstOrDefault() is not NewsItem item) return;
            NewsList.SelectedItem = null;
            await Navigation.PushAsync(new NewsDetailPage(item));
        };

        // varsayılan
        HighlightTab(BtnGundem);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnCategoryClicked(object sender, EventArgs e)
    {
        if (sender is not Button b) return;

        _currentKey = b.Text; // "Gündem" vs.
        HighlightTab(b);
        await LoadAsync();
    }

    private void HighlightTab(Button selected)
    {
        foreach (var b in new[] { BtnGundem, BtnEkonomi, BtnSpor, BtnBilim })
        {
            b.BackgroundColor = Colors.Transparent;
            b.TextColor = Colors.Black;
        }

        selected.BackgroundColor = Colors.Orange;
        selected.TextColor = Colors.White;
    }

    private async Task LoadAsync()
    {
        Busy.IsVisible = Busy.IsRunning = true;
        try
        {
            _items.Clear();

            // NewsService içinde bu anahtarlarla rss url map olmalı
            var rssUrl = _svc.GetRssUrlByCategory(_currentKey);
            var list = await _svc.GetNewsAsync(rssUrl);

            foreach (var x in list)
                _items.Add(x);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Haberler alınamadı: {ex.Message}", "Tamam");
        }
        finally
        {
            Busy.IsVisible = Busy.IsRunning = false;
        }
    }
}
