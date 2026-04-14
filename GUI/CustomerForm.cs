using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    // This is the View for our MVC customer management
    public partial class CustomerForm : Form
    {
        // Reference to the shared controller
        private CustomerController controller;

        public CustomerForm(CustomerController sharedController)
        {
            InitializeComponent();
            controller = sharedController;
            UpdateDisplay();
        }

        // Helper to refresh the list box with current data
        private void UpdateDisplay()
        {
            listBox_CUSTOMERS.Items.Clear();
            List<Customer> customers = controller.GetAll();
            
            foreach (Customer c in customers)
            {
                string info = c.CustomerNumber + ": " + c.Name + " (" + c.ContactDetails + ")";
                if (c.IsStaff) info += " [Staff]";
                listBox_CUSTOMERS.Items.Add(info);
            }
        }

        // Clear all the text boxes after an action
        private void button_ADD_Click(object sender, EventArgs e)
        {
            if (ShowCustomerEditor(null, out CustomerDraft draft))
            {
                try
                {
                    controller.AddNewCustomer(draft.CustomerNumber, draft.Name, draft.ContactDetails, draft.IsStaff);
                    UpdateDisplay();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding customer: " + ex.Message);
                }
            }
        }

        private void button_UPDATE_Click(object sender, EventArgs e)
        {
            Customer selectedCustomer = GetSelectedCustomer();
            if (selectedCustomer == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            if (ShowCustomerEditor(selectedCustomer, out CustomerDraft draft))
            {
                try
                {
                    controller.UpdateCustomer(selectedCustomer.CustomerNumber, draft.Name, draft.ContactDetails, draft.IsStaff);
                    UpdateDisplay();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating customer: " + ex.Message);
                }
            }
        }

        private void button_DELETE_Click(object sender, EventArgs e)
        {
            try
            {
                Customer selectedCustomer = GetSelectedCustomer();
                if (selectedCustomer != null)
                {
                    controller.RemoveCustomer(selectedCustomer.CustomerNumber);
                    UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message);
            }
        }

        private void listBox_CUSTOMERS_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private Customer GetSelectedCustomer()
        {
            if (listBox_CUSTOMERS.SelectedItem == null)
            {
                return null;
            }

            string selectedText = listBox_CUSTOMERS.SelectedItem.ToString();
            string[] parts = selectedText.Split(':');
            if (parts.Length == 0)
            {
                return null;
            }

            if (!int.TryParse(parts[0], out int id))
            {
                return null;
            }

            return controller.FindById(id);
        }

        private void button_BACK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button_MANAGE_ACCOUNTS_Click(object sender, EventArgs e)
        {
            if (listBox_CUSTOMERS.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            string selectedText = listBox_CUSTOMERS.SelectedItem.ToString();
            string[] parts = selectedText.Split(':');
            int id = int.Parse(parts[0]);

            Customer selectedCustomer = controller.FindById(id);
            if (selectedCustomer == null)
            {
                MessageBox.Show("Customer not found.");
                return;
            }

            BankForm bankForm = new BankForm(controller, selectedCustomer);
            bankForm.ShowDialog();
            UpdateDisplay();
        }

        private bool ShowCustomerEditor(Customer customer, out CustomerDraft draft)
        {
            draft = new CustomerDraft();

            Form dialog = new Form();
            dialog.Text = customer == null ? "Add Customer" : "Edit Customer";
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.ClientSize = new Size(320, 220);
            dialog.MinimizeBox = false;
            dialog.MaximizeBox = false;

            Label labelId = new Label { Left = 20, Top = 20, Width = 80, Text = "ID" };
            TextBox textId = new TextBox { Left = 120, Top = 18, Width = 170 };

            Label labelName = new Label { Left = 20, Top = 55, Width = 80, Text = "Name" };
            TextBox textName = new TextBox { Left = 120, Top = 53, Width = 170 };

            Label labelContact = new Label { Left = 20, Top = 90, Width = 80, Text = "Contact" };
            TextBox textContact = new TextBox { Left = 120, Top = 88, Width = 170 };

            CheckBox checkStaff = new CheckBox { Left = 120, Top = 123, Width = 170, Text = "Is Staff" };

            Button buttonOk = new Button { Left = 120, Top = 160, Width = 80, Text = "OK", DialogResult = DialogResult.OK };
            Button buttonCancel = new Button { Left = 210, Top = 160, Width = 80, Text = "Cancel", DialogResult = DialogResult.Cancel };

            dialog.Controls.Add(labelId);
            dialog.Controls.Add(textId);
            dialog.Controls.Add(labelName);
            dialog.Controls.Add(textName);
            dialog.Controls.Add(labelContact);
            dialog.Controls.Add(textContact);
            dialog.Controls.Add(checkStaff);
            dialog.Controls.Add(buttonOk);
            dialog.Controls.Add(buttonCancel);

            dialog.AcceptButton = buttonOk;
            dialog.CancelButton = buttonCancel;

            if (customer != null)
            {
                textId.Text = customer.CustomerNumber.ToString();
                textId.Enabled = false;
                textName.Text = customer.Name;
                textContact.Text = customer.ContactDetails;
                checkStaff.Checked = customer.IsStaff;
            }

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return false;
            }

            if (!int.TryParse(textId.Text, out int id))
            {
                MessageBox.Show("ID must be a valid number.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                MessageBox.Show("Name is required.");
                return false;
            }

            draft.CustomerNumber = id;
            draft.Name = textName.Text.Trim();
            draft.ContactDetails = textContact.Text.Trim();
            draft.IsStaff = checkStaff.Checked;
            return true;
        }

        private class CustomerDraft
        {
            public int CustomerNumber { get; set; }
            public string Name { get; set; }
            public string ContactDetails { get; set; }
            public bool IsStaff { get; set; }
        }
    }
}
