using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using System.ComponentModel.DataAnnotations;

namespace CW_Tracker.Models
{
    public class Expense
    {
        [PrimaryKey]
        public string Id { get; set; }
        [Indexed]
        public string ProjectId { get; set; }

        [Required(ErrorMessage = "Expense Code is required.")]
        public string ExpenseCode { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        public string Date { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "Currency is required.")]
        public string Currency { get; set; }

        [Required(ErrorMessage = "Type is required.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Payment Method is required.")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Claimant name is required.")]
        public string Claimant { get; set; }

        [Required(ErrorMessage = "Payment Status is required.")]
        public string PaymentStatus { get; set; }

        // Optional fields (No tags needed)
        public string? Description { get; set; }
        public string? Location { get; set; }

        public Expense()
        {
            Id = Guid.NewGuid().ToString();
        }

    }
}
