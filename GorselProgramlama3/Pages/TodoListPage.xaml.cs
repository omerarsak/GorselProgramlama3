using GorselProgramlama3.Models;
using GorselProgramlama3.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GorselProgramlama3.Pages;

public partial class TodoListPage : ContentPage
{
    private readonly TodoFirebaseService _db = new();
    private readonly ObservableCollection<TodoTask> _items = new();

    public TodoListPage()
    {
        InitializeComponent();
        TodoListView.ItemsSource = _items;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
        => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true;

            _items.Clear();
            var all = await _db.GetAllAsync();     // kullanıcıya göre filtreyi birazdan ekleyeceğiz
            foreach (var t in all)
                _items.Add(t);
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

    private async void OnAddClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new TodoDetailPage(null, _db));

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not TodoTask task) return;
        await Navigation.PushAsync(new TodoDetailPage(task, _db));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not TodoTask task) return;

        var ok = await DisplayAlert("Silinsin mi?", task.Title, "Evet", "Hayır");
        if (!ok) return;

        await _db.DeleteAsync(task.Id);
        _items.Remove(task);
    }

    // LISTEYE TIKLAYINCA DETAY
    private async void OnTodoSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not TodoTask task) return;

        // highlight kalmasın
        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new TodoDetailPage(task, _db));
    }
}
