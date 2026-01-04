using GorselProgramlama3.Models;
using GorselProgramlama3.Services;


namespace GorselProgramlama3.Pages;

public partial class NewsListTab : ContentPage
{
    private readonly NewsService _svc = new();

    public static readonly BindableProperty RssUrlProperty =
        BindableProperty.Create(nameof(RssUrl), typeof(string), typeof(NewsListTab), default(string));

    public string RssUrl
    {
        get => (string)GetValue(RssUrlProperty);
        set => SetValue(RssUrlProperty, value);
    }

    public NewsListTab()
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
        try
        {
            Busy.IsVisible = Busy.IsRunning = true;
            NewsView.ItemsSource = await _svc.GetNewsAsync(RssUrl);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
        finally
        {
            Busy.IsVisible = Busy.IsRunning = false;
        }
    }

    private async void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not NewsItem item) return;
        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new NewsDetailPage(item));
    }
}
