using GorselProgramlama3.Services;

namespace GorselProgramlama3.Pages;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseAuthService _auth = new();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            var email = EmailEntry.Text?.Trim() ?? "";
            var pass = PasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                await DisplayAlert("Uyarı", "E-posta ve şifre giriniz.", "Tamam");
                return;
            }

            var result = await _auth.LoginAsync(email, pass);

            // Oturum bilgileri (Auth tarafı)
            Session.Uid = result.Uid;
            Session.IdToken = result.IdToken;
            Session.Email = result.Email;

            // İstenen gereksinim: kullanıcıdan bağımsız sabit profil bilgileri
            Session.FullName = "Ömer Faruk Arşak";
            Session.StudentNo = "23640310035";
            Session.Department = "Bilgisayar Mühendisliği";

            // Menü tabanlı uygulamaya geç
            Application.Current!.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Giriş Başarısız", ex.Message, "Tamam");
        }
    }

    private async void OnGoRegisterClicked(object sender, EventArgs e)
    {
        // Eğer Login ekranından Register'a geçiş butonun varsa
        await Navigation.PushAsync(new RegisterPage());
    }
}
