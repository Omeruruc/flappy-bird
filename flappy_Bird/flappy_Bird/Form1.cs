namespace flappy_Bird
{
    public partial class Form1 : Form
    {
        int boruHýzý = 8;
        int yerçekimi = 8;
        int skor = 0;
        bool oyunBittiMi = false;

        public Form1()
        {
            InitializeComponent();
            btnTekrarOyna.Click += btnTekrarOyna_Click;
            btnTekrarOyna.Visible = false;
            // Ýlk açýlýþta oyunu sýfýrla ve hazýr hale getir
            resetGame(); // Constructor'da bir kez çaðýrarak baþlangýç durumunu ayarla
            GameTime.Stop(); // Baþlangýçta oyun durmuþ olsun, kullanýcý space'e basýnca baþlasýn
        }

        private void pictureBox3_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void bird_Click(object sender, EventArgs e) { }

        private void GameTimeEvent(object sender, EventArgs e)
        {
            bird.Top += yerçekimi;
            boruAlt.Left -= boruHýzý;
            boruÜst.Left -= boruHýzý;
            ScoreText.Text = "Skor: " + skor;

            // Borularýn ekran dýþýna çýkýp yeni bir konumda tekrar gelmesini saðla
            if (boruAlt.Left < -150)
            {
                boruAlt.Left = 800;
                skor++; // Yeni boru geldiðinde skoru artýr
            }
            if (boruÜst.Left < -180)
            {
                boruÜst.Left = 950;
                // skor++; // Eðer boruAlt için artýrdýysak, boruÜst için tekrar artýrmaya gerek yok
                // Çünkü bir çift boru için bir skor artýþý yeterlidir.
            }

            // Çarpýþma kontrolleri
            if (bird.Bounds.IntersectsWith(boruAlt.Bounds) ||
                bird.Bounds.IntersectsWith(boruÜst.Bounds) ||
                bird.Bounds.IntersectsWith(zemin.Bounds) || // Zeminle çarpýþma
                bird.Top < -25 || // Ekranýn üstünden çýkma
                bird.Bottom > zemin.Top) // Kuþun zeminin altýna düþmesi durumu
            {
                endGame();
            }

            // Skor arttýkça hýzý artýrma
            if (skor > 5 && skor % 5 == 0) // Her 5 skorda bir hýzý artýrabiliriz
            {
                if (boruHýzý < 20) // Maksimum bir hýz belirleyebiliriz
                    boruHýzý++; // Hýzý yavaþ yavaþ artýr
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (oyunBittiMi) // Oyun bittiyse ve space'e basýlýrsa oyunu baþlat
                {
                    resetGame();
                }
                else // Oyun devam ediyorsa zýpla
                {
                    yerçekimi = -8;
                    // Eðer oyun henüz baþlamadýysa (ilk Space tuþuna basýþ), GameTime'ý baþlat
                    if (!GameTime.Enabled && !oyunBittiMi)
                    {
                        GameTime.Start();
                    }
                }
            }
            else if (e.KeyCode == Keys.Enter && oyunBittiMi) // Oyun bittiyse ve Enter'a basýldýysa yeniden baþlat
            {
                resetGame();
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !oyunBittiMi) // Oyun bitmediyse yerçekimini normale döndür
            {
                yerçekimi = 5;
            }
        }

        private void endGame()
        {
            GameTime.Stop();
            ScoreText.Text += " Oyun Bitti!!!";
            btnTekrarOyna.Visible = true;
            oyunBittiMi = true; // Oyun bitti olarak iþaretle
        }

        private void resetGame()
        {
            // Kuþu baþlangýç pozisyonuna getir
            bird.Location = new Point(61, 219); // Daha orta bir baþlangýç konumu

            // Borularý baþlangýç pozisyonlarýna getir (Ekranýn sað dýþýnda baþlasýnlar)
            boruAlt.Location = new Point(600, 272); // Saðdan gelsin
            boruÜst.Location = new Point(850, 0); // Saðdan gelsin ve biraz daha uzakta olabilir

            // Oyun deðerlerini sýfýrla
            skor = 0;
            boruHýzý = 8;
            yerçekimi = 8; // Yerçekimini de sýfýrla

            // Skor yazýsýný sýfýrla
            ScoreText.Text = "Skor: 0";

            // Tekrar oyna butonunu gizle
            btnTekrarOyna.Visible = false;

            // Oyunun bittiði durumunu sýfýrla
            oyunBittiMi = false;

            // Timer'ý baþlangýçta durdur, kullanýcý zýplayýnca baþlayacak
            GameTime.Stop();
        }

        private void btnTekrarOyna_Click(object sender, EventArgs e)
        {
            resetGame();
        }
    }
}