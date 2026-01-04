using GorselProgramlama3.Services;

namespace GorselProgramlama3.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ThemeSwitch.IsToggled = ThemeService.IsDark;
    }

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        ThemeService.ApplyTheme(e.Value);
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Session temizle
        Session.Uid = null;
        Session.IdToken = null;
        Session.Email = null;

        // Login ekranına dön
        Application.Current.MainPage = new NavigationPage(new LoginPage());
        await Task.CompletedTask;
    }
}
