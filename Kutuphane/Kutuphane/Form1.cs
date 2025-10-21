namespace Kutuphane
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Kitapad = textBox1.Text;
            string Yazarad = textBox2.Text;
            string Sayfa = textBox3.Text;

            dataGridView1.Rows.Add(Kitapad, Yazarad, Sayfa);
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string aranan = textBox4.Text.ToLower();
           

            if (dataGridView1.SelectedRows.Count > 0 )
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("lütfen silmek istediğiniz kitabı seçin.");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string aranan = textBox4.Text.ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().ToLower().Contains(aranan))
                    
                    row.DefaultCellStyle.BackColor = Color.Yellow; // bulunan satırı renklendir
                
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }

        }
    }
}
