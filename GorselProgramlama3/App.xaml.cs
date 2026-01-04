using GorselProgramlama3.Pages;
using GorselProgramlama3.Services;

namespace GorselProgramlama3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        ThemeService.ApplySavedTheme();

        MainPage = new NavigationPage(new LoginPage());
    }
}
