using CommandSample.Commands;

namespace CommandSample
{
    public partial class Form1 : Form
    {
        InvokerEditText invokerEditText;
        public Form1()
        {
            invokerEditText = new InvokerEditText();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("لطفا مقدار را وارد کنید");
            }
            else
            {
                label1.Text = invokerEditText.ExecuteCommand(textBox1.Text);
                textBox1.Text = "";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = invokerEditText.Undo();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = invokerEditText.Redo();
        }
    }
}
