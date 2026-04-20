using CW_Tracker.Models;
using CW_Tracker.Services;

namespace CW_Tracker;

public partial class ExpenseListPage : ContentPage
{
    private Project _currentProject;
    private LocalDatabaseService _localDb;

    public ExpenseListPage(Project project)
    {
        InitializeComponent();
        _currentProject = project;
        _localDb = new LocalDatabaseService();
        Title = $"{project.Name} Expenses"; 
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadExpenses();
    }

    private async Task LoadExpenses()
    {
        var expenses = await _localDb.GetExpensesForProjectAsync(_currentProject.Id.ToString());
        ExpensesCollection.ItemsSource = expenses;
    }

    private async void OnAddNewExpenseClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddExpensePage(_currentProject, null));
    }

    private async void OnEditExpenseClicked(object sender, EventArgs e)
    {
        // Extract the specific expense from the button that was clicked
        var button = (Button)sender;
        var expenseToEdit = (Expense)button.CommandParameter;

        await Navigation.PushAsync(new AddExpensePage(_currentProject, expenseToEdit));
    }

    private async void OnDeleteExpenseClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var expenseToDelete = (Expense)button.CommandParameter;

        bool confirm = await DisplayAlertAsync("Confirm", "Delete this expense?", "Yes", "No");
        if (confirm)
        {
            await _localDb.DeleteExpenseAsync(expenseToDelete);
            await LoadExpenses(); // Refresh the list
        }
    }
}