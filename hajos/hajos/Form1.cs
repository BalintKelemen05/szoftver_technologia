namespace hajos
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        List<Kerdes> kerdesek = new List<Kerdes>();
        List<Kerdes> aktualiskerdesek = new List<Kerdes> ();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("hajozasi_szabalyzat_kerdessor_BOM.txt");
            while (!sr.EndOfStream)
            {
                string Line = sr.ReadLine();
                string[] darabok = Line.Split('\t');
                Kerdes k = new Kerdes();
                k.KérdésSzöveg = darabok[1].Trim('"');
                k.Válasz1 = darabok[2].Trim('"');
                k.Válasz2 = darabok[3].Trim('"');
                k.Válasz3 = darabok[4].Trim('"');
                k.URL = darabok[5];
                k.HelyesVálasz = int.Parse(darabok[6]);
                kerdesek.Add(k);
            }

            sr.Close();

            dGW_kerdesek.DataSource = kerdesek;

            for (int i = 0; i < 7; i++)
            {
                aktualiskerdesek.Add(kerdesek[0]);
                kerdesek.RemoveAt(0);
            }

            KerdesMegjelenitese(5);
        }

        Kerdes aktualiskerdes;

        void KerdesMegjelenitese(int kerdesszam)
        {
            valasz_Gomb1.BackColor = Color.LightGray;
            valaszGomb2.BackColor = Color.LightGray;
            valaszGomb3.BackColor = Color.LightGray;

            aktualiskerdes = aktualiskerdesek[kerdesszam];
            tb_kerdes.Text = aktualiskerdes.KérdésSzöveg;
            valasz_Gomb1.Text = aktualiskerdes.Válasz1;
            valaszGomb2.Text = aktualiskerdes.Válasz2;
            valaszGomb3.Text = aktualiskerdes.Válasz3;
            if (string.IsNullOrEmpty(aktualiskerdes.URL))
            {
                pictureBox1.Visible = false;
            }
            else
            {
                pictureBox1.Visible = true;
                pictureBox1.Load($"https://storage.altinum.hu/hajo/{aktualiskerdes.URL}");
            }

        }



        private void btn_tovabb_Click(object sender, EventArgs e)
        {
            int ksz = rnd.Next(aktualiskerdesek.Count);
            KerdesMegjelenitese(ksz);
            if (aktualiskerdes.HelyesVálaszokSzáma == 3)
            {
                aktualiskerdesek.RemoveAt(ksz);
            }

        }

        private void valaszGomb3_Click(object sender, EventArgs e)
        {
            if (aktualiskerdes.HelyesVálasz == 3)
            {
                valaszGomb3.BackColor = Color.Green;
                aktualiskerdes.HelyesVálaszokSzáma++;

            }
            else
            {
                valaszGomb3.BackColor = Color.Red;
                aktualiskerdes.HelyesVálaszokSzáma = 0;
            }

        }

        private void valaszGomb2_Click(object sender, EventArgs e)
        {
            if (aktualiskerdes.HelyesVálasz == 2)
            {
                valaszGomb2.BackColor = Color.Green;
                aktualiskerdes.HelyesVálaszokSzáma++;

            }
            else
            {
                valaszGomb2.BackColor = Color.Red;
                aktualiskerdes.HelyesVálaszokSzáma = 0;
            }

        }

        private void valasz_Gomb1_Click(object sender, EventArgs e)
        {
            if (aktualiskerdes.HelyesVálasz == 1)
            {
                valasz_Gomb1.BackColor = Color.Green;
                aktualiskerdes.HelyesVálaszokSzáma++;

            }
            else
            {
                valasz_Gomb1.BackColor = Color.Red;
                aktualiskerdes.HelyesVálaszokSzáma = 0;
            }
        }
    }
}
