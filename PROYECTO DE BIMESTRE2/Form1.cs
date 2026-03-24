using System;

namespace PROYECTO_DE_BIMESTRE2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("error, ingrese un numero en el campo");

            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("error, ingrese un numero en el campo");

            }

            //checar si lo ingresado es numero
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            double resultado = num1 + num2;
            label3.Text = resultado.ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //checar si lo ingresado es numero
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            double resultado = num1 - num2;
            label4.Text = resultado.ToString();

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
                double resultado = Math.Pow(num1, num2);
             label7.Text = resultado.ToString();

        }



        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            double resultado = num1 * num2;
            label5.Text = resultado.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            double resultado = num1 / num2;
            label6.Text = resultado.ToString();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("error, ingrese un numero valido en el campo");
                return;
            }
            double resultado = Math.Sqrt(num1);
            label8.Text = resultado.ToString();
        }

    }
    

}
