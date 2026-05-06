using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Last_practise
{
    public partial class FormInvoices : Form
    {
        public ChinookModels.Customer Cus { get; set; }
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        public FormInvoices()
        {
            InitializeComponent();
        }

        private void FormInvoices_Load(object sender, EventArgs e)
        {
            LoadInvoices();
            trackBindingSource.DataSource = context.Tracks.ToList();
        }

        private void LoadInvoices()
        {
            var q = from x in context.Invoices
                    where x.CustomerId == Cus.CustomerId
                    select x;

            invoiceBindingSource.DataSource = q.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChinookModels.Invoice newInvoice = new ChinookModels.Invoice();
            newInvoice.CustomerId = Cus.CustomerId;
            newInvoice.InvoiceDate = DateTime.Now;

            context.Invoices.Add(newInvoice); //local memory updata
            context.SaveChanges(); //saves changes in the database

            LoadInvoices();
            invoiceBindingSource.MoveLast();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (invoiceBindingSource.Current == null)
            {
                return;
            }

            ChinookModels.Invoice d = (ChinookModels.Invoice)invoiceBindingSource.Current;
            var ans = MessageBox.Show("Do you want to delete this?", "Confirmation", MessageBoxButtons.YesNo);
            if (ans == DialogResult.No)
            {
                return;
            }

            context.Invoices.Remove(d);
            context.SaveChanges();

            LoadInvoices();
            invoiceBindingSource.MoveFirst();

        }

        private void invoiceBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            LoadInvoiceLines();
            
        }
        private void LoadInvoiceLines()
        {
            if (invoiceBindingSource.Current == null) { return; }
            ChinookModels.Invoice sel = (ChinookModels.Invoice)invoiceBindingSource.Current;

            var q2 = from x in context.InvoiceLines
                     where x.InvoiceId == sel.InvoiceId
                     select new
                     {
                         MyTrack = x.Track.Name,
                         MyAlbum = x.Track.Album.Title,
                         MyUnitPrice = x.Track.UnitPrice,
                         MyQuantity = x.Quantity,
                         YourLineTotal = x.Quantity * x.UnitPrice
                     };

            dataGridView2.DataSource = q2.ToList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (invoiceBindingSource.Current == null) { return; }
            if (trackBindingSource.Current == null) { return; } 

            ChinookModels.Invoice seli = (ChinookModels.Invoice)invoiceBindingSource.Current;
            ChinookModels.Track selt = (ChinookModels.Track)trackBindingSource.Current;

            decimal quantity = numericUpDown1.Value;

            ChinookModels.InvoiceLine newInvoiceLine = new ChinookModels.InvoiceLine();
            newInvoiceLine.Track = selt;
            newInvoiceLine.InvoiceId = seli.InvoiceId;
            newInvoiceLine.Quantity = (int)quantity;
            newInvoiceLine.UnitPrice = selt.UnitPrice;

            context.InvoiceLines.Add(newInvoiceLine);
            context.SaveChanges();

            LoadInvoiceLines();
        }
    }
}
