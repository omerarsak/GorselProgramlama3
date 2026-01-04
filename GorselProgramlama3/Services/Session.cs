namespace GorselProgramlama3.Services;

public static class Session
{
    public static string? Uid { get; set; }
    public static string? IdToken { get; set; }
    public static string? Email { get; set; }

    public static string FullName { get; set; } = "Ömer Faruk Arşak";
    public static string StudentNo { get; set; } = "23640310035";
    public static string Department { get; set; } = "Bilgisayar Mühendisliği";

    public static string CurrentUid => string.IsNullOrWhiteSpace(Uid) ? "anonymous" : Uid!;

    // Metot olarak çağıran eski kodlar için:
    public static string RequireUid()
        => string.IsNullOrWhiteSpace(Uid) ? "anonymous" : Uid!;
}
