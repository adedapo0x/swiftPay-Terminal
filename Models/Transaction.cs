using System;

namespace SwiftPay_Terminal.Models
{
    /// <summary>
    /// Represents a single financial transaction. This is a simple data-carrying ADT.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Gets the amount of the transaction. Can be positive (deposit) or negative (withdrawal).
        /// </summary>
        public decimal Amount { get; }

        /// <summary>
        /// Gets a description or type for the transaction.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Gets the date and time the transaction occurred.
        /// </summary>
        public DateTime Timestamp { get; }

        /// <summary>
        /// Creates a new instance of the Transaction class. This is the CREATOR.
        /// </summary>
        /// <param name="amount">The transaction amount.</param>
        /// <param name="description">A description of the transaction.</param>
        public Transaction(decimal amount, string description)
        {
            Amount = amount;
            Description = description;
            Timestamp = DateTime.UtcNow;
        }
    }
}
