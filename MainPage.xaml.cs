using CetTodoApp.Data;
using Microsoft.Maui.Controls;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    private bool isTitleValid = false;
    private bool isDueDateValid = true;
    private readonly DatabaseService _databaseService;

    public MainPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        DueDate.Date = DateTime.Now;
        UpdateAddButtonState();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await InitializeData();
    }

    private async Task InitializeData()
    {
        var items = await _databaseService.GetItemsAsync();
        if (items.Count == 0)
        {
            await _databaseService.SaveItemAsync(new TodoItem
            {
                Title = "Test1",
                DueDate = DateTime.Now.AddDays(-1)
            });
            await _databaseService.SaveItemAsync(new TodoItem
            {
                Title = "Test2",
                DueDate = DateTime.Now.AddDays(1)
            });
            await _databaseService.SaveItemAsync(new TodoItem
            {
                Title = "Test3",
                DueDate = DateTime.Now
            });
        }
        await RefreshListView();
    }

    private void Title_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        ValidateTitle();
    }

    private void DueDate_OnDateSelected(object sender, DateChangedEventArgs e)
    {
        ValidateDueDate();
    }

    private void ValidateTitle()
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            TitleError.IsVisible = true;
            isTitleValid = false;
        }
        else
        {
            TitleError.IsVisible = false;
            isTitleValid = true;
        }
        UpdateAddButtonState();
    }

    private void ValidateDueDate()
    {
        if (DueDate.Date < DateTime.Now.Date)
        {
            DueDateError.IsVisible = true;
            isDueDateValid = false;
        }
        else
        {
            DueDateError.IsVisible = false;
            isDueDateValid = true;
        }
        UpdateAddButtonState();
    }

    private void UpdateAddButtonState()
    {
        AddButton.IsEnabled = isTitleValid && isDueDateValid;
        AddButton.Opacity = AddButton.IsEnabled ? 1.0 : 0.5;
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        ValidateTitle();
        ValidateDueDate();

        if (!isTitleValid || !isDueDateValid)
        {
            return;
        }

        var newItem = new TodoItem
        {
            Title = TitleEntry.Text ?? string.Empty,
            DueDate = DueDate.Date
        };

        await _databaseService.SaveItemAsync(newItem);

        TitleEntry.Text = string.Empty;
        DueDate.Date = DateTime.Now;
        isTitleValid = false;
        isDueDateValid = true;
        UpdateAddButtonState();
        await RefreshListView();
    }

    private async Task RefreshListView()
    {
        var items = await _databaseService.GetActiveItemsAsync();
        TasksListView.ItemsSource = items;
    }

    private async void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        var item = e.SelectedItem as TodoItem;
        if (item != null)
        {
            await _databaseService.UpdateCompletionStatusAsync(item);
            TasksListView.SelectedItem = null;
            await RefreshListView();
        }
    }
}