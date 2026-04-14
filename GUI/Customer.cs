using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    /// <summary>
    /// Represents a customer in the banking system.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Gets or sets the unique customer number.
        /// </summary>
        public int CustomerNumber { get; set; }

        /// <summary>
        /// Gets or sets the customer display name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets contact details for the customer.
        /// </summary>
        public string ContactDetails { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this customer is a bank staff member.
        /// </summary>
        public bool IsStaff { get; set; }

        /// <summary>
        /// Gets or sets all accounts owned by this customer.
        /// </summary>
        public List<Account> Accounts { get; set; }

        /// <summary>
        /// Initializes a new empty instance for serialization.
        /// </summary>
        public Customer()
        {
            Accounts = new List<Account>();
        }

        /// <summary>
        /// Initializes a new customer with identifying data.
        /// </summary>
        /// <param name="customerNumber">The customer number.</param>
        /// <param name="name">The customer name.</param>
        /// <param name="contactDetails">The customer contact details.</param>
        /// <param name="isStaff">Whether the customer is a staff member.</param>
        public Customer(int customerNumber, string name, string contactDetails, bool isStaff)
        {
            CustomerNumber = customerNumber;
            Name = name;
            ContactDetails = contactDetails;
            IsStaff = isStaff;
            Accounts = new List<Account>();
        }
    }
}
