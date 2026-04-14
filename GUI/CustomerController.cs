using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace GUI
{
    /// <summary>
    /// Coordinates customer and account operations for the GUI forms.
    /// </summary>
    public class CustomerController
    {
        private const string DataFileName = "bank-data.xml";
        private readonly string dataFilePath;

        // Internal list to store our customer data
        private List<Customer> customerList = new List<Customer>();

        /// <summary>
        /// Initializes the controller and loads persisted data.
        /// </summary>
        public CustomerController()
        {
            dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DataFileName);
            LoadData();
        }

        /// <summary>
        /// Returns all customers.
        /// </summary>
        /// <returns>A list of customers.</returns>
        public List<Customer> GetAll()
        {
            return customerList;
        }

        /// <summary>
        /// Adds a new customer and creates default accounts.
        /// </summary>
        /// <param name="id">Customer ID.</param>
        /// <param name="name">Customer name.</param>
        /// <param name="contact">Contact details.</param>
        /// <param name="isStaff">Whether customer is staff.</param>
        public void AddNewCustomer(int id, string name, string contact, bool isStaff)
        {
            if (FindById(id) != null)
            {
                throw new InvalidOperationException("A customer with this ID already exists.");
            }

            Customer newCust = new Customer(id, name, contact, isStaff);
            CreateDefaultAccountsForCustomer(newCust);
            customerList.Add(newCust);
        }

        /// <summary>
        /// Updates basic customer details.
        /// </summary>
        public void UpdateCustomer(int id, string name, string contact, bool isStaff)
        {
            foreach (Customer c in customerList)
            {
                if (c.CustomerNumber == id)
                {
                    c.Name = name;
                    c.ContactDetails = contact;
                    c.IsStaff = isStaff;
                    break;
                }
            }
        }

        /// <summary>
        /// Removes a customer by ID.
        /// </summary>
        public void RemoveCustomer(int id)
        {
            for (int i = 0; i < customerList.Count; i++)
            {
                if (customerList[i].CustomerNumber == id)
                {
                    customerList.RemoveAt(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Finds a customer by ID.
        /// </summary>
        /// <returns>The matching customer or null.</returns>
        public Customer FindById(int id)
        {
            foreach (Customer c in customerList)
            {
                if (c.CustomerNumber == id)
                {
                    return c;
                }
            }
            return null;
        }

        /// <summary>
        /// Finds a specific account owned by a customer.
        /// </summary>
        /// <returns>The matching account or null.</returns>
        public Account FindAccountById(int customerId, int accountId)
        {
            Customer customer = FindById(customerId);
            if (customer == null || customer.Accounts == null)
            {
                return null;
            }

            return customer.Accounts.FirstOrDefault(a => a.ID == accountId);
        }

        /// <summary>
        /// Adds an account of the specified type to a customer.
        /// </summary>
        /// <returns>The created account.</returns>
        public Account AddAccountToCustomer(int customerId, string accountType, double initialBalance)
        {
            Customer customer = FindById(customerId);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer not found.");
            }

            if (initialBalance < 0)
            {
                throw new InvalidOperationException("Initial balance cannot be negative.");
            }

            Account account;
            int nextAccountId = GetNextAccountId();
            switch (accountType)
            {
                case "Everyday":
                    account = new EverydayAccount(nextAccountId, initialBalance);
                    break;
                case "Investment":
                    account = new InvestmentAccount(nextAccountId, initialBalance, 0.05, 20);
                    break;
                case "Omni":
                    account = new OmniAccount(nextAccountId, initialBalance, 0.04, 200, 10);
                    break;
                default:
                    throw new InvalidOperationException("Unsupported account type.");
            }

            if (customer.Accounts == null)
            {
                customer.Accounts = new List<Account>();
            }

            customer.Accounts.Add(account);
            return account;
        }

        /// <summary>
        /// Transfers funds between two accounts owned by the same customer.
        /// </summary>
        /// <returns>A transfer status message.</returns>
        public string TransferBetweenAccounts(int customerId, int fromAccountId, int toAccountId, double amount)
        {
            if (amount <= 0)
            {
                return "Transfer failed: Amount must be greater than zero.";
            }

            if (fromAccountId == toAccountId)
            {
                return "Transfer failed: Source and destination accounts must be different.";
            }

            Customer customer = FindById(customerId);
            if (customer == null)
            {
                return "Transfer failed: Customer not found.";
            }

            Account fromAccount = FindAccountById(customerId, fromAccountId);
            Account toAccount = FindAccountById(customerId, toAccountId);

            if (fromAccount == null || toAccount == null)
            {
                return "Transfer failed: One or both accounts were not found.";
            }

            string withdrawalResult = fromAccount.Withdraw(amount, customer);
            if (!withdrawalResult.Contains("Transaction Status: Success"))
            {
                return "Transfer failed. " + withdrawalResult;
            }

            toAccount.Deposit(amount);
            return $"Transfer successful; From {fromAccount.GetType().Name} {fromAccount.ID} to {toAccount.GetType().Name} {toAccount.ID}; Amount: ${amount:F2};";
        }

        /// <summary>
        /// Saves all customer and account data to the XML data file.
        /// </summary>
        public void SaveData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
            using (FileStream stream = new FileStream(dataFilePath, FileMode.Create))
            {
                serializer.Serialize(stream, customerList);
            }
        }

        private void LoadData()
        {
            if (!File.Exists(dataFilePath))
            {
                SeedDefaultData();
                return;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
                using (FileStream stream = new FileStream(dataFilePath, FileMode.Open))
                {
                    customerList = (List<Customer>)serializer.Deserialize(stream);
                }

                if (customerList == null || customerList.Count == 0)
                {
                    SeedDefaultData();
                    return;
                }

                foreach (Customer customer in customerList)
                {
                    if (customer.Accounts == null)
                    {
                        customer.Accounts = new List<Account>();
                    }

                    if (customer.Accounts.Count == 0)
                    {
                        CreateDefaultAccountsForCustomer(customer);
                    }
                }
            }
            catch
            {
                SeedDefaultData();
            }
        }

        private void SeedDefaultData()
        {
            customerList = new List<Customer>();
            Customer defaultCustomer = new Customer(1, "Talwinder Singh", "+64 123 4786", false);
            CreateDefaultAccountsForCustomer(defaultCustomer);
            customerList.Add(defaultCustomer);
        }

        private void CreateDefaultAccountsForCustomer(Customer customer)
        {
            if (customer.Accounts == null)
            {
                customer.Accounts = new List<Account>();
            }

            if (customer.Accounts.Count > 0)
            {
                return;
            }

            customer.Accounts.Add(new EverydayAccount(GetNextAccountId(), 500));
            customer.Accounts.Add(new InvestmentAccount(GetNextAccountId(), 1000, 0.05, 20));
            customer.Accounts.Add(new OmniAccount(GetNextAccountId(), 2000, 0.04, 200, 10));
        }

        private int GetNextAccountId()
        {
            List<int> accountIds = customerList
                .Where(c => c.Accounts != null)
                .SelectMany(c => c.Accounts)
                .Select(a => a.ID)
                .ToList();

            return accountIds.Count == 0 ? 101 : accountIds.Max() + 1;
        }
    }
}
