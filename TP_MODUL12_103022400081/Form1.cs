namespace TP_MODUL12_103022400081
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        public string CariTandaBilangan(int a)
        {
            if (a < 0)
            {
                return "Negatif";
            }
            else if (a > 0)
            {
                return "Positif";
            }
            else
            {
                return "Nol";
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
            int angka = int.Parse(textBox1.Text);

            string hasil = CariTandaBilangan(angka);

            label2.Text = "Hasil : " + hasil;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
