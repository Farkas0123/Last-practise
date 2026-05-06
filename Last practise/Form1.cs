namespace Last_practise
{
    public partial class Form1 : Form
    {
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            customerBindingSource.DataSource = (from x in context.Customers select x).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (customerBindingSource.Current == null) { return; }
            ChinookModels.Customer customer = (ChinookModels.Customer)customerBindingSource.Current;

            FormInvoices formInvoices = new FormInvoices();
            formInvoices.Cus = customer;

            formInvoices.Show();
        }
    }
}
