namespace InvoiceManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var path = textBox1.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("File does not exist");
                return;
            }

            textBox2.Text = File.ReadAllText(path);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var path = textBox1.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("File does not exist");
                return;
            }

            var lines = File.ReadAllLines(path).Skip(1);

            var dates = new List<DateTime>();
            var amounts = new List<decimal>();

            foreach (var line in lines) 
            { 
                var split = line.Split('\t');

                dates.Add(DateTime.Parse(split[0]));
                amounts.Add(decimal.Parse(split[1]));
            }

            textBox2.Text = $"Total dates {dates.Distinct().Count()}, total amount {amounts.Sum()}";
        }
    }
}
