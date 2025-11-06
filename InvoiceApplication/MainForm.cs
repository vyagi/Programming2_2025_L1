namespace InvoiceApplication
{
    public partial class MainForm : Form
    {
        public MainForm() => InitializeComponent();

        private void openButton_Click(object sender, EventArgs e)
        {
            var path = pathTextBox.Text;

            if (!File.Exists(path))
            { 
                MessageBox.Show("The file does not exist. Cannot continue"); 
                return;
            }

            var fileContents = File.ReadAllText(path);

            resultTextBox.Text = fileContents.Replace(";", "\t");
        }

        private void categoryButton_Click(object sender, EventArgs e)
        {
            var path = pathTextBox.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("The file does not exist. Cannot continue");
                return;
            }

            var fileContents = File.ReadAllLines(path);

            Display(GroupByCategory(fileContents));
        }

        private void Display(Dictionary<string, int> results)
        {
            var display = "Category\tAmount\r\n";

            foreach (var category in results.Keys)
                display += $"{category}\t{results[category]}\r\n";

            resultTextBox.Text = display;
        }

        private Dictionary<string, int> GroupByCategory(string[] lines)
        {
            var results = new Dictionary<string, int>();

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var split = line.Split(';');

                var category = split[1];

                var amount = Convert.ToInt32(split[3]);

                if (results.ContainsKey(category))
                    results[category] += amount;
                else
                    results[category] = amount;
            }
            return results;
        }
    }
}
