using System;
using System.Windows.Forms;

namespace GUI
{
    public class BankForm : Form
    {
        private readonly CustomerController controller;
        private readonly Customer customer;

        private Label labelTitle;
        private Label labelSubtitle;
        private Label labelCustomer;
        private ListBox listBoxAccounts;
        private Button buttonAddAccount;
        private Button buttonDeposit;
        private Button buttonWithdraw;
        private Button buttonTransfer;
        private ComboBox comboBoxTarget;
        private ComboBox comboBoxNewType;
        private TextBox textBoxAmount;
        private Button buttonSave;
        private Button buttonCancel;
        private GroupBox groupBoxAmountActions;

        public BankForm(CustomerController controller, Customer customer)
        {
            this.controller = controller;
            this.customer = customer;

            InitializeUi();
            RefreshAccounts();
        }

        private void InitializeUi()
        {
            BackColor = System.Drawing.Color.LemonChiffon;
            Width = 800;
            Height = 450;
            Text = "BankForm";

            labelTitle = new Label
            {
                Text = "MyBank",
                ForeColor = System.Drawing.Color.Peru,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 20F),
                Left = 20,
                Top = 20,
                AutoSize = true
            };

            labelCustomer = new Label
            {
                Left = 20,
                Top = 70,
                AutoSize = true
            };

            labelSubtitle = new Label
            {
                Text = "Manage Accounts",
                ForeColor = System.Drawing.Color.Peru,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 20F),
                Left = 235,
                Top = 20,
                AutoSize = true
            };

            listBoxAccounts = new ListBox
            {
                Left = 20,
                Top = 100,
                Width = 280,
                Height = 180
            };

            buttonAddAccount = new Button
            {
                Text = "Add New Account",
                Left = 330,
                Top = 100,
                Width = 150
            };
            buttonAddAccount.Click += buttonAddAccount_Click;

            comboBoxNewType = new ComboBox
            {
                Left = 490,
                Top = 100,
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxNewType.Items.AddRange(new object[] { "Everyday", "Investment", "Omni" });
            comboBoxNewType.SelectedIndex = 0;

            buttonDeposit = new Button
            {
                Text = "Deposit",
                Left = 330,
                Top = 140,
                Width = 150
            };
            buttonDeposit.Click += buttonDeposit_Click;

            buttonWithdraw = new Button
            {
                Text = "Withdraw",
                Left = 330,
                Top = 180,
                Width = 150
            };
            buttonWithdraw.Click += buttonWithdraw_Click;

            buttonTransfer = new Button
            {
                Text = "Transfer",
                Left = 330,
                Top = 220,
                Width = 150
            };
            buttonTransfer.Click += buttonTransfer_Click;

            comboBoxTarget = new ComboBox
            {
                Left = 490,
                Top = 220,
                Width = 190,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            groupBoxAmountActions = new GroupBox
            {
                Left = 485,
                Top = 170,
                Width = 210,
                Height = 95
            };

            textBoxAmount = new TextBox
            {
                Left = 8,
                Top = 18,
                Width = 190,
                Text = "500"
            };

            buttonSave = new Button
            {
                Text = "Save",
                Left = 8,
                Top = 50,
                Width = 90
            };
            buttonSave.Click += buttonSave_Click;

            buttonCancel = new Button
            {
                Text = "Cancel",
                Left = 108,
                Top = 50,
                Width = 90
            };
            buttonCancel.Click += buttonCancel_Click;

            groupBoxAmountActions.Controls.Add(textBoxAmount);
            groupBoxAmountActions.Controls.Add(buttonSave);
            groupBoxAmountActions.Controls.Add(buttonCancel);

            Controls.Add(labelTitle);
            Controls.Add(labelSubtitle);
            Controls.Add(labelCustomer);
            Controls.Add(listBoxAccounts);
            Controls.Add(buttonAddAccount);
            Controls.Add(comboBoxNewType);
            Controls.Add(buttonDeposit);
            Controls.Add(buttonWithdraw);
            Controls.Add(buttonTransfer);
            Controls.Add(comboBoxTarget);
            Controls.Add(groupBoxAmountActions);
        }

        private void RefreshAccounts()
        {
            labelCustomer.Text = customer.CustomerNumber + " " + customer.Name;
            listBoxAccounts.Items.Clear();
            comboBoxTarget.Items.Clear();

            if (customer.Accounts == null)
            {
                return;
            }

            foreach (Account account in customer.Accounts)
            {
                listBoxAccounts.Items.Add(FormatAccountDisplay(account));
                comboBoxTarget.Items.Add(account);
            }

            if (listBoxAccounts.Items.Count > 0)
            {
                listBoxAccounts.SelectedIndex = 0;
            }

            if (comboBoxTarget.Items.Count > 1)
            {
                comboBoxTarget.SelectedIndex = 1;
            }
            else if (comboBoxTarget.Items.Count == 1)
            {
                comboBoxTarget.SelectedIndex = 0;
            }
        }

        private bool TryGetSelectedAccount(out Account account)
        {
            if (listBoxAccounts.SelectedIndex < 0 || customer.Accounts == null || listBoxAccounts.SelectedIndex >= customer.Accounts.Count)
            {
                account = null;
            }
            else
            {
                account = customer.Accounts[listBoxAccounts.SelectedIndex];
            }

            if (account == null)
            {
                MessageBox.Show("Please select an account.");
                return false;
            }

            return true;
        }

        private bool TryGetAmount(out double amount)
        {
            bool ok = double.TryParse(textBoxAmount.Text, out amount);
            if (!ok || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.");
                return false;
            }

            return true;
        }

        private void buttonAddAccount_Click(object sender, EventArgs e)
        {
            if (!TryGetAmount(out double initialBalance))
            {
                return;
            }

            try
            {
                controller.AddAccountToCustomer(customer.CustomerNumber, comboBoxNewType.Text, initialBalance);
                RefreshAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonDeposit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedAccount(out Account account) || !TryGetAmount(out double amount))
            {
                return;
            }

            account.Deposit(amount);
            RefreshAccounts();
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedAccount(out Account account) || !TryGetAmount(out double amount))
            {
                return;
            }

            MessageBox.Show(account.Withdraw(amount, customer));
            RefreshAccounts();
        }

        private void buttonTransfer_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedAccount(out Account sourceAccount) || !TryGetAmount(out double amount))
            {
                return;
            }

            Account targetAccount = comboBoxTarget.SelectedItem as Account;
            if (targetAccount == null)
            {
                MessageBox.Show("Please select a target account.");
                return;
            }

            string result = controller.TransferBetweenAccounts(customer.CustomerNumber, sourceAccount.ID, targetAccount.ID, amount);
            MessageBox.Show(result);
            RefreshAccounts();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            controller.SaveData();
            MessageBox.Show("Changes saved.");
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string FormatAccountDisplay(Account account)
        {
            return $"{account.GetType().Name.Replace("Account", "")} {account.ID} ${account.Balance:F2}";
        }
    }
}
