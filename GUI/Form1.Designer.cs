namespace GUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label_TITLE = new System.Windows.Forms.Label();
            this.button_ADD_EDIT_CUSTOMERS = new System.Windows.Forms.Button();
            this.button_MANAGE_ACCOUNTS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label_TITLE
            // 
            this.label_TITLE.AutoSize = true;
            this.label_TITLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label_TITLE.ForeColor = System.Drawing.Color.Peru;
            this.label_TITLE.Location = new System.Drawing.Point(24, 31);
            this.label_TITLE.Name = "label_TITLE";
            this.label_TITLE.Size = new System.Drawing.Size(113, 31);
            this.label_TITLE.TabIndex = 0;
            this.label_TITLE.Text = "MyBank";
            // 
            // button_ADD_EDIT_CUSTOMERS
            // 
            this.button_ADD_EDIT_CUSTOMERS.Location = new System.Drawing.Point(30, 102);
            this.button_ADD_EDIT_CUSTOMERS.Name = "button_ADD_EDIT_CUSTOMERS";
            this.button_ADD_EDIT_CUSTOMERS.Size = new System.Drawing.Size(185, 50);
            this.button_ADD_EDIT_CUSTOMERS.TabIndex = 1;
            this.button_ADD_EDIT_CUSTOMERS.Text = "Add and Edit Customers";
            this.button_ADD_EDIT_CUSTOMERS.UseVisualStyleBackColor = true;
            this.button_ADD_EDIT_CUSTOMERS.Click += new System.EventHandler(this.button_ADD_EDIT_CUSTOMERS_Click);
            // 
            // button_MANAGE_ACCOUNTS
            // 
            this.button_MANAGE_ACCOUNTS.Location = new System.Drawing.Point(30, 169);
            this.button_MANAGE_ACCOUNTS.Name = "button_MANAGE_ACCOUNTS";
            this.button_MANAGE_ACCOUNTS.Size = new System.Drawing.Size(185, 50);
            this.button_MANAGE_ACCOUNTS.TabIndex = 2;
            this.button_MANAGE_ACCOUNTS.Text = "Manage Customer Accounts";
            this.button_MANAGE_ACCOUNTS.UseVisualStyleBackColor = true;
            this.button_MANAGE_ACCOUNTS.Click += new System.EventHandler(this.button_MANAGE_ACCOUNTS_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(250, 260);
            this.Controls.Add(this.button_MANAGE_ACCOUNTS);
            this.Controls.Add(this.button_ADD_EDIT_CUSTOMERS);
            this.Controls.Add(this.label_TITLE);
            this.Name = "Form1";
            this.Text = "Customer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_TITLE;
        private System.Windows.Forms.Button button_ADD_EDIT_CUSTOMERS;
        private System.Windows.Forms.Button button_MANAGE_ACCOUNTS;
    }
}

