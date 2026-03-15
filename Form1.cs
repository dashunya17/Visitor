namespace VisitorForms
{
    public partial class Form1 : Form
    {
        private Visitor Anna;
        private Visitor Boris;
        private Visitor Viktore;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Anna = new Visitor("Анна");
            label1.Text = Anna.PrintInfo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Boris = new Visitor("Борис");
            label1.Text = Boris.PrintInfo();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Viktore = new Visitor("Виктор");
            label1.Text = Viktore.PrintInfo();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label1.Text = Visitor.ShowTotalVisitors();
        }
    }
}
