using System.Text.Json; 

namespace ProlabProje3Yeni
{
    public partial class Form1 : Form
    {
        // Verileri tuttuğumuz ana listeleri burada oluşturuyoruz.
        List<Makale> TumMakaleler = new List<Makale>();
        List<Makale> CizilecekMakaleler = new List<Makale>();
        List<Makale> KCoreListesi = new List<Makale>();

        // Rastgele sayı üreticisini oluşturuyoruz.
        Random rastgele = new Random();

        Makale sonGosterilenMakale = null; // Aynı makalede tekrar tekrar ipucu çıkmasın diye bu değişkeni oluşturduk.
        ToolTip ipucuAraci = new ToolTip();

        public Form1()
        {
            InitializeComponent();
            this.Text = "Makale Graf Analizi";

            this.panelCizim.MouseMove += new MouseEventHandler(this.panelCizim_MouseMove);
            this.panelCizim.MouseClick += new MouseEventHandler(this.panelCizim_MouseClick);
            this.panelCizim.Paint += new PaintEventHandler(this.panelCizim_Paint);

            this.btnYukle.Click += new EventHandler(this.btnYukle_Click);
            this.btnAra.Click += new EventHandler(this.btnAra_Click);
            this.btnKCore.Click += new EventHandler(this.btnKCore_Click);
            this.btnBetweenness.Click += new EventHandler(this.btnBetweenness_Click);

            // Bilgi baloncuğu ayarlarını burada yapıyoruz.
            ipucuAraci.AutoPopDelay = 10000;
            ipucuAraci.InitialDelay = 100;
            ipucuAraci.ReshowDelay = 50;
        }

        // Dosya yükleme,makaleleri oluşturma ve makaleleri birbirlerine bağlama işlemlerini burda yapıyoruz.
        private void btnYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Json Dosyası|*.json";

            // Kullanıcı JSON türünde bir dosya seçtiyse ve tamama bastıysa işleme başlıyoruz.
            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                try
                {

                    string json = File.ReadAllText(dosyaSec.FileName);

                    JsonSerializerOptions secenekler = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    // JSON dosyasındaki verilerimizi makale listesine çeviriyoruz.
                    TumMakaleler = JsonSerializer.Deserialize<List<Makale>>(json, secenekler);

                    // Hızlı arama yapabilmek için dictionary yapısını kullanıyoruz.
                    Dictionary<string, Makale> harita = new Dictionary<string, Makale>();


                    int sagSinir = panelCizim.Width - (panelMenu.Width + 50);
                    int altSinir = panelCizim.Height - 120;


                    for (int i = 0; i < TumMakaleler.Count; i++)
                    {
                        Makale m = TumMakaleler[i];
                        harita[m.Id] = m; // ID ile makaleyi eşleştiriyoruz.

                        bool yerUygun = false;
                        int deneme = 0;

                        while (yerUygun == false && deneme < 300)
                        {
                            int x = rastgele.Next(50, sagSinir);
                            int y = rastgele.Next(50, altSinir);
                            yerUygun = true;

                            // Düğümler sıkışık olmasın diye diğer düğümler ile arasında mesafe kontrolü yapıyoruz.
                            for (int j = 0; j < i; j++)
                            {
                                Makale diger = TumMakaleler[j];

                                double farkX = x - diger.X;
                                double farkY = y - diger.Y;
                                double mesafe = Math.Sqrt(farkX * farkX + farkY * farkY);

                                if (mesafe < 130)
                                {
                                    yerUygun = false;
                                    break;
                                }
                            }

                            if (yerUygun == true)
                            {
                                m.X = x;
                                m.Y = y;
                            }
                            deneme++;
                        }

                        if (!yerUygun)
                        {
                            m.X = rastgele.Next(50, sagSinir);
                            m.Y = rastgele.Next(50, altSinir);
                        }


                    }

                    // Bu kısımda makalelere gelen ve giden okları bağlıyoruz.
                    for (int i = 0; i < TumMakaleler.Count; i++)
                    {
                        Makale m = TumMakaleler[i];

                        if (m.ReferencedWorkIds != null)
                        {
                            foreach (string refId in m.ReferencedWorkIds)
                            {
                                // Referans verdiği veya referans aldığı makale ekranda varsa aralarındaki bağlantıları kuruyoruz.
                                if (harita.ContainsKey(refId))
                                {
                                    Makale hedef = harita[refId];
                                    m.GidenOklar.Add(hedef);
                                    hedef.GelenOklar.Add(m);
                                }
                            }
                        }
                    }

                    IstatistikleriGuncelle();
                    MessageBox.Show("Dosya Başarıyla Yüklendi!");
                }
                catch
                {
                    MessageBox.Show("Dosya okunurken hata oluştu.");
                }
            }
        }

        // Makale arama ve ilk makaleyi çizdirme kısmını burada yapıyoruz.
        private void btnAra_Click(object sender, EventArgs e)
        {
            if (TumMakaleler.Count == 0)
            {
                MessageBox.Show("Lütfen önce 'Dosya Yükle' butonuna basarak veri setini yükleyiniz.", "Uyarı");
                return;
            }

            string aranan = txtArama.Text.Trim();

            if (aranan == "")
            {
                MessageBox.Show("Lütfen aranacak bir Makale ID giriniz.");
                return;
            }

            Makale bulunan = null;

            foreach (Makale m in TumMakaleler)
            {
                // Linkler çok uzun olduğu için sadece W harfi ve ondan sonrasını alıyoruz.
                string kisaId = KisaltId(m.Id);

                if (kisaId == aranan)
                {
                    bulunan = m;
                    break;
                }
            }

            if (bulunan != null)
            {
                CizilecekMakaleler.Clear();
                KCoreListesi.Clear();

                // Yeni makaleyi ve bağlantılı olduğu makaleleri çiziyoruz.
                GenisletVeHesapla(bulunan, false);

                MessageBox.Show("Makale bulundu.\nAtıf sayısı: " + bulunan.GelenOklar.Count);
                IstatistikleriGuncelle();
                panelCizim.Invalidate();
            }
            else
            {
                MessageBox.Show("Makale bulunamadı!");
            }
        }

        // 3. K-CORE analizi kısmını burda yapıyoruz.
        private void btnKCore_Click(object sender, EventArgs e)
        {
            int k = 0;

            bool sayiMi = int.TryParse(txtKDegeri.Text, out k);

            if (sayiMi == false || k < 0)
            {
                MessageBox.Show("Lütfen geçerli ve pozitif bir sayı girin.");
                return;
            }

            if (CizilecekMakaleler.Count == 0)
            {
                MessageBox.Show("Önce bir makale aratıp grafiği oluşturmalısınız.");
                return;
            }

            // Asıl listemizi bozmamak için onun bir kopyasını alıyoruz.
            List<Makale> geciciListe = new List<Makale>();

            foreach (Makale m in CizilecekMakaleler)
            {
                geciciListe.Add(m);
            }

            bool degisimOldu = true;


            while (degisimOldu)
            {
                degisimOldu = false;
                List<Makale> elenecekler = new List<Makale>();

                foreach (Makale m in geciciListe)
                {
                    int derece = 0;

                    // Sadece şu an listede olan komşularını sayıyoruz.
                    foreach (Makale giden in m.GidenOklar)
                        if (geciciListe.Contains(giden)) derece++;

                    foreach (Makale gelen in m.GelenOklar)
                        if (geciciListe.Contains(gelen)) derece++;

                    // Eğer derecesi K dan küçükse elenecekler listesine ekliyoruz.
                    if (derece < k)
                    {
                        elenecekler.Add(m);
                        degisimOldu = true;
                    }
                }

                foreach (Makale sil in elenecekler) geciciListe.Remove(sil);
            }

            KCoreListesi = geciciListe;
            panelCizim.Invalidate(); // Kırmızıya boyama komutunu veriyoruz.

            MessageBox.Show("K-Core analizi tamamlandı.");
        }

        // Betweenness Analizini burada başlatıyoruz.
        private void btnBetweenness_Click(object sender, EventArgs e)
        {
            if (TumMakaleler.Count == 0)
            {
                MessageBox.Show("Önce veri dosyasını yüklemelisiniz.");
                return;
            }

            // Betweenness puanlarını hesaplıyoruz.
            Dictionary<string, double> skorlar = BrandesAlgoritmasi(TumMakaleler);

            // Sonuçları listeye çevirip sıralamak için hazırlıyoruz.
            List<KeyValuePair<string, double>> liste = new List<KeyValuePair<string, double>>(skorlar);

            // Büyükten küçüğe sıralama yapıyoruz.
            liste.Sort((a, b) => b.Value.CompareTo(a.Value));

            string mesaj = "En Yüksek Betweenness Değerine Sahip 5 Makale:\n\n";
            int sayac = 0;

            foreach (KeyValuePair<string, double> item in liste)
            {
                if (sayac >= 5) break;

                string baslik = "Bilinmiyor";

                // Makalenin başlığını ID üzerinden buluyoruz.
                foreach (Makale m in TumMakaleler)
                {
                    if (m.Id == item.Key)
                    {
                        baslik = m.Title;
                        break;
                    }
                }

                mesaj += "ID: " + KisaltId(item.Key) + "\n";
                mesaj += "Puan: " + item.Value.ToString("0.00") + "\n";
                mesaj += "Başlık: " + baslik + "\n";
                mesaj += "-----------------------------\n";

                sayac++;
            }

            MessageBox.Show(mesaj, "Betweenness Analizi");
        }


        // Brandes algoritması ile Betweenness Centrality hesaplayan fonksiyonu burada yazdık.
        private Dictionary<string, double> BrandesAlgoritmasi(List<Makale> grafDugumleri)
        {
            Dictionary<string, double> CB = new Dictionary<string, double>(); // Her makalenin betweenness puanını burada topluyoruz.

            foreach (Makale m in grafDugumleri)
                CB[m.Id] = 0;

            // Her düğümü başlangıç kabul ederek işlem yapıyoruz.
            foreach (Makale s in grafDugumleri)
            {
                Stack<Makale> S = new Stack<Makale>(); // Geriye doğru hesaplama yaparken kullandığımız yığını tutuyoruz.
                Queue<Makale> Q = new Queue<Makale>();  // BFS sırasında sırayla gezilecek düğümleri tutuyoruz.

                // Önceki düğümleri ve yolları tutuyoruz.
                Dictionary<string, List<string>> oncekiler = new Dictionary<string, List<string>>();
                Dictionary<string, int> mesafe = new Dictionary<string, int>();
                Dictionary<string, double> yolSayisi = new Dictionary<string, double>();

                foreach (Makale m in grafDugumleri)
                {
                    oncekiler[m.Id] = new List<string>();
                    mesafe[m.Id] = -1;
                    yolSayisi[m.Id] = 0;
                }

                mesafe[s.Id] = 0;
                yolSayisi[s.Id] = 1;
                Q.Enqueue(s);

                // BFS ile en kısa yolları buluyoruz.
                while (Q.Count > 0)
                {
                    Makale v = Q.Dequeue();
                    S.Push(v);

                    foreach (Makale w in v.GidenOklar)
                    {
                        // İlk kez ulaşılıyorsa kuyruğa ekliyoruz.
                        if (mesafe[w.Id] == -1)
                        {
                            mesafe[w.Id] = mesafe[v.Id] + 1;
                            Q.Enqueue(w);
                        }

                        // En kısa yol ise sayısını artırıyoruz.
                        if (mesafe[w.Id] == mesafe[v.Id] + 1)
                        {
                            yolSayisi[w.Id] += yolSayisi[v.Id];
                            oncekiler[w.Id].Add(v.Id);
                        }
                    }
                }

                Dictionary<string, double> bagimlilik = new Dictionary<string, double>();
                foreach (Makale m in grafDugumleri) bagimlilik[m.Id] = 0;

                // En kısa yollar üzerinden katkıları dağıtıyoruz.
                while (S.Count > 0)
                {
                    Makale w = S.Pop();

                    foreach (string vId in oncekiler[w.Id])
                    {
                        if (yolSayisi[w.Id] > 0)
                            bagimlilik[vId] += (yolSayisi[vId] / yolSayisi[w.Id]) * (1 + bagimlilik[w.Id]);
                    }

                    // Başlangıç düğümü hariç betweenness ekleniyor.
                    if (w != s)
                        CB[w.Id] += bagimlilik[w.Id];
                }
            }

            return CB;
        }


        // Ekrandaki makalelere tıklama kısmını burada ayarlıyoruz.
        private void panelCizim_MouseClick(object sender, MouseEventArgs e)
        {
            // Ekranda görünen her makaleyi kontrol ediyoruz.
            foreach (Makale m in CizilecekMakaleler)
            {
                int farkX = Math.Abs(e.X - m.X);
                int farkY = Math.Abs(e.Y - m.Y);

                if (Math.Sqrt(farkX * farkX + farkY * farkY) < 40)
                {
                    GenisletVeHesapla(m, true);
                    return;
                }
            }
        }

        // H-index hesabı, H-core hesabı, Median hesabı kısmını burada yapıyoruz. 
        private void GenisletVeHesapla(Makale m, bool mesajGoster)
        {
            List<Makale> atifYapanlar = m.GelenOklar;

            // Atıf sayılarını burada tutuyoruz.
            List<int> puanlar = new List<int>();
            foreach (Makale a in atifYapanlar)
                puanlar.Add(a.GelenOklar.Count);

            // Atıf sayılarına göre büyükten küçüğe sıralıyoruz.
            puanlar.Sort();
            puanlar.Reverse();

            // H-index hesaplama kısmını burada yapıyoruz.
            int h = 0;
            for (int i = 0; i < puanlar.Count; i++)
            {
                if (puanlar[i] >= i + 1)
                    h = i + 1;
                else
                    break;
            }

            // H-core listesini oluşturuyoruz.
            List<Makale> siraliListe = new List<Makale>(atifYapanlar);
            siraliListe.Sort((x, y) => y.GelenOklar.Count - x.GelenOklar.Count);

            List<Makale> hCoreListesi = new List<Makale>();
            for (int i = 0; i < h && i < siraliListe.Count; i++)
                hCoreListesi.Add(siraliListe[i]);

            // Median hesaplama kısmını burada yapıyoruz.
            double median = 0;
            if (hCoreListesi.Count > 0)
            {
                List<int> corePuanlar = new List<int>();
                foreach (Makale c in hCoreListesi)
                    corePuanlar.Add(c.GelenOklar.Count);

                corePuanlar.Sort();
                int orta = corePuanlar.Count / 2;

                if (corePuanlar.Count % 2 == 1)
                    median = corePuanlar[orta];
                else
                    median = (corePuanlar[orta - 1] + corePuanlar[orta]) / 2.0;
            }

            if (mesajGoster)
            {
                MessageBox.Show(
                    "Makale: " + KisaltId(m.Id) +
                    "\nH-Index: " + h +
                    "\nH-Median: " + median,
                    "Analiz"
                );
            }

            // İşlemlerden sonra grafiğe ekleme kısmını burada yapıyoruz.
            bool degisimVar = false;

            if (!CizilecekMakaleler.Contains(m))
            {
                CizilecekMakaleler.Add(m);
                CakismaVarsaKaydir(m);
                degisimVar = true;
            }

            foreach (Makale core in hCoreListesi)
            {
                if (!CizilecekMakaleler.Contains(core))
                {
                    CizilecekMakaleler.Add(core);
                    CakismaVarsaKaydir(core);
                    degisimVar = true;
                }
            }

            if (degisimVar)
            {
                IstatistikleriGuncelle();
                panelCizim.Invalidate();
            }
        }


        // Grafiğe çizim işlemlerini burada yapıyoruz.
        private void panelCizim_Paint(object sender, PaintEventArgs e)
        {
            if (CizilecekMakaleler.Count == 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen kalemGri = new Pen(Color.DimGray, 2);
            kalemGri.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(6, 6);


            Pen kalemKirmizi = new Pen(Color.Red, 2);
            kalemKirmizi.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(6, 6);


            // Önce okları yanı bağlantıları çiziyoruz.
            foreach (Makale baslangic in CizilecekMakaleler)
            {
                foreach (Makale hedef in baslangic.GidenOklar)
                {
                    if (!CizilecekMakaleler.Contains(hedef))
                        continue;

                    Point bitis = KisaltilmisBitisNoktasi(baslangic.X, baslangic.Y, hedef.X, hedef.Y, 45);
                        
                    if (KCoreListesi.Contains(baslangic) && KCoreListesi.Contains(hedef))

                    {
                        g.DrawLine(kalemKirmizi, baslangic.X, baslangic.Y, bitis.X, bitis.Y);
                    }

                    else
                    {
                        g.DrawLine(kalemGri, baslangic.X, baslangic.Y, bitis.X, bitis.Y);
                    }

                }
            }                                   

            // Sonra daireleri yani düğümleri çiziyoruz.
            foreach (Makale m in CizilecekMakaleler)
            {
                Brush dolgu = Brushes.LightGreen;
                Pen cerceve = Pens.Black;
                int kalinlik = 1;

                if (KCoreListesi.Contains(m))
                {
                    dolgu = Brushes.MistyRose;
                    cerceve = Pens.Red;
                    kalinlik = 3;
                }

                g.FillEllipse(dolgu, m.X - 40, m.Y - 40, 80, 80);
                g.DrawEllipse(new Pen(cerceve.Color, kalinlik), m.X - 40, m.Y - 40, 80, 80);

                // Daire içine yazılacak yazıyı burada kodluyoruz.
                string yazi = m.GelenOklar.Count.ToString() + "\n" + KisaltId(m.Id);

                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                g.DrawString(yazi, new Font("Arial", 6, FontStyle.Bold), Brushes.Black, m.X, m.Y, format);

            }
        }


        // Sağ panelde istatistik bilgilerimizi güncellediğimiz kısmı burada kodluyoruz.
        private void IstatistikleriGuncelle()
        {
            if (CizilecekMakaleler.Count == 0)
            {
                lblToplamMakale.Text = "Toplam Makale: 0";
                lblToplamReferans.Text = "Toplam Referans: 0";
                lblEnCokAlnan.Text = "En Çok Atıf Alan Makale :\n-";
                lblEnCokVeren.Text = "En Çok Atıf Veren Makale :\n-";
                return;
            }

            int dugumSayisi = CizilecekMakaleler.Count;
            int kenarSayisi = 0;

            Makale enCokAlan = null;
            Makale enCokVeren = null;
            int maxGelen = -1;
            int maxGiden = -1;

            foreach (Makale m in CizilecekMakaleler)
            {
                int gelen = 0;
                int giden = 0;

                foreach (Makale x in m.GelenOklar)
                {
                    if (CizilecekMakaleler.Contains(x))
                    {
                        gelen++;
                        kenarSayisi++;
                    }
                }

                foreach (Makale x in m.GidenOklar)
                {
                    if (CizilecekMakaleler.Contains(x))
                        giden++;
                }

                if (gelen > maxGelen)
                {
                    maxGelen = gelen;
                    enCokAlan = m;
                }

                if (giden > maxGiden)
                {
                    maxGiden = giden;
                    enCokVeren = m;
                }
            }

            lblToplamMakale.Text = "Toplam Makale: " + dugumSayisi;
            lblToplamReferans.Text = "Toplam Referans: " + kenarSayisi;

            if (enCokAlan != null && maxGelen > 0)
            {
                lblEnCokAlnan.Text =
                    "En Çok Atıf Alan Makale :\n" + KisaltId(enCokAlan.Id) + "(" + maxGelen + ")";
            }       

            else
            {
                lblEnCokAlnan.Text = "En Çok Atıf Alan Makale :\n-";
            }

            if (enCokVeren != null && maxGiden > 0)
            {
                lblEnCokVeren.Text =
                    "En Çok Atıf Veren Makale :\n" + KisaltId(enCokVeren.Id) + "(" + maxGiden + ")";
            }

            else
            {
                lblEnCokVeren.Text = "En Çok Atıf Veren Makale :\n-";
            }

        }



        // Fareyle düğümlerin üzerine gelince çıkan bilgiler kısmını burada yapıyoruz.
        private void panelCizim_MouseMove(object sender, MouseEventArgs e)
        {
            foreach (Makale m in CizilecekMakaleler)
            {
                int farkX = Math.Abs(e.X - m.X);
                int farkY = Math.Abs(e.Y - m.Y);

                // Fare makalenin üzerindeyse çalışsın.
                if (farkX < 40 && farkY < 40)
                {
                    if (sonGosterilenMakale != m)
                    {
                        string yazarlar = "";

                        if (m.Authors != null && m.Authors.Count > 0)
                        {
                            foreach (string y in m.Authors)
                            {
                                if (yazarlar != "") yazarlar += ", ";
                                yazarlar += y;
                            }
                        }
                        else
                        {
                            yazarlar = "Bilinmiyor";
                        }

                        string mesaj =
                            "ID: " + KisaltId(m.Id) + "\n" +
                            "Başlık: " + m.Title + "\n" +
                            "Yazar: " + yazarlar + "\n" +
                            "Yıl: " + m.Year + "\n" +
                            "Gelen Atıf: " + m.GelenOklar.Count;

                        ipucuAraci.Show(mesaj, panelCizim, e.X + 20, e.Y + 20);
                        sonGosterilenMakale = m;
                    }
                    return;
                }
            }

            ipucuAraci.Hide(panelCizim);
            sonGosterilenMakale = null;
        }


        // Uzun ID'leri kısaltmak için kullanıyoruz.
        private string KisaltId(string uzunId)
        {
            if (uzunId == null || uzunId == "")
                return "";

            int index = uzunId.LastIndexOf('/');

            if (index != -1)
                return uzunId.Substring(index + 1);

            return uzunId;
        }


        // Düğümler üst üste gelirse biraz kaydırıyoruz.
        private void CakismaVarsaKaydir(Makale yeni)
        {
            bool tekrar = true;
            int deneme = 0;

            int sagSinir = panelCizim.Width - (panelMenu.Width + 50);
            int altSinir = panelCizim.Height - 120;

            while (tekrar && deneme < 100)
            {
                tekrar = false;

                foreach (Makale diger in CizilecekMakaleler)
                {
                    if (diger == yeni)
                        continue;

                    int farkX = yeni.X - diger.X;
                    int farkY = yeni.Y - diger.Y;

                    double mesafe = Math.Sqrt(farkX * farkX + farkY * farkY);

                    if (mesafe < 120)
                    {
                        yeni.X = yeni.X + rastgele.Next(-80, 80);
                        yeni.Y = yeni.Y + rastgele.Next(-80, 80);

                        // Bu kısımda ekranın dışına çıkmasını engelliyoruz.
                        if (yeni.X < 50) yeni.X = 50;
                        if (yeni.Y < 50) yeni.Y = 50;
                        if (yeni.X > sagSinir) yeni.X = sagSinir;
                        if (yeni.Y > altSinir) yeni.Y = altSinir;

                        tekrar = true;
                        break;
                    }
                }

                deneme++;
            }
        }

        // Okun ucu dairenin içine girmesin diye bitiş noktasını biraz geri alıyoruz.
        private Point KisaltilmisBitisNoktasi(int x1, int y1, int x2, int y2, int kisaltma)
        {
            int farkX = x2 - x1;
            int farkY = y2 - y1;

            double uzaklik = Math.Sqrt(farkX * farkX + farkY * farkY);

            if (uzaklik <= kisaltma || uzaklik == 0)
            {
                return new Point(x2, y2);
            }

            double oran = (uzaklik - kisaltma) / uzaklik;

            int yeniX = x1 + (int)(farkX * oran);
            int yeniY = y1 + (int)(farkY * oran);

            return new Point(yeniX, yeniY);
        }


        // Buton metodları burada bulunuyor.
        private void lblEnCokAlnan_Click(object sender, EventArgs e) { }
        private void lblEnCokVeren_Click(object sender, EventArgs e) { }
        private void btnKCore_Click_1(object sender, EventArgs e) { }
        private void lblToplamMakale_Click(object sender, EventArgs e) { }
        private void btnYukle_Click_1(object sender, EventArgs e){ }    
        private void labelBulVeCiz_Click(object sender, EventArgs e) { }       
        private void txtArama_TextChanged(object sender, EventArgs e) { }      
        private void btnAra_Click_1(object sender, EventArgs e) { }       
        private void labelKCore_Click(object sender, EventArgs e) { }      
        private void txtKDegeri_TextChanged(object sender, EventArgs e) { }      
        private void btnBetweenness_Click_1(object sender, EventArgs e) { }
        private void lblToplamReferans_Click(object sender, EventArgs e) { }       
        private void pictureBox1_Click(object sender, EventArgs e) { }
        
    }
}