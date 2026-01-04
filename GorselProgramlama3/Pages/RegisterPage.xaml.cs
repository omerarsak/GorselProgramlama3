using GorselProgramlama3.Services;

namespace GorselProgramlama3.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly FirebaseAuthService _auth = new();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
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

            if (pass.Length < 6)
            {
                await DisplayAlert("Uyarı", "Şifre en az 6 karakter olmalı.", "Tamam");
                return;
            }

            var result = await _auth.RegisterAsync(email, pass);

            // İstersen otomatik login gibi session doldur:
            Session.Uid = result.Uid;
            Session.IdToken = result.IdToken;
            Session.Email = result.Email;

            await DisplayAlert("Başarılı", "Kayıt oluşturuldu. Giriş yapabilirsiniz.", "Tamam");
            await Navigation.PushAsync(new LoginPage());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Kayıt Başarısız", ex.Message, "Tamam");
        }
    }
}
