using System.Net.Http.Json;
using System.Text.Json;

namespace GorselProgramlama3.Services;

public class FirebaseAuthService
{
    private readonly HttpClient _http;

    public FirebaseAuthService(HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient();
    }

    public async Task<AuthResult> RegisterAsync(string email, string password)
    {
        var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={AppConstants.FirebaseApiKey}";
        return await SendAuthRequestAsync(url, email, password);
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={AppConstants.FirebaseApiKey}";
        return await SendAuthRequestAsync(url, email, password);
    }

    private async Task<AuthResult> SendAuthRequestAsync(string url, string email, string password)
    {
        var payload = new
        {
            email,
            password,
            returnSecureToken = true
        };

        using var resp = await _http.PostAsJsonAsync(url, payload);

        var json = await resp.Content.ReadAsStringAsync();

        if (resp.IsSuccessStatusCode)
        {
            // Başarılı response
            var ok = JsonSerializer.Deserialize<FirebaseAuthSuccess>(json, JsonOptions())
                     ?? throw new Exception("Beklenmeyen auth yanıtı.");

            return new AuthResult
            {
                Uid = ok.localId ?? "",
                IdToken = ok.idToken ?? "",
                RefreshToken = ok.refreshToken ?? "",
                Email = ok.email ?? ""
            };
        }
        else
        {
            // Hatalı response
            var err = JsonSerializer.Deserialize<FirebaseAuthErrorWrapper>(json, JsonOptions());
            var message = err?.error?.message ?? "Giriş/Kayıt başarısız.";

            // Firebase hata mesajlarını daha kullanıcı dostu yapalım
            message = message switch
            {
                "EMAIL_EXISTS" => "Bu e-posta zaten kayıtlı.",
                "OPERATION_NOT_ALLOWED" => "Email/Password girişi Firebase'de kapalı.",
                "TOO_MANY_ATTEMPTS_TRY_LATER" => "Çok fazla deneme yapıldı. Daha sonra tekrar deneyin.",
                "EMAIL_NOT_FOUND" => "E-posta bulunamadı.",
                "INVALID_PASSWORD" => "Şifre hatalı.",
                "USER_DISABLED" => "Kullanıcı devre dışı bırakılmış.",
                "INVALID_EMAIL" => "E-posta formatı geçersiz.",
                _ => message
            };

            throw new Exception(message);
        }
    }

    private static JsonSerializerOptions JsonOptions()
        => new()
        {
            PropertyNameCaseInsensitive = true
        };

    // --------- DTO'lar ---------
    private sealed class FirebaseAuthSuccess
    {
        public string? idToken { get; set; }
        public string? email { get; set; }
        public string? refreshToken { get; set; }
        public string? expiresIn { get; set; }
        public string? localId { get; set; }
    }

    private sealed class FirebaseAuthErrorWrapper
    {
        public FirebaseAuthError? error { get; set; }
    }

    private sealed class FirebaseAuthError
    {
        public int code { get; set; }
        public string? message { get; set; }
        public List<FirebaseAuthErrorItem>? errors { get; set; }
    }

    private sealed class FirebaseAuthErrorItem
    {
        public string? message { get; set; }
        public string? domain { get; set; }
        public string? reason { get; set; }
    }
}

// Uygulamada kullanacağımız sade sonuç modeli:
public class AuthResult
{
    public string Uid { get; set; } = "";
    public string IdToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public string Email { get; set; } = "";
}
