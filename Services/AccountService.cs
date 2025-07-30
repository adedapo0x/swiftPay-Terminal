using System;
using System.Linq;
using SwiftPay_Terminal.Models;

namespace SwiftPay_Terminal.Services
{
    /// <summary>
    /// Provides services for account operations like deposits, withdrawals, and viewing history.
    /// </summary>
    public class AccountService
    {
        // The service now only needs a reference to the customer object it's operating on.
        // It no longer handles data persistence directly.
        private readonly Customer _loggedInCustomer;

        /// <summary>
        /// Initializes the account service for a specific logged-in customer.
        /// </summary>
        /// <param name="loggedInCustomer">The customer who is currently logged in.</param>
        public AccountService(Customer loggedInCustomer)
        {
            _loggedInCustomer = loggedInCustomer;
        }

        /// <summary>
        /// Deposits money into the logged-in customer's account.
        /// </summary>
        /// <param name="amount">The amount to deposit.</param>
        public void Deposit(decimal amount)
        {
            try
            {
                // This operation now only modifies the object in memory.
                // Saving the changes to the file is handled by the main program loop.
                _loggedInCustomer.Account.Deposit(amount);
                Console.WriteLine($"Successfully deposited {amount:C}. New balance: {_loggedInCustomer.Account.Balance:C}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Withdraws money from the logged-in customer's account.
        /// </summary>
        /// <param name="amount">The amount to withdraw.</param>
        public void Withdraw(decimal amount)
        {
            try
            {
                // This operation also only modifies the object in memory.
                _loggedInCustomer.Account.Withdraw(amount);
                Console.WriteLine($"Successfully withdrew {amount:C}. New balance: {_loggedInCustomer.Account.Balance:C}");
            }
            catch (Exception ex) when (ex is ArgumentOutOfRangeException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays the current balance for the logged-in customer.
        /// </summary>
        public void ViewBalance()
        {
            Console.WriteLine($"Your current balance is: {_loggedInCustomer.Account.Balance:C}");
        }

        /// <summary>
        /// Displays the transaction history for the logged-in customer.
        /// </summary>
        public void ViewTransactionHistory()
        {
            Console.WriteLine("\n--- Transaction History ---");
            var transactions = _loggedInCustomer.Account.Transactions;

            if (!transactions.Any())
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            foreach (var tx in transactions.OrderByDescending(t => t.Timestamp))
            {
                string transactionType = tx.Amount > 0 ? "Deposit" : "Withdrawal";
                Console.WriteLine($"{tx.Timestamp:g} | {transactionType,-12} | {tx.Amount,10:C}");
            }
            Console.WriteLine("---------------------------\n");
        }
    }
}
