namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text);

            int total = num1 + num2;

            lblResult.Text = "Result:" + total;

        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text);

            int total = num1 - num2;

            lblResult.Text = "Result:" + total;
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text);

            int total = num1 * num2;

            lblResult.Text = "Result:" + total;
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text);

            int total = num1 / num2;

            lblResult.Text = "Result:" + total;
        }

        private void btnModulus_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text);

            int total = num1 % num2;

            lblResult.Text = "Result:" + total;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Text = "";
            txtSecondNumber.Text = "";
            lblResult.Text = "Result";
        }
    }
}
