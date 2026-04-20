using CW_Tracker.Models;
using CW_Tracker.Services;
using System.Collections.ObjectModel;
namespace CW_Tracker
{
    public partial class MainPage : ContentPage
    {
        private FirebaseService _firebaseService;
        private LocalDatabaseService _localDb;

        private List<Project> _allProjects = new List<Project>();

        public MainPage()
        {
            InitializeComponent();
            _firebaseService = new FirebaseService();
            _localDb = new LocalDatabaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            try
            {
                //Fetch the projects from Firebase
                _allProjects = await _firebaseService.GetAllProjectsAsync();

                //Display Projects in the CollectionView
                ProjectsCollection.ItemsSource = new ObservableCollection<Project>(_allProjects);
            }
            catch (Exception ex)
            {
                //Validate if the error is related to connectivity issues
                await DisplayAlertAsync("Connection Error", "Could not load projects. Please check your internet connection.", "OK");
                Console.WriteLine($"Firebase Error: {ex.Message}");
            }
            finally
            {
                //Hide loading process prompting
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }



        private async void OnProjectSelected(object sender, SelectionChangedEventArgs e)
        {
            //Get the project the user just tapped
            if (e.CurrentSelection.FirstOrDefault() is Project selectedProject)
            {
                //Navigate to the Add Expense page, passing that specific project along
                await Navigation.PushAsync(new ExpenseListPage(selectedProject));

                //Un-highlight the card so it doesn't stay gray when they come back
                ((CollectionView)sender).SelectedItem = null;
            }
        }

        private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            // Get the text the user typed and convert it to lowercase for easy matching
            var keyword = e.NewTextValue?.ToLower() ?? "";

            // If the search bar is empty, show all projects
            if (string.IsNullOrWhiteSpace(keyword))
            {
                ProjectsCollection.ItemsSource = new ObservableCollection<Project>(_allProjects);
            }
            else
            {
                // Filter the master list checking if the Name, StartDate, or EndDate contains the keyword
                var filteredList = _allProjects.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(keyword)) ||
                    (p.StartDate != null && p.StartDate.ToLower().Contains(keyword)) ||
                    (p.EndDate != null && p.EndDate.ToLower().Contains(keyword))
                ).ToList();

                // Update the UI with the filtered list
                ProjectsCollection.ItemsSource = new ObservableCollection<Project>(filteredList);
            }
        }


        private async void OnSyncExpensesClicked(object sender, EventArgs e)
        {
            try
            {
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;

                //Retrieve expenses from SQLite
                var allLocalExpenses = await _localDb.GetAllExpensesAsync();

                if (allLocalExpenses == null || !allLocalExpenses.Any())
                {
                    await DisplayAlertAsync("Sync", "There are no local expenses to sync.", "OK");
                    return;
                }

                //Upload them to Firebase
                await _firebaseService.UploadExpensesToCloudAsync(allLocalExpenses);

                //Confirm success
                await DisplayAlertAsync("Success", $"Uploading progress {allLocalExpenses.Count} expenses to the cloud has been succeeded!", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Sync Error", $"Failed to sync: {ex.Message}", "OK");
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }



    }
}
