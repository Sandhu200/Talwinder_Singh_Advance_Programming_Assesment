namespace GUI
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label_TITLE = new System.Windows.Forms.Label();
            this.label_SUBTITLE = new System.Windows.Forms.Label();
            this.listBox_CUSTOMERS = new System.Windows.Forms.ListBox();
            this.button_ADD = new System.Windows.Forms.Button();
            this.button_UPDATE = new System.Windows.Forms.Button();
            this.button_DELETE = new System.Windows.Forms.Button();
            this.button_MANAGE_ACCOUNTS = new System.Windows.Forms.Button();
            this.button_BACK = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label_TITLE
            this.label_TITLE.AutoSize = true;
            this.label_TITLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label_TITLE.ForeColor = System.Drawing.Color.Peru;
            this.label_TITLE.Location = new System.Drawing.Point(24, 24);
            this.label_TITLE.Name = "label_TITLE";
            this.label_TITLE.Size = new System.Drawing.Size(113, 31);
            this.label_TITLE.TabIndex = 0;
            this.label_TITLE.Text = "MyBank";

            // label_SUBTITLE
            this.label_SUBTITLE.AutoSize = true;
            this.label_SUBTITLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label_SUBTITLE.ForeColor = System.Drawing.Color.Peru;
            this.label_SUBTITLE.Location = new System.Drawing.Point(210, 24);
            this.label_SUBTITLE.Name = "label_SUBTITLE";
            this.label_SUBTITLE.Size = new System.Drawing.Size(219, 31);
            this.label_SUBTITLE.TabIndex = 1;
            this.label_SUBTITLE.Text = "Edit Customers";

            // listBox_CUSTOMERS
            this.listBox_CUSTOMERS.FormattingEnabled = true;
            this.listBox_CUSTOMERS.Location = new System.Drawing.Point(30, 90);
            this.listBox_CUSTOMERS.Name = "listBox_CUSTOMERS";
            this.listBox_CUSTOMERS.Size = new System.Drawing.Size(250, 290);
            this.listBox_CUSTOMERS.TabIndex = 2;
            this.listBox_CUSTOMERS.SelectedIndexChanged += new System.EventHandler(this.listBox_CUSTOMERS_SelectedIndexChanged);

            // button_ADD
            this.button_ADD.Location = new System.Drawing.Point(330, 90);
            this.button_ADD.Name = "button_ADD";
            this.button_ADD.Size = new System.Drawing.Size(210, 50);
            this.button_ADD.TabIndex = 3;
            this.button_ADD.Text = "Add Customer";
            this.button_ADD.Click += new System.EventHandler(this.button_ADD_Click);

            // button_UPDATE
            this.button_UPDATE.Location = new System.Drawing.Point(330, 155);
            this.button_UPDATE.Name = "button_UPDATE";
            this.button_UPDATE.Size = new System.Drawing.Size(210, 50);
            this.button_UPDATE.TabIndex = 4;
            this.button_UPDATE.Text = "Edit Selected Customer";
            this.button_UPDATE.Click += new System.EventHandler(this.button_UPDATE_Click);

            // button_DELETE
            this.button_DELETE.Location = new System.Drawing.Point(330, 220);
            this.button_DELETE.Name = "button_DELETE";
            this.button_DELETE.Size = new System.Drawing.Size(210, 50);
            this.button_DELETE.TabIndex = 5;
            this.button_DELETE.Text = "Delete Selected Customer";
            this.button_DELETE.Click += new System.EventHandler(this.button_DELETE_Click);

            // button_MANAGE_ACCOUNTS
            this.button_MANAGE_ACCOUNTS.Location = new System.Drawing.Point(330, 285);
            this.button_MANAGE_ACCOUNTS.Name = "button_MANAGE_ACCOUNTS";
            this.button_MANAGE_ACCOUNTS.Size = new System.Drawing.Size(210, 70);
            this.button_MANAGE_ACCOUNTS.TabIndex = 6;
            this.button_MANAGE_ACCOUNTS.Text = "Manage selected Customer Accounts";
            this.button_MANAGE_ACCOUNTS.Click += new System.EventHandler(this.button_MANAGE_ACCOUNTS_Click);

            // button_BACK
            this.button_BACK.Location = new System.Drawing.Point(30, 392);
            this.button_BACK.Name = "button_BACK";
            this.button_BACK.Size = new System.Drawing.Size(80, 30);
            this.button_BACK.TabIndex = 7;
            this.button_BACK.Text = "Back";
            this.button_BACK.Click += new System.EventHandler(this.button_BACK_Click);

            // CustomerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(580, 440);
            this.Controls.Add(this.button_BACK);
            this.Controls.Add(this.button_MANAGE_ACCOUNTS);
            this.Controls.Add(this.button_DELETE);
            this.Controls.Add(this.button_UPDATE);
            this.Controls.Add(this.button_ADD);
            this.Controls.Add(this.listBox_CUSTOMERS);
            this.Controls.Add(this.label_SUBTITLE);
            this.Controls.Add(this.label_TITLE);
            this.Name = "CustomerForm";
            this.Text = "Add Customer";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label_TITLE;
        private System.Windows.Forms.Label label_SUBTITLE;
        private System.Windows.Forms.ListBox listBox_CUSTOMERS;
        private System.Windows.Forms.Button button_ADD;
        private System.Windows.Forms.Button button_UPDATE;
        private System.Windows.Forms.Button button_DELETE;
        private System.Windows.Forms.Button button_MANAGE_ACCOUNTS;
        private System.Windows.Forms.Button button_BACK;
    }
}
