using System;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnCalc.Click += btnCalc_Click;
        }

        struct Complex
        {
            public double Real;
            public double Imag;

            public Complex(double r, double i)
            {
                Real = r;
                Imag = i;
            }
        }

        private Complex Divide(Complex a, Complex b)
        {
            double denom = b.Real * b.Real + b.Imag * b.Imag;

            if (denom == 0)
                throw new DivideByZeroException("Ділення на 0");

            double real = (a.Real * b.Real + a.Imag * b.Imag) / denom;
            double imag = (a.Imag * b.Real - a.Real * b.Imag) / denom;

            return new Complex(real, imag);
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double aRe = double.Parse(tbAReal.Text);
                double aIm = double.Parse(tbAImag.Text);
                double bRe = double.Parse(tbBReal.Text);
                double bIm = double.Parse(tbBImag.Text);

                Complex A = new Complex(aRe, aIm);
                Complex B = new Complex(bRe, bIm);

                Complex result = Divide(A, B);

                labelResult.Text = $"Результат: {result.Real} + {result.Imag}i";
            }
            catch (FormatException)
            {
                MessageBox.Show("Неправильний ввід");
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
               
            }
        }
    }
}