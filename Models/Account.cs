using SwiftPay_Terminal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace SwiftPay_Terminal.Models
{
    /// <summary>
    /// Represents a bank account. This ADT manages the balance and a history of transactions.
    /// </summary>
    public class Account
    {
        // PROPERTIES
        public Guid OwnerCustomerId { get; }
        public decimal Balance { get; private set; }
        public List<Transaction> Transactions { get; }

        /// <summary>
        /// This constructor is used by the JSON deserializer to reconstruct the account object from the saved file.
        /// </summary>
        [JsonConstructor]
        public Account(Guid ownerCustomerId, decimal balance, List<Transaction> transactions)
        {
            OwnerCustomerId = ownerCustomerId;
            Balance = balance;
            Transactions = transactions;
        }

        /// <summary>
        /// This constructor is used when creating a brand new account for a new customer.
        /// </summary>
        /// <param name="ownerCustomerId">The ID of the customer who owns this account.</param>
        public Account(Guid ownerCustomerId)
        {
            OwnerCustomerId = ownerCustomerId;
            Balance = 0.0m; // Accounts start with a zero balance
            Transactions = new List<Transaction>();
        }

        // MUTATORS (Methods that change the account's state)

        /// <summary>
        /// Deposits a specified amount into the account.
        /// </summary>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");
            }

            Balance += amount;
            var newTransaction = new Transaction(amount, "Deposit");
            Transactions.Add(newTransaction);
        }

        /// <summary>
        /// Withdraws a specified amount from the account.
        /// </summary>
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive.");
            }
            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds for this withdrawal.");
            }

            Balance -= amount;
            var newTransaction = new Transaction(-amount, "Withdrawal");
            Transactions.Add(newTransaction);
        }
    }
}
