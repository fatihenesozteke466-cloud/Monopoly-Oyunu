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
            aktif.Konum = (aktif.Konum +
