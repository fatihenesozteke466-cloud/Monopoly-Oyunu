using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace MonopolyGorsel
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    public partial class Form1 : Form
    {
        private List<CitySquare> kareler = new List<CitySquare>();
        private Player[] oyuncular = new Player[2];
        private int siradakiOyuncu = 0;
        private Label lblDurum;
        private Label lblZarGosterge;
        private Label lblKonumBilgisi;

        public Form1()
        {
            this.Text = "AYBÜ Monopoly - Ev & Otel Geliştirme";
            this.Size = new Size(1200, 1000);
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.StartPosition = FormStartPosition.CenterScreen;

            oyuncular[0] = new Player("Oyuncu 1", Color.Crimson, 10);
            oyuncular[1] = new Player("Oyuncu 2", Color.DodgerBlue, 60);

            TahtayiKur();
            PiyonlariYerlestir();
            ArayuzElemanlariniEkle();
        }

        void TahtayiKur()
        {
            Point[] noktalar = {
                new Point(850, 800), new Point(660, 800), new Point(470, 800),
                new Point(280, 800), new Point(90, 800),  new Point(90, 610),
                new Point(90, 420),  new Point(90, 230),  new Point(90, 40),
                new Point(280, 40),  new Point(470, 40),  new Point(660, 40),
                new Point(850, 40),  new Point(850, 230), new Point(850, 420), new Point(850, 610)
            };

            string[] isimler = { "BAŞLA", "Adana", "Mersin", "Antalya", "Muğla", "İzmir", "Aydın", "Bursa", "HAPİS", "İstanbul", "Kocaeli", "Düzce", "Ankara", "Eskişehir", "Konya", "Sivas" };
            int[] fiyatlar = { 0, 100, 110, 120, 140, 160, 180, 220, 0, 400, 260, 200, 350, 200, 180, 150 };

            for (int i = 0; i < noktalar.Length; i++)
            {
                CitySquare cs = new CitySquare(isimler[i], fiyatlar[i], noktalar[i]);
                this.Controls.Add(cs.Panel);
                kareler.Add(cs);
            }
        }

        void PiyonlariYerlestir()
        {
            foreach (var p in oyuncular) kareler[0].Panel.Controls.Add(p.Piyon);
        }

        void ArayuzElemanlariniEkle()
        {
            Button btnZar = new Button {
                Text = "ZAR AT", Location = new Point(515, 400), Size = new Size(150, 70),
                BackColor = Color.Gold, Font = new Font("Arial", 14, FontStyle.Bold)
            };
            btnZar.Click += (s, e) => Oyna();
            this.Controls.Add(btnZar);

            lblZarGosterge = new Label {
                Text = "?", Location = new Point(550, 320), Size = new Size(80, 80),
                TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.White,
                Font = new Font("Arial", 30, FontStyle.Bold)
            };
            this.Controls.Add(lblZarGosterge);

            lblDurum = new Label {
                Text = "Sıra: Oyuncu 1\nPara: 1500$", Location = new Point(440, 480),
                Size = new Size(300, 100), TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.White
            };
            this.Controls.Add(lblDurum);

            lblKonumBilgisi = new Label {
                Text = "O1: Başlangıç | O2: Başlangıç", Location = new Point(350, 10),
                Size = new Size(500, 30), TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Italic), ForeColor = Color.Yellow
            };
            this.Controls.Add(lblKonumBilgisi);
        }

        void Oyna()
        {
            Random rnd = new Random();
            int zar = rnd.Next(1, 7);
            lblZarGosterge.Text = zar.ToString();

            Player aktif = oyuncular[siradakiOyuncu];
            Player rakip = oyuncular[siradakiOyuncu == 0 ? 1 : 0];

            kareler[aktif.Konum].Panel.Controls.Remove(aktif.Piyon);
            aktif.Konum = (aktif.Konum + zar) % kareler.Count;
            kareler[aktif.Konum].Panel.Controls.Add(aktif.Piyon);

            CitySquare suankiKare = kareler[aktif.Konum];
            
            if (aktif.Konum < zar && aktif.Konum != 0) {
                aktif.Para += 200;
                MessageBox.Show("Başlangıçtan geçtin! +200$");
            }

            if (suankiKare.Fiyat > 0)
            {
                if (suankiKare.Sahip == null) 
                {
                    if (aktif.Para >= suankiKare.Fiyat)
                    {
                        var cevap = MessageBox.Show($"{suankiKare.Isim} boş. Fiyat: {suankiKare.Fiyat}$. Satın almak ister misiniz?", "Tapu", MessageBoxButtons.YesNo);
                        if (cevap == DialogResult.Yes)
                        {
                            aktif.Para -= suankiKare.Fiyat;
                            suankiKare.Sahip = aktif;
                            suankiKare.GuncelleGorsun();
                        }
                    }
                }
                else if (suankiKare.Sahip == aktif) 
                {
                    if (suankiKare.OtelVar) {
                        MessageBox.Show("Bu şehirde zaten oteliniz var!");
                    }
                    else {
                        int maliyet = suankiKare.Fiyat / 2;
                        string mesaj = suankiKare.EvSayisi < 3 ? $"{suankiKare.EvSayisi + 1}. Evi dikmek ister misiniz? ({maliyet}$)" : $"Oteli dikmek ister misiniz? ({maliyet}$)";
                        
                        var cevap = MessageBox.Show(mesaj, "Geliştirme", MessageBoxButtons.YesNo);
                        if (cevap == DialogResult.Yes && aktif.Para >= maliyet)
                        {
                            aktif.Para -= maliyet;
                            if (suankiKare.EvSayisi < 3) suankiKare.EvSayisi++;
                            else suankiKare.OtelVar = true;
                            suankiKare.GuncelleGorsun();
                        }
                    }
                }
                else 
                {
                    int kira = suankiKare.Fiyat / 4;
                    if (suankiKare.OtelVar) kira *= 10;
                    else kira += (kira * suankiKare.EvSayisi * 2);

                    aktif.Para -= kira;
                    rakip.Para += kira;
                    MessageBox.Show($"{suankiKare.Isim} rakibin! {kira}$ kira ödedin.");
                }
            }

            lblKonumBilgisi.Text = $"O1: {kareler[oyuncular[0].Konum].Isim} | O2: {kareler[oyuncular[1].Konum].Isim}";
            
            if (aktif.Para < 0) {
                MessageBox.Show($"{aktif.Isim} iflas etti! Oyun bitti.");
                this.Close();
            }

            siradakiOyuncu = (siradakiOyuncu == 0) ? 1 : 0;
            lblDurum.Text = $"Sıra: {oyuncular[siradakiOyuncu].Isim}\n" +
                            $"{oyuncular[0].Isim}: {oyuncular[0].Para}$\n" +
                            $"{oyuncular[1].Isim}: {oyuncular[1].Para}$";
        }
    }

    public class CitySquare
    {
        public string Isim { get; set; }
        public int Fiyat { get; set; }
        public int EvSayisi { get; set; } = 0;
        public bool OtelVar { get; set; } = false;
        public Panel Panel { get; set; }
        public Player Sahip { get; set; }
        private Label lblBinaDurum;

        public CitySquare(string isim, int fiyat, Point lokasyon)
        {
            Isim = isim; Fiyat = fiyat;
            Panel = new Panel { Size = new Size(180, 180), Location = lokasyon, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            
            Label lblIsim = new Label { Text = isim + (fiyat > 0 ? $"\n{fiyat}$" : ""), Dock = DockStyle.Top, Height = 50, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 9, FontStyle.Bold) };
            lblBinaDurum = new Label { Text = "", Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Emoji", 12), ForeColor = Color.DarkGreen };
            
            Panel.Controls.Add(lblIsim);
            Panel.Controls.Add(lblBinaDurum);
        }

        public void GuncelleGorsun()
        {
            if (Sahip != null) Panel.BackColor = Sahip.Piyon.BackColor == Color.Crimson ? Color.MistyRose : Color.LightCyan;
            
            if (OtelVar) lblBinaDurum.Text = "🏨 OTEL";
            else if (EvSayisi > 0) lblBinaDurum.Text = string.Concat(Enumerable.Repeat("🏠", EvSayisi));
        }
    }

    public class Player
    {
        public string Isim { get; set; }
        public int Para { get; set; } = 1500;
        public int Konum { get; set; } = 0;
        public Panel Piyon { get; set; }

        public Player(string isim, Color renk, int offset)
        {
            Isim = isim;
            Piyon = new Panel { Size = new Size(50, 50), BackColor = renk, Location = new Point(offset, 65), BorderStyle = BorderStyle.FixedSingle };
            Label pNum = new Label { Text = isim == "Oyuncu 1" ? "1" : "2", ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 12, FontStyle.Bold) };
            Piyon.Controls.Add(pNum);
        }
    }
}
