using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace AutokolcsonzesGUI
{
    public partial class FormMain : Form
    {

        public static BindingList<Adatok> adatok = new BindingList<Adatok>();
        string header = "";
        public FormMain()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSize = false;
            panel1.Visible = false;
        }

        private void megnyitásToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("kolcsonzesek.csv"))
            {
                header = sr.ReadLine();
                string[] kakukk = header.Split(';');
                dataGridView1.Rows.Clear();

                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();
                    string[] sorok = sor.Split(';');
                    for (int i = 0; i < sorok.Length; i++)
                    {
                        sorok[i] = sorok[i].Replace("\"", "");
                    }
                    Adatok a = new Adatok(
                        Convert.ToInt32(sorok[0]),
                        sorok[1],
                        sorok[2],
                        sorok[3],
                        sorok[4],
                        Convert.ToInt32(sorok[5]),
                        DateTime.Parse(sorok[6]),
                        DateTime.Parse(sorok[7]));
                    adatok.Add(a);

                }
                /*for (int i = 0; i < adatok.Count; i++)
                {

                    dataGridView1.Rows.Add(adatok[i].KolcsonzesSzama, adatok[i].Ugyfel, adatok[i].Rendszam, adatok[i].Automarka, adatok[i].Automodell, adatok[i].NapiDij, adatok[i].Mettol.ToShortDateString(), adatok[i].Meddig.ToShortDateString());

                }*/
                dataGridView1.DataSource = adatok;  

            }
        }

        private void újAdatToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && textBox1.Text != null)
            {
                string szoveg = textBox1.Text;
                var szurt = adatok.Where(x => x.Ugyfel.Contains(szoveg)).ToList();
                dataGridView1.DataSource = szurt;
            }
        }

        private void legnépszerűbbMárkaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "legnepszerűbb márka";
            var legnepszerubbmarka = adatok.GroupBy(x => x.Automarka)
                .OrderByDescending(x => x.Count())
                .First();
            MessageBox.Show($"A legnépszerűbb márka: {legnepszerubbmarka.Key} ({legnepszerubbmarka.Count()} db kölcsönzés)", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void legdrágábbKölcsönzésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "legdrágább kölcsönzés";
            var legmagasabbkolcsonzesidij = adatok.OrderByDescending(x =>
            {
                var napok = (x.Meddig - x.Mettol).TotalDays;
                return napok * x.NapiDij;
            }).First();
            MessageBox.Show($"A legdrágább kölcsönzés: {legmagasabbkolcsonzesidij.Automarka} {legmagasabbkolcsonzesidij.Automodell} ({(legmagasabbkolcsonzesidij.Meddig - legmagasabbkolcsonzesidij.Mettol).TotalDays * legmagasabbkolcsonzesidij.NapiDij} Ft)", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void legtöbbetKölcsönzőÜgyfélToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "legtöbbet kölcsönző ügyfél";
            var legtobbkolcsonzo = adatok.GroupBy(x => x.Ugyfel)
                .OrderByDescending(x => x.Count())
                .First();
            MessageBox.Show($"A legtöbbet kölcsönző ügyfél: {legtobbkolcsonzo.Key} ({legtobbkolcsonzo.Count()} db kölcsönzés)", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void kölcsönzésekSzámaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "köl csönzések száma";
            var kolcsonzesekszama = adatok.Count;
            MessageBox.Show($"A kölcsönzések száma: {kolcsonzesekszama}", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "kölcsönzések átlagos időtartalma";
            var atlagosidotartam = adatok.Average(x => (x.Meddig - x.Mettol).TotalDays);
            MessageBox.Show($"A kölcsönzések átlagos időtartama: {atlagosidotartam:F2} nap", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void összesítettDíjSUMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "összesített díj SUM";
            var osszesitettdij = adatok.Sum(x => (x.Meddig - x.Mettol).TotalDays * x.NapiDij);
            MessageBox.Show($"Az összesített díj: {osszesitettdij} Ft", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void decemberiKölcsönzésekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string muvelet = "decemberi kölcsönzések";
            var decemberiKolcsonzesek = adatok.Count(x => x.Mettol.Month == 12 && x.Mettol.Year == 2025);
            MessageBox.Show($"A decemberi kölcsönzések száma: {decemberiKolcsonzesek}", $"Művelet: {muvelet}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void névAlapjánToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && adatok.Count > 0)
            {
                textBox1.Text = "";
                
            }
            panel1.Visible = true;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
    }
}
