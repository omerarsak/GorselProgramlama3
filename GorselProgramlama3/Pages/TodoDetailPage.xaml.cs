using GorselProgramlama3.Models;
using GorselProgramlama3.Services;

namespace GorselProgramlama3.Pages;

public partial class TodoDetailPage : ContentPage
{
    private readonly TodoFirebaseService _db;
    private readonly TodoTask _task;

    public TodoDetailPage(TodoTask? task, TodoFirebaseService db)
    {
        InitializeComponent();

        _db = db;
        _task = task ?? new TodoTask();

        // Null-safe doldurma (DateTime?/TimeSpan? hatalarını engeller)
        TitleEntry.Text = _task.Title ?? "";
        DetailEditor.Text = _task.Detail ?? "";

        DatePicker.Date = _task.Date ?? DateTime.Today;
        TimePicker.Time = _task.Time ?? new TimeSpan(12, 0, 0);

        DoneSwitch.IsToggled = _task.IsDone;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var title = TitleEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlert("Uyarı", "Başlık zorunlu.", "Tamam");
            return;
        }

        _task.Title = title;
        _task.Detail = DetailEditor.Text?.Trim() ?? "";
        _task.Date = DatePicker.Date;      // DateTime? property’ye atanabilir
        _task.Time = TimePicker.Time;      // TimeSpan? property’ye atanabilir
        _task.IsDone = DoneSwitch.IsToggled;

        await _db.UpsertAsync(_task);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
