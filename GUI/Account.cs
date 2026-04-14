using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    [System.Xml.Serialization.XmlInclude(typeof(EverydayAccount))]
    [System.Xml.Serialization.XmlInclude(typeof(InvestmentAccount))]
    [System.Xml.Serialization.XmlInclude(typeof(OmniAccount))]
    /// <summary>
    /// Represents the base account model used by all account types.
    /// </summary>
    public abstract class Account
    {
        /// <summary>
        /// Gets or sets the unique account identifier.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the current account balance.
        /// </summary>
        public double Balance { get; set; }

        /// <summary>
        /// Gets or sets the interest rate for the account.
        /// </summary>
        public double InterestRate { get; set; }

        /// <summary>
        /// Gets or sets the overdraft limit for the account.
        /// </summary>
        public double OverdraftLimit { get; set; }

        /// <summary>
        /// Gets or sets the fee applied when a withdrawal fails.
        /// </summary>
        public double FeeForFailedWithdrawal { get; set; }

        /// <summary>
        /// Initializes a new empty instance for serialization.
        /// </summary>
        public Account() { }

        /// <summary>
        /// Initializes a new account with an identifier and initial balance.
        /// </summary>
        /// <param name="id">The account identifier.</param>
        /// <param name="balance">The initial balance.</param>
        public Account(int id, double balance)
        {
            ID = id;
            Balance = balance;
        }

        /// <summary>
        /// Deposits a positive amount into the account.
        /// </summary>
        /// <param name="amount">The amount to deposit.</param>
        public virtual void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
        }

        /// <summary>
        /// Attempts to withdraw money from the account for the given customer.
        /// </summary>
        /// <param name="amount">The amount to withdraw.</param>
        /// <param name="customer">The customer performing the transaction.</param>
        /// <returns>A formatted transaction result string.</returns>
        public abstract string Withdraw(double amount, Customer customer);

        /// <summary>
        /// Calculates and applies interest according to account-specific rules.
        /// </summary>
        /// <returns>A formatted interest result string.</returns>
        public abstract string CalculateInterest();

        public override string ToString()
        {
            return $"{this.GetType().Name} {ID}; Balance: ${Balance}";
        }
    }
}
