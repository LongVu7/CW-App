using CW_Tracker.Models;
using CW_Tracker.Services;
using System.ComponentModel.DataAnnotations;

namespace CW_Tracker;

public partial class AddExpensePage : ContentPage
{
    private Project _currentProject;
    private Expense _expenseToEdit; 
    private LocalDatabaseService _localDb;

    // Notice we added the Expense parameter here!
    public AddExpensePage(Project project, Expense expense)
    {
        InitializeComponent();

        _currentProject = project;
        _expenseToEdit = expense;
        _localDb = new LocalDatabaseService();

        if (_expenseToEdit == null)
        {
            Title = "Add Expense";
            lblProjectName.Text = $"Attach expense to: {project.Name} project";
        }
        else
        {
            Title = "Edit Expense";
            lblProjectName.Text = $"Modify Expense for: {project.Name} project";
            PreFillForm(); 
        }
    }

    private void PreFillForm()
    {
        entExpenseCode.Text = _expenseToEdit.ExpenseCode;
        entAmount.Text = _expenseToEdit.Amount.ToString();
        pckCurrency.SelectedItem = _expenseToEdit.Currency;
        pckType.SelectedItem = _expenseToEdit.Type;
        pckPaymentMethod.SelectedItem = _expenseToEdit.PaymentMethod;
        entClaimant.Text = _expenseToEdit.Claimant;
        pckStatus.SelectedItem = _expenseToEdit.PaymentStatus;
        entLocation.Text = _expenseToEdit.Location;
        edtDescription.Text = _expenseToEdit.Description;

        // Parse the date safely
        if (DateTime.TryParseExact(_expenseToEdit.Date, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
        {
            datePickerExpense.Date = parsedDate;
        }
    }

    private async void OnSaveExpenseClicked(object sender, EventArgs e)
    {
        double.TryParse(entAmount.Text, out double parsedAmount);
        var expenseToSave = _expenseToEdit ?? new Expense();
        expenseToSave.ProjectId = _currentProject.Id.ToString();
        expenseToSave.ExpenseCode = entExpenseCode.Text?.Trim(); // Let it be null so [Required] catches it
        expenseToSave.Amount = parsedAmount;
        expenseToSave.Currency = pckCurrency.SelectedItem?.ToString();
        expenseToSave.Date = $"{datePickerExpense.Date:dd/MM/yyyy}";
        expenseToSave.Type = pckType.SelectedItem?.ToString();
        expenseToSave.PaymentMethod = pckPaymentMethod.SelectedItem?.ToString();
        expenseToSave.Claimant = entClaimant.Text?.Trim();
        expenseToSave.PaymentStatus = pckStatus.SelectedItem?.ToString();
        expenseToSave.Location = entLocation.Text?.Trim() ?? "";
        expenseToSave.Description = edtDescription.Text?.Trim() ?? "";

        // --- 3. EVALUATE THE DATA ANNOTATIONS ---

        // Create a list to hold any errors the Validator finds
        var validationResults = new List<ValidationResult>();

        // Create a context for the object we want to check
        var validationContext = new ValidationContext(expenseToSave);

        // Ask the Validator to read the [Required] tags and check the data
        bool isValid = Validator.TryValidateObject(expenseToSave, validationContext, validationResults, true);

        if (!isValid)
        {
            // Grab the very first error message from the list and show it to the user
            string firstError = validationResults[0].ErrorMessage;
            await DisplayAlertAsync("Required Field", firstError, "OK");
            return; 
        }

        await _localDb.SaveExpenseAsync(expenseToSave);

        await DisplayAlertAsync("Success", "Expense saved successfully!", "OK");
        await Navigation.PopAsync();
    }
}