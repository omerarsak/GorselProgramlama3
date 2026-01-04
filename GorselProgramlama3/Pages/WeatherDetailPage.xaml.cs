using GorselProgramlama3.Models;

namespace GorselProgramlama3.Pages;

public partial class WeatherDetailPage : ContentPage
{
    public WeatherDetailPage(WeatherCity city)
    {
        InitializeComponent();
        Title = city.Name;
        Web.Source = city.Source;
    }
}
