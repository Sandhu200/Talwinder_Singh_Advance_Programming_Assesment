using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class Form1 : Form
    {
        private readonly CustomerController _customerController;

        public Form1()
        {
            InitializeComponent();
            _customerController = new CustomerController();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button_ADD_EDIT_CUSTOMERS_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm(_customerController);
            customerForm.ShowDialog();
        }

        private void button_MANAGE_ACCOUNTS_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm(_customerController);
            customerForm.ShowDialog();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _customerController.SaveData();
        }
    }
}
