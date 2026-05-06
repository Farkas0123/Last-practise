namespace Last_practise
{
    partial class FormInvoices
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
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            invoiceIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            customerIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            invoiceDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            billingAddressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            billingCityDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            billingStateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            billingCountryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            billingPostalCodeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            totalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            customerDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            invoiceLinesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            invoiceBindingSource = new BindingSource(components);
            button1 = new Button();
            button2 = new Button();
            dataGridView2 = new DataGridView();
            listBox1 = new ListBox();
            trackBindingSource = new BindingSource(components);
            numericUpDown1 = new NumericUpDown();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)invoiceBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { invoiceIdDataGridViewTextBoxColumn, customerIdDataGridViewTextBoxColumn, invoiceDateDataGridViewTextBoxColumn, billingAddressDataGridViewTextBoxColumn, billingCityDataGridViewTextBoxColumn, billingStateDataGridViewTextBoxColumn, billingCountryDataGridViewTextBoxColumn, billingPostalCodeDataGridViewTextBoxColumn, totalDataGridViewTextBoxColumn, customerDataGridViewTextBoxColumn, invoiceLinesDataGridViewTextBoxColumn });
            dataGridView1.DataSource = invoiceBindingSource;
            dataGridView1.Location = new Point(18, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(770, 190);
            dataGridView1.TabIndex = 0;
            // 
            // invoiceIdDataGridViewTextBoxColumn
            // 
            invoiceIdDataGridViewTextBoxColumn.DataPropertyName = "InvoiceId";
            invoiceIdDataGridViewTextBoxColumn.HeaderText = "InvoiceId";
            invoiceIdDataGridViewTextBoxColumn.Name = "invoiceIdDataGridViewTextBoxColumn";
            invoiceIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // customerIdDataGridViewTextBoxColumn
            // 
            customerIdDataGridViewTextBoxColumn.DataPropertyName = "CustomerId";
            customerIdDataGridViewTextBoxColumn.HeaderText = "CustomerId";
            customerIdDataGridViewTextBoxColumn.Name = "customerIdDataGridViewTextBoxColumn";
            customerIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // invoiceDateDataGridViewTextBoxColumn
            // 
            invoiceDateDataGridViewTextBoxColumn.DataPropertyName = "InvoiceDate";
            invoiceDateDataGridViewTextBoxColumn.HeaderText = "InvoiceDate";
            invoiceDateDataGridViewTextBoxColumn.Name = "invoiceDateDataGridViewTextBoxColumn";
            invoiceDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingAddressDataGridViewTextBoxColumn
            // 
            billingAddressDataGridViewTextBoxColumn.DataPropertyName = "BillingAddress";
            billingAddressDataGridViewTextBoxColumn.HeaderText = "BillingAddress";
            billingAddressDataGridViewTextBoxColumn.Name = "billingAddressDataGridViewTextBoxColumn";
            billingAddressDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingCityDataGridViewTextBoxColumn
            // 
            billingCityDataGridViewTextBoxColumn.DataPropertyName = "BillingCity";
            billingCityDataGridViewTextBoxColumn.HeaderText = "BillingCity";
            billingCityDataGridViewTextBoxColumn.Name = "billingCityDataGridViewTextBoxColumn";
            billingCityDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingStateDataGridViewTextBoxColumn
            // 
            billingStateDataGridViewTextBoxColumn.DataPropertyName = "BillingState";
            billingStateDataGridViewTextBoxColumn.HeaderText = "BillingState";
            billingStateDataGridViewTextBoxColumn.Name = "billingStateDataGridViewTextBoxColumn";
            billingStateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingCountryDataGridViewTextBoxColumn
            // 
            billingCountryDataGridViewTextBoxColumn.DataPropertyName = "BillingCountry";
            billingCountryDataGridViewTextBoxColumn.HeaderText = "BillingCountry";
            billingCountryDataGridViewTextBoxColumn.Name = "billingCountryDataGridViewTextBoxColumn";
            billingCountryDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingPostalCodeDataGridViewTextBoxColumn
            // 
            billingPostalCodeDataGridViewTextBoxColumn.DataPropertyName = "BillingPostalCode";
            billingPostalCodeDataGridViewTextBoxColumn.HeaderText = "BillingPostalCode";
            billingPostalCodeDataGridViewTextBoxColumn.Name = "billingPostalCodeDataGridViewTextBoxColumn";
            billingPostalCodeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            totalDataGridViewTextBoxColumn.HeaderText = "Total";
            totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            totalDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // customerDataGridViewTextBoxColumn
            // 
            customerDataGridViewTextBoxColumn.DataPropertyName = "Customer";
            customerDataGridViewTextBoxColumn.HeaderText = "Customer";
            customerDataGridViewTextBoxColumn.Name = "customerDataGridViewTextBoxColumn";
            customerDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // invoiceLinesDataGridViewTextBoxColumn
            // 
            invoiceLinesDataGridViewTextBoxColumn.DataPropertyName = "InvoiceLines";
            invoiceLinesDataGridViewTextBoxColumn.HeaderText = "InvoiceLines";
            invoiceLinesDataGridViewTextBoxColumn.Name = "invoiceLinesDataGridViewTextBoxColumn";
            invoiceLinesDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // invoiceBindingSource
            // 
            invoiceBindingSource.DataSource = typeof(ChinookModels.Invoice);
            invoiceBindingSource.CurrentChanged += invoiceBindingSource_CurrentChanged;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(307, 208);
            button1.Name = "button1";
            button1.Size = new Size(107, 23);
            button1.TabIndex = 1;
            button1.Text = "new invoice";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(414, 208);
            button2.Name = "button2";
            button2.Size = new Size(108, 23);
            button2.TabIndex = 2;
            button2.Text = "delete selection";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(30, 244);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.Size = new Size(492, 334);
            dataGridView2.TabIndex = 3;
            // 
            // listBox1
            // 
            listBox1.DataSource = trackBindingSource;
            listBox1.DisplayMember = "Name";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(528, 244);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(279, 334);
            listBox1.TabIndex = 4;
            // 
            // trackBindingSource
            // 
            trackBindingSource.DataSource = typeof(ChinookModels.Track);
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(544, 596);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // button3
            // 
            button3.Location = new Point(713, 594);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "Add track";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // FormInvoices
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 662);
            Controls.Add(button3);
            Controls.Add(numericUpDown1);
            Controls.Add(listBox1);
            Controls.Add(dataGridView2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "FormInvoices";
            Text = "FormInvoices";
            Load += FormInvoices_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)invoiceBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn invoiceIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn customerIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn invoiceDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn billingAddressDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn billingCityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn billingStateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn billingCountryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn billingPostalCodeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn customerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn invoiceLinesDataGridViewTextBoxColumn;
        private BindingSource invoiceBindingSource;
        private Button button1;
        private Button button2;
        private DataGridView dataGridView2;
        private ListBox listBox1;
        private BindingSource trackBindingSource;
        private NumericUpDown numericUpDown1;
        private Button button3;
    }
}