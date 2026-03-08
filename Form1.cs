using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace Sıcaklık_1
{

    public partial class Form1 : Form
    {
        private List<float> sicaklikListesi = new List<float>();
        private int satirSayaci = 1;
        private SerialPort seriPort;
        List<(double zaman, double sicaklik)> HazirVeriler = new List<(double, double)>();
        private List<float> kaydedilecekArduinoVerileri = new List<float>();
        private List<float> kaydedilecekFarklar = new List<float>();
        const float referansGenislik = 1920f;
        const float referansYukseklik = 1080f;


        double sonX = 0;
        private Dictionary<Control, (Point, Size)> orijinalBoyutlar;
        public Form1()
        {
            InitializeComponent();
            chart1.MouseWheel += chart1_MouseWheel;
            PortlariListele();
            zoomOutBtn.Click += zoomOutBtn_Click;
            this.Resize += Form1_Resize;
            kayitSecimComboBox.Items.Add("Grafiği PNG olarak kaydet");
            kayitSecimComboBox.Items.Add("Verileri TXT olarak kaydet");
            kayitSecimComboBox.SelectedIndex = 0;


            orijinalBoyutlar = new Dictionary<Control, (Point, Size)>
            {
                { chart1, (chart1.Location, chart1.Size) },
                { lblSicaklik, (lblSicaklik.Location, lblSicaklik.Size) },
                { cmbPortlar, (cmbPortlar.Location, cmbPortlar.Size) },
                { btnBaglan, (btnBaglan.Location, btnBaglan.Size) },
                { bsltBtn, (bsltBtn.Location, bsltBtn.Size) },
                { drdrBtn, (drdrBtn.Location, drdrBtn.Size) },
                { sfrlBtn, (sfrlBtn.Location, sfrlBtn.Size) },
                { farkLabel, (farkLabel.Location, farkLabel.Size) },
                { ardnLabel, (ardnLabel.Location, ardnLabel.Size) },
                { zoomOutBtn, (zoomOutBtn.Location, zoomOutBtn.Size) },
                { scklkzamnLabel, (scklkzamnLabel.Location, scklkzamnLabel.Size) },
                { scklkNumeric, (scklkNumeric.Location, scklkNumeric.Size) },
                { zmnNumeric, (zmnNumeric.Location, zmnNumeric.Size) },
                { veriText1, (veriText1.Location, veriText1.Size) },
                { VeriGonderBtn, (VeriGonderBtn.Location, VeriGonderBtn.Size) },
                { frkardnKaydenBtn, (frkardnKaydenBtn.Location, frkardnKaydenBtn.Size) },
                { kayitSecimComboBox, (kayitSecimComboBox.Location, kayitSecimComboBox.Size) },
                { btnGrafikTemizle, (btnGrafikTemizle.Location, btnGrafikTemizle.Size) },
            };

            {
                // GRAFİK AYARLARI
                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Titles.Clear();
                chart1.Legends.Clear();

                // ChartArea ekle
                ChartArea area = new ChartArea("AnaAlan");
                chart1.ChartAreas.Add(area);

                // Arka plan ve çizgi ayarları
                chart1.BackColor = Color.White;
                area.BackColor = Color.White;
                chart1.BorderSkin.SkinStyle = BorderSkinStyle.None;
                chart1.BorderlineDashStyle = ChartDashStyle.Solid;

                // Eksen başlıkları
                area.AxisX.Title = "Zaman (Dakika)";
                area.AxisY.Title = "Sıcaklık (°C)";

                // Grid çizgileri
                area.AxisX.MajorGrid.LineColor = Color.LightGray;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;

                // Başlangıç değerleri
                area.AxisX.Minimum = 0;
                area.AxisY.Minimum = 0;

                // Otomatik maksimum değerler (veri geldikçe genişler)
                area.AxisX.Maximum = Double.NaN;
                area.AxisY.Maximum = Double.NaN;

                // Otomatik aralık
                area.AxisX.Interval = Double.NaN;
                area.AxisY.Interval = Double.NaN;
                area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
                area.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;

                // Zoom ayarları
                area.CursorX.IsUserEnabled = true;
                area.CursorX.IsUserSelectionEnabled = true;
                area.CursorY.IsUserEnabled = true;
                area.CursorY.IsUserSelectionEnabled = true;

                // GRAFİK SERİLERİ

                // 1. Seri - Hazır veriler
                Series verilerSerisi = new Series("Veriler");
                verilerSerisi.ChartType = SeriesChartType.Line;
                verilerSerisi.BorderWidth = 3;
                verilerSerisi.Color = Color.Red;
                verilerSerisi.MarkerStyle = MarkerStyle.Circle;
                verilerSerisi.MarkerSize = 6;
                verilerSerisi.MarkerColor = Color.Black;
                verilerSerisi.LegendText = "Hazır Veriler";
                verilerSerisi.Points.AddXY(0, 0); // Başlangıç noktası
                chart1.Series.Add(verilerSerisi);

                // 2. Seri - Arduino'dan gelen veriler
                Series arduinoSerisi = new Series("ArduinoVerisi");
                arduinoSerisi.ChartType = SeriesChartType.Line;
                arduinoSerisi.BorderWidth = 3;
                arduinoSerisi.Color = Color.Blue;
                arduinoSerisi.MarkerStyle = MarkerStyle.Diamond;
                arduinoSerisi.MarkerSize = 6;
                arduinoSerisi.MarkerColor = Color.DarkBlue;
                arduinoSerisi.LegendText = "Arduino Verisi";
                arduinoSerisi.Points.AddXY(0, 0); // Başlangıç noktası
                chart1.Series.Add(arduinoSerisi);

                // Başlık
                Title baslik = new Title();
                baslik.Text = "Zaman - Sıcaklık Grafiği";
                baslik.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                baslik.ForeColor = Color.DimGray;
                chart1.Titles.Add(baslik);

                // Legend (Açıklama kutusu)
                Legend legend = new Legend();
                legend.Docking = Docking.Top;
                chart1.Legends.Add(legend);


            }
        }
        private void SeriPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string gelenVeri = seriPort.ReadLine().Trim();

            if (float.TryParse(gelenVeri, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float deger))
            {
                sicaklikListesi.Add(deger);

                Invoke(new Action(() =>
                {
                    var arduinoSerisi = chart1.Series["ArduinoVerisi"];

                    // Eğer Arduino serisinde hiç nokta yoksa başlangıç noktası ekle
                    if (arduinoSerisi.Points.Count == 0)
                    {
                        arduinoSerisi.Points.AddXY(0, 0);
                        sonX = 0;
                    }

                    double xDegeri = sonX + 1;
                    arduinoSerisi.Points.AddXY(xDegeri, deger);
                    sonX = xDegeri;

                    // Tüm serilerdeki X ve Y noktalarını topla
                    var tumX = chart1.Series.SelectMany(s => s.Points).Select(p => p.XValue).ToList();
                    var tumY = chart1.Series.SelectMany(s => s.Points).Select(p => p.YValues[0]).ToList();

                    if (tumX.Count > 0 && tumY.Count > 0)
                    {
                        double xMin = Math.Floor(tumX.Min());
                        double xMax = Math.Ceiling(tumX.Max());
                        double yMin = Math.Floor(tumY.Min());
                        double yMax = Math.Ceiling(tumY.Max());

                        if (xMin > 0) xMin = 0;
                        if (yMin > 0) yMin = 0;

                        // Aralık çok küçükse genişlet (0 ile 1 arası gibi)
                        if (xMax == xMin) xMax = xMin + 1;
                        if (yMax == yMin) yMax = yMin + 1;

                        var area = chart1.ChartAreas[0];
                        area.AxisX.Minimum = xMin;
                        area.AxisX.Maximum = xMax;
                        area.AxisY.Minimum = yMin;
                        area.AxisY.Maximum = yMax;

                        // Interval ayarları
                        double xRange = xMax - xMin;
                        double yRange = yMax - yMin;

                        area.AxisX.Interval = Math.Max(1, Math.Round(xRange / 10));
                        double yInterval = Math.Max(0.25, Math.Round(yRange / 10, 2));
                        yInterval = Math.Round(yInterval / 0.25) * 0.25;
                        area.AxisY.Interval = yInterval;

                        area.AxisX.LabelStyle.Format = "0";
                        area.AxisY.LabelStyle.Format = "0.##";
                    }

                    var hazirVeriler = HazirVerileriAl();

                    if (hazirVeriler.Count >= 2)
                    {
                        if (hazirVeriler[0].zaman > 0)
                            hazirVeriler.Insert(0, ((double zaman, float sicaklik))(0.0, 0.0));

                        var ayniZamanNoktasi = hazirVeriler.FirstOrDefault(p => Math.Abs(p.zaman - xDegeri) < 0.0001);
                        double interpolasyon;

                        if (ayniZamanNoktasi != default)
                        {
                            interpolasyon = ayniZamanNoktasi.sicaklik;
                        }
                        else
                        {
                            var onceki = hazirVeriler.LastOrDefault(p => p.zaman <= xDegeri);
                            var sonraki = hazirVeriler.FirstOrDefault(p => p.zaman >= xDegeri);

                            if (sonraki.zaman == onceki.zaman)
                            {
                                interpolasyon = onceki.sicaklik;
                            }
                            else
                            {
                                double t1 = onceki.zaman;
                                double t2 = sonraki.zaman;
                                double s1 = onceki.sicaklik;
                                double s2 = sonraki.sicaklik;

                                double oran = (xDegeri - t1) / (t2 - t1);
                                interpolasyon = s1 + oran * (s2 - s1);
                            }
                        }

                        double fark = deger - interpolasyon;

                        farkLabel.Text = $"Fark: {fark:F2} °C";
                        ardnLabel.Text = $"Arduino: {deger:F2} °C";

                        kaydedilecekArduinoVerileri.Add(deger);
                        kaydedilecekFarklar.Add((float)fark);
                    }
                    else
                    {
                        ardnLabel.Text = $"Arduino: {deger:F2} °C";
                        farkLabel.Text = "Fark: ---";
                    }

                    chart1.ChartAreas[0].RecalculateAxesScale();
                }));
            }
        }


        private void btnBaglan_Click(object sender, EventArgs e)
        {
            if (seriPort == null || !seriPort.IsOpen)
            {
                string secilenPort = cmbPortlar.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(secilenPort))
                {
                    MessageBox.Show("Lütfen bir port seçin.");
                    return;
                }

                seriPort = new SerialPort(secilenPort, 9600);
                seriPort.DataReceived += SeriPort_DataReceived;

                try
                {
                    seriPort.Open();
                    btnBaglan.Text = "Bağlantıyı Kes";
                    btnBaglan.BackColor = Color.Red;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı hatası: " + ex.Message);
                }
            }
            else
            {
                try
                {
                    seriPort.Close();
                    btnBaglan.Text = "Bağlan";
                    btnBaglan.BackColor = Color.Green;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı kesme hatası: " + ex.Message);
                }
            }
        }
        private void bsltBtn_Click(object sender, EventArgs e)
        {
            if (seriPort != null && seriPort.IsOpen)
            {
                seriPort.Write("1"); // Başlat komutu
            }
            else
            {
                MessageBox.Show("Seri port bağlı değil.");
            }
        }
        private void drdrBtn_Click(object sender, EventArgs e)
        {
            if (seriPort != null && seriPort.IsOpen)
            {
                seriPort.Write("0"); // Durdur komutu
            }
            else
            {
                MessageBox.Show("Seri port bağlı değil.");
            }
        }
        private void sfrlBtn_Click(object sender, EventArgs e)
        {
            if (seriPort != null && seriPort.IsOpen)
            {
                seriPort.Write("0");

                seriPort.DiscardInBuffer();
                seriPort.DiscardOutBuffer();
                chart1.Series["ArduinoVerisi"].Points.Clear();
                sonX = 0;
                // sncTextBox ve sncChart ile ilgili temizleme kodları kaldırıldı.

                satirSayaci = 1;
            }
            else
            {
                MessageBox.Show("Seri port bağlı değil.");
            }
        }
        private void VeriGonderBtn_Click(object sender, EventArgs e)
        {
            double y = (double)scklkNumeric.Value;
            double x = (double)zmnNumeric.Value;

            if (x > sonX)
            {
                chart1.Series["Veriler"].Points.AddXY(x, y);
                sonX = x; // Güncelle
                ResetZoomToData();

                // TextBox'a ekle
                veriText1.AppendText($"Sıcaklık = {y}, Dakika = {x}{Environment.NewLine}");
                zmnNumeric.Value = 0;
                scklkNumeric.Value = 0;
            }
            else
            {
                MessageBox.Show("Yeni X değeri, önceki değerden küçük olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void zoomOutBtn_Click(object sender, EventArgs e)
        {
            var area = chart1.ChartAreas[0];

            // X ve Y ekseninde zoomu sıfırla
            area.AxisX.ScaleView.ZoomReset(0);
            area.AxisY.ScaleView.ZoomReset(0);

            // Gerekirse eksenleri yeniden hesapla (ekstra güvence)
            chart1.ChartAreas[0].RecalculateAxesScale();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (seriPort != null)
            {
                seriPort.DataReceived -= SeriPort_DataReceived;
                if (seriPort.IsOpen)
                    seriPort.Close();
                seriPort.Dispose();
            }
        } //formun kapandığı senaryo
        private void btnInterpolasyonYazdir_Click(object sender, EventArgs e)
        {
            HazirVerileriAraDegerlerleGoster();
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            float genislikKatsayisi = this.Width / referansGenislik;
            float yukseklikKatsayisi = this.Height / referansYukseklik;

            void Ayarla(Control ctrl, int x, int y, int w, int h)
            {
                ctrl.Location = new Point((int)(x * genislikKatsayisi), (int)(y * yukseklikKatsayisi));
                ctrl.Size = new Size((int)(w * genislikKatsayisi), (int)(h * yukseklikKatsayisi));
            }

            Ayarla(chart1, 120, 180, 1500, 540);
            Ayarla(lblSicaklik, 167, 62, 1431, 540);
            Ayarla(cmbPortlar, 172, 121, 168, 24);
            Ayarla(btnBaglan, 374, 91, 136, 57);
            Ayarla(bsltBtn, 550, 91, 174, 66);
            Ayarla(drdrBtn, 750, 91, 174, 66);
            Ayarla(sfrlBtn, 950, 91, 174, 66);
            Ayarla(farkLabel, 1625, 212, 90, 33);
            Ayarla(ardnLabel, 1625, 279, 131, 33);
            Ayarla(zoomOutBtn, 1630, 672, 63, 57);
            Ayarla(scklkzamnLabel, 167, 745, 413, 33);
            Ayarla(scklkNumeric, 173, 793, 98, 22);
            Ayarla(zmnNumeric, 307, 793, 101, 22);
            Ayarla(veriText1, 173, 821, 255, 90);
            Ayarla(VeriGonderBtn, 446, 783, 134, 65);
            Ayarla(kayitSecimComboBox, 623, 793, 126, 37);
            Ayarla(frkardnKaydenBtn, 773, 793, 120, 60);
            Ayarla(btnGrafikTemizle, 1502, 723, 120, 60);
        } // Tam Ekran ve Diğer ekran çözünürlüklerine uyum kısmı
        private List<(double zaman, float sicaklik)> HazirVerileriAl()
        {
            var liste = new List<(double, float)>();
            var satirlar = veriText1.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var satir in satirlar)
            {
                try
                {
                    var parcala = satir.Split(',');

                    if (parcala.Length == 2)
                    {
                        var sicaklikStr = parcala[0].Trim();  // "Sıcaklık = 50"
                        var dakikaStr = parcala[1].Trim();    // "Dakika = 50"

                        var sicaklikParca = sicaklikStr.Split('=');
                        var dakikaParca = dakikaStr.Split('=');

                        if (sicaklikParca.Length == 2 && dakikaParca.Length == 2)
                        {
                            if (float.TryParse(sicaklikParca[1].Trim(), out float sicaklik) &&
                                double.TryParse(dakikaParca[1].Trim(), out double zaman))
                            {
                                liste.Add((zaman, sicaklik));
                            }
                        }
                    }
                }
                catch
                {
                    // İstersen hata logu ekle
                }
            }
            return liste;
        }
        private void HazirVerileriAraDegerlerleGoster()
        {
            var hazirVeriler = HazirVerileriAl()
                .OrderBy(v => v.zaman)
                .ToList();

            if (hazirVeriler.Count < 2)
            {
                araTextBox.Text = "En az 2 hazır veri olmalı.";
                return;
            }

            // 0,0’dan başlasın istiyorsak başa ekleyelim
            if (hazirVeriler[0].zaman > 0)
            {
                hazirVeriler.Insert(0, ((double zaman, float sicaklik))(0.0, 0.0));
            }

            double adim = 1; // 1 dakikalık adımlarla ara değerler

            araTextBox.Clear();

            for (int i = 0; i < hazirVeriler.Count - 1; i++)
            {
                double t1 = hazirVeriler[i].zaman;
                double t2 = hazirVeriler[i + 1].zaman;
                double s1 = hazirVeriler[i].sicaklik;
                double s2 = hazirVeriler[i + 1].sicaklik;

                for (double t = t1; t < t2; t += adim)
                {
                    double oran = (t - t1) / (t2 - t1);
                    double interpolasyon = s1 + oran * (s2 - s1);

                    araTextBox.AppendText($"Zaman: {t:F2} dk  ->  Ara Sıcaklık: {interpolasyon:F2} °C\r\n");
                }
            }

            // Son değeri de ekle
            var son = hazirVeriler.Last();
            araTextBox.AppendText($"Zaman: {son.zaman:F2} dk  ->  Sıcaklık: {son.sicaklik:F2} °C\r\n");
        }
        private void PortlariListele()
        {
            string[] portlar = SerialPort.GetPortNames();
            cmbPortlar.Items.Clear();
            cmbPortlar.Items.AddRange(portlar);

            if (cmbPortlar.Items.Count > 0)
                cmbPortlar.SelectedIndex = 0;
        }
        private void frkardnKaydenBtn_Click(object sender, EventArgs e)
        {
            string secim = kayitSecimComboBox.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secim))
            {
                MessageBox.Show("Lütfen bir kayıt türü seçin.");
                return;
            }

            if (secim.Contains("PNG"))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PNG Görseli|*.png";
                sfd.Title = "Grafiği Kaydet";
                sfd.FileName = "Grafik.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    chart1.SaveImage(sfd.FileName, ChartImageFormat.Png);
                    MessageBox.Show("Grafik başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (secim.Contains("TXT"))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Metin Dosyası|*.txt";
                sfd.Title = "Verileri Kaydet";
                sfd.FileName = "ArduinoFarkVerileri.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            sw.WriteLine("Zaman (sn)\tArduino (°C)\tFark (°C)");
                            for (int i = 0; i < kaydedilecekArduinoVerileri.Count; i++)
                            {
                                string satir = $"{i + 1}          \t{kaydedilecekArduinoVerileri[i]:F2}        \t{kaydedilecekFarklar[i]:F2}";
                                sw.WriteLine(satir);
                            }
                        }

                        MessageBox.Show("Veriler başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnGrafikTemizle_Click(object sender, EventArgs e)
        {
            if (seriPort != null && seriPort.IsOpen)
            {
                seriPort.Write("0");
                seriPort.DiscardInBuffer();
                seriPort.DiscardOutBuffer();
            }

            // Veri listelerini temizle
            kaydedilecekArduinoVerileri.Clear();
            kaydedilecekFarklar.Clear();
            HazirVeriler.Clear();

            // Grafik üzerindeki tüm noktaları temizle
            foreach (var series in chart1.Series)
            {
                series.Points.Clear();
            }

            // Hazır veriler serisi için 0,0 noktasını ekle (grafikte görünmesi için)
            var verilerSerisi = chart1.Series["Veriler"];
            verilerSerisi.Points.AddXY(0, 0);

            // Textbox’ları temizle
            veriText1.Clear();
            araTextBox.Clear();

            // Sayaç ve değişkenleri sıfırla
            sonX = 0;
            satirSayaci = 1;

            // Eksen ayarlarını sıfırla ve 0’dan başlayacak şekilde ayarla
            var area = chart1.ChartAreas[0];
            area.AxisX.Minimum = 0;
            area.AxisX.Maximum = 10; // Başlangıçta biraz geniş bırak (sonra veri geldikçe genişler)
            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = 10;

            // Aralıkları da uygun ayarla
            area.AxisX.Interval = 1;
            area.AxisY.Interval = 1;

            // Zoom ve view resetle
            area.AxisX.ScaleView.ZoomReset();
            area.AxisY.ScaleView.ZoomReset();

            // Grafiği yeniden çiz
            chart1.Invalidate();
        }

        private void yeniİnoAçToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Geçici klasör yolu
                string klasorYolu = Path.GetTempPath();

                // Benzersiz dosya adı oluştur
                string dosyaAdi;
                string inoDosyaYolu;
                int sayac = 1;

                do
                {
                    dosyaAdi = $"YeniDosya_{sayac}.ino";
                    inoDosyaYolu = Path.Combine(klasorYolu, dosyaAdi);
                    sayac++;
                }
                while (File.Exists(inoDosyaYolu)); // Aynı adla dosya varsa bir sonrakini dene

                // Arduino kodunu yaz
                File.WriteAllText(inoDosyaYolu,
        @"
bool veriGonder = false; 
void setup() {
  
}

void loop() {
    if (Serial.available()) {
        char komut = Serial.read();
        if (komut == '1') {
            veriGonder = true;
        } else if (komut == '0') {
            veriGonder = false;
        }
    }
    if (veriGonder) {
        //Döngüyü buraya yazın
    }
}");

                // Arduino IDE varsayılan olarak dosyayı açacaktır
                System.Diagnostics.Process.Start(inoDosyaYolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void hazırAçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSecici = new OpenFileDialog();
            dosyaSecici.Filter = "Arduino Dosyaları (*.ino)|*.ino";
            dosyaSecici.Title = "Bir .ino dosyası seçin";

            if (dosyaSecici.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Diagnostics.Process.Start(dosyaSecici.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılamadı: " + ex.Message);
                }
            }
        }

        private void ResetZoomToData()
        {
            var area = chart1.ChartAreas[0];

            List<double> allX = new List<double>();
            List<double> allY = new List<double>();

            foreach (var series in chart1.Series)
            {
                foreach (var point in series.Points)
                {
                    allX.Add(point.XValue);
                    allY.Add(point.YValues[0]);
                }
            }

            if (allX.Count == 0 || allY.Count == 0) return;

            double xMin = Math.Floor(allX.Min());
            double xMax = Math.Ceiling(allX.Max());
            double yMin = Math.Floor(allY.Min());
            double yMax = Math.Ceiling(allY.Max());

            if (xMin > 0) xMin = 0;
            if (yMin > 0) yMin = 0;

            area.AxisX.Minimum = xMin;
            area.AxisX.Maximum = xMax;
            area.AxisY.Minimum = yMin;
            area.AxisY.Maximum = yMax;

            // Interval hesaplamaları (önceki gibi)
            double xRange = xMax - xMin;
            double yRange = yMax - yMin;

            area.AxisX.Interval = Math.Max(1, Math.Round(xRange / 10));
            double yInterval = Math.Max(0.25, Math.Round(yRange / 10, 2));
            yInterval = Math.Round(yInterval / 0.25) * 0.25;
            area.AxisY.Interval = yInterval;

            area.AxisX.ScaleView.ZoomReset();
            area.AxisY.ScaleView.ZoomReset();
        } //Zoom Ayarları
        private void FixAxisIntervals(ChartArea area)
        {
            double xRange = area.AxisX.ScaleView.IsZoomed
                ? area.AxisX.ScaleView.ViewMaximum - area.AxisX.ScaleView.ViewMinimum
                : area.AxisX.Maximum - area.AxisX.Minimum;

            double yRange = area.AxisY.ScaleView.IsZoomed
                ? area.AxisY.ScaleView.ViewMaximum - area.AxisY.ScaleView.ViewMinimum
                : area.AxisY.Maximum - area.AxisY.Minimum;

            // Y eksenindeki minimum aralık
            double minYRange = 5;

            if (area.AxisY.ScaleView.IsZoomed && yRange < minYRange)
            {
                // Aralık çok küçük, sınırla
                double center = (area.AxisY.ScaleView.ViewMaximum + area.AxisY.ScaleView.ViewMinimum) / 2;
                area.AxisY.ScaleView.Zoom(center - minYRange / 2, center + minYRange / 2);
                yRange = minYRange;
            }

            // X ekseni tam sayı aralık ve etiketler kesin tam sayı
            double xInterval = Math.Max(1, Math.Round(xRange / 10));
            area.AxisX.Interval = xInterval;
            area.AxisX.LabelStyle.Format = "0";  // **Burada ondalığı kaldırıyoruz**

            // Y ekseni 0.25 katları ve max 2 basamak
            double yInterval = Math.Max(0.25, Math.Round(yRange / 10, 2));
            yInterval = Math.Round(yInterval / 0.25) * 0.25;
            yInterval = Math.Round(yInterval, 2);
            area.AxisY.Interval = yInterval;

            // Y ekseni ondalık formatı koru
            area.AxisY.LabelStyle.Format = "0.##";
        } //Grafik Ayarları
        private void chart1_MouseWheel(object sender, MouseEventArgs e)
        {
            var area = chart1.ChartAreas[0];

            double zoomRatio = 0.2; // %20 zoom
            double minXRange = 1.0;
            double minYRange = 0.25;

            try
            {
                double xMin = area.AxisX.ScaleView.IsZoomed ? area.AxisX.ScaleView.ViewMinimum : area.AxisX.Minimum;
                double xMax = area.AxisX.ScaleView.IsZoomed ? area.AxisX.ScaleView.ViewMaximum : area.AxisX.Maximum;
                double yMin = area.AxisY.ScaleView.IsZoomed ? area.AxisY.ScaleView.ViewMinimum : area.AxisY.Minimum;
                double yMax = area.AxisY.ScaleView.IsZoomed ? area.AxisY.ScaleView.ViewMaximum : area.AxisY.Maximum;

                double xRange = xMax - xMin;
                double yRange = yMax - yMin;

                double xCenter = area.AxisX.PixelPositionToValue(e.Location.X);
                double yCenter = area.AxisY.PixelPositionToValue(e.Location.Y);

                if (e.Delta > 0) // Zoom in
                {
                    if (xRange <= minXRange && yRange <= minYRange)
                        return;

                    double newXRange = Math.Max(xRange * (1 - zoomRatio), minXRange);
                    double newYRange = Math.Max(yRange * (1 - zoomRatio), minYRange);

                    double xStart = xCenter - newXRange / 2;
                    double xEnd = xCenter + newXRange / 2;

                    double yStart = yCenter - newYRange / 2;
                    double yEnd = yCenter + newYRange / 2;

                    // Scroll bar'ları kapat
                    area.AxisX.ScrollBar.Enabled = false;
                    area.AxisY.ScrollBar.Enabled = false;

                    area.AxisX.ScaleView.Zoom(xStart, xEnd);
                    area.AxisY.ScaleView.Zoom(yStart, yEnd);
                }
                else if (e.Delta < 0) // Zoom reset
                {
                    ResetZoomToData();
                }
            }
            catch
            {
                // Hataları yut
            }

            FixAxisIntervals(area);
        }
    }
}