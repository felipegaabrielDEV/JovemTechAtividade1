namespace JovemTechAtividade1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // textBox1 = valor do produto (entrada)
            // textBox2 = valor do desconto (saída)
            // textBox3 = total final (saída)

            if (textBox1.Text == "")
            {
                MessageBox.Show("Digite o valor do produto.");
                return;
            }

            decimal valor;

            // Tenta converter o que foi digitado para número
            try
            {
                valor = Convert.ToDecimal(textBox1.Text); // use 100 ou 100,00
            }
            catch
            {
                MessageBox.Show("Número inválido. Ex.: 100 ou 100,00");
                textBox1.Focus();
                textBox1.SelectAll();
                return;
            }

            // 10% de desconto
            decimal desconto = valor * 0.10m;
            decimal total = valor - desconto;

            // Mostra resultado formatado em R$
            textBox2.Text = desconto.ToString("C2");
            textBox3.Text = total.ToString("C2");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
