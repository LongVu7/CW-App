using CW_Tracker.Models;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CW_Tracker.Services
{
    public class FirebaseService
    {
        private readonly string FirebaseClientUrl = "https://cw-sync-firebase-default-rtdb.asia-southeast1.firebasedatabase.app/";
        private readonly FirebaseClient firebase;


        public FirebaseService()
        {
            firebase = new FirebaseClient(FirebaseClientUrl);
        }


        public async Task<List<Project>> GetAllProjectsAsync()
        {
            var projectsList = new List<Project>();

            try
            {
                //Fetch all projects from Firebase
                var firebaseObjects = await firebase
                    .Child("CW-Sync-Firebase")
                    .Child("projects")
                    .OnceAsync<Project>();

                //Loop for each fetched object and add it to the projectsList
                foreach (var item in firebaseObjects)
                {
                    var project = item.Object;

                    // Assign UUID from Firebase as the project ID
                    project.Id = item.Key;

                    projectsList.Add(project);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FETCH ERROR: {ex.Message}");
            }

            return projectsList;
        }

        // Upload local expenses to Firebase
        public async Task UploadExpensesToCloudAsync(List<Expense> localExpenses)
        {
            foreach (var expense in localExpenses)
            {
                await firebase.Child("CW-Sync-Firebase")
                              .Child("expenses")
                              .Child(expense.Id)
                              .PutAsync(expense);
            }

            long lastUploadDate = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            await firebase.Child("CW-Sync-Firebase")
                          .Child("expense_last_uploaded")
                          .PutAsync(lastUploadDate);
        }


    }
}