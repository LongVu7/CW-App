using CW_Tracker.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CW_Tracker.Services
{
    public class LocalDatabaseService
    {
        private SQLiteAsyncConnection _db;

        private async Task Init()
        {
            if (_db != null) return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "MauiDB.db3");
            _db = new SQLiteAsyncConnection(databasePath);

            await _db.CreateTableAsync<Expense>();
        }


        public async Task<List<Expense>> GetExpensesForProjectAsync(string projectId)
        {
            await Init();
            //return await _db.Table<Expense>().Where(e => e.ProjectId == projectId).ToListAsync();
            return await _db.QueryAsync<Expense>("SELECT * FROM Expense WHERE ProjectId = ?", projectId);
        }

        public async Task<List<Expense>> GetAllExpensesAsync()
        {
            await Init();
            //return await _db.Table<Expense>().ToListAsync();
            return await _db.QueryAsync<Expense>("SELECT * FROM Expense");
        }

        public async Task<int> SaveExpenseAsync(Expense expense)
        {
            await Init();
            string query = @"
                INSERT OR REPLACE INTO Expense (
                    Id, ProjectId, ExpenseCode, Date, Amount, 
                    Currency, Type, PaymentMethod, Claimant, 
                    PaymentStatus, Description, Location
                ) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
            return await _db.ExecuteAsync(query,
                expense.Id,
                expense.ProjectId,
                expense.ExpenseCode,
                expense.Date,
                expense.Amount,
                expense.Currency,
                expense.Type,
                expense.PaymentMethod,
                expense.Claimant,
                expense.PaymentStatus,
                expense.Description,
                expense.Location
            );
        }
            //var existingExpense = await _db.Table<Expense>().Where(e => e.Id == expense.Id).FirstOrDefaultAsync();
            //if (existingExpense != null)
            //{
            //    //editing existing expense
            //    return await _db.UpdateAsync(expense);
            //}
            //else
            //{
            //    //adding new expense
            //    return await _db.InsertAsync(expense);
            //}

        public async Task<int> DeleteExpenseAsync(Expense expense)
        {
            await Init();
            //return await _db.DeleteAsync(expense);
            return await _db.ExecuteAsync("DELETE FROM Expense WHERE Id = ?", expense.Id);
        }
    }
}