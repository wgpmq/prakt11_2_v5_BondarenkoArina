namespace pract11_2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        bool Read(out ComplexNumber z1, out ComplexNumber z2)
        {
            z1 = z2 = null;

            double re1, im1, re2, im2;

            if (!double.TryParse(textBoxRe1.Text, out re1) ||
                !double.TryParse(textBoxIm1.Text, out im1) ||
                !double.TryParse(textBoxRe2.Text, out re2) ||
                !double.TryParse(textBoxIm2.Text, out im2))
            {
                MessageBox.Show("Введите числа!");
                return false;
            }

            z1 = new ComplexNumber(re1, im1);
            z2 = new ComplexNumber(re2, im2);
            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ComplexNumber z1, z2;
                if (!Read(out z1, out z2)) return;

                ComplexNumber res = z1.Add(z2);
                labelResult.Text = res.Show();
            }
            catch
            {
                MessageBox.Show("Ошибка при сложении");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            try
            {
                ComplexNumber z1, z2;
                if (!Read(out z1, out z2)) return;

                labelResult.Text = z1.Sub(z2).Show();
            }
            catch
            {
                MessageBox.Show("Ошибка при вычитании");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                ComplexNumber z1, z2;
                if (!Read(out z1, out z2)) return;

                labelResult.Text = z1.Mul(z2).Show();
            }
            catch
            {
                MessageBox.Show("Ошибка при умножении");
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                ComplexNumber z1, z2;
                if (!Read(out z1, out z2)) return;

                labelResult.Text = z1.Div(z2).Show();
            }
            catch
            {
                MessageBox.Show("Ошибка при делении");
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                double re = Convert.ToDouble(textBoxRe1.Text);
                double im = Convert.ToDouble(textBoxIm1.Text);

                ComplexNumber z = new ComplexNumber(re, im);
                labelResult.Text = z.Conj().Show();
            }
            catch
            {
                MessageBox.Show("Ошибка ввода первого числа");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                double re = Convert.ToDouble(textBoxRe1.Text);
                double im = Convert.ToDouble(textBoxIm1.Text);

                ComplexNumber z = new ComplexNumber(re, im);
                labelResult.Text = z.Pow2().Show();
            }
            catch
            {
                MessageBox.Show("Ошибка возведения в степень");
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                double re = Convert.ToDouble(textBoxRe1.Text);
                double im = Convert.ToDouble(textBoxIm1.Text);

                ComplexNumber z = new ComplexNumber(re, im);
                labelResult.Text = z.Sqrt().Show();
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении корня");
            }
        }

    }
}
