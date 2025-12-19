using System.IO;

namespace Metin_Belgesi_Okuma_Uygulaması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(openFileDialog1.FileName); // StreamWriter yerine StreamReader kullanılmalı
                string satir;
                while ((satir = sr.ReadLine()) != null) // Hatalı yazım düzeltildi
                {
                    listBox1.Items.Add(satir); // ListBox.İtems yerine listBox1.Items kullanılmalı
                }
                sr.Close(); // StreamReader'ı kapatmayı unutmayın
            }
        }
    }
}
