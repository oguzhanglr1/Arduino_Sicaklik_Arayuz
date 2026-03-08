namespace Sıcaklık_1
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.cmbPortlar = new System.Windows.Forms.ComboBox();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.lblSicaklik = new System.Windows.Forms.Label();
            this.bsltBtn = new System.Windows.Forms.Button();
            this.drdrBtn = new System.Windows.Forms.Button();
            this.sfrlBtn = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.scklkNumeric = new System.Windows.Forms.NumericUpDown();
            this.scklkzamnLabel = new System.Windows.Forms.Label();
            this.VeriGonderBtn = new System.Windows.Forms.Button();
            this.zmnNumeric = new System.Windows.Forms.NumericUpDown();
            this.zoomOutBtn = new System.Windows.Forms.Button();
            this.veriText1 = new System.Windows.Forms.TextBox();
            this.farkLabel = new System.Windows.Forms.Label();
            this.ardnLabel = new System.Windows.Forms.Label();
            this.araTextBox = new System.Windows.Forms.TextBox();
            this.btnInterpolasyonYazdir = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.kayitSecimComboBox = new System.Windows.Forms.ComboBox();
            this.frkardnKaydenBtn = new System.Windows.Forms.Button();
            this.btnGrafikTemizle = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyalarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniİnoAçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hazırAçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.scklkNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zmnNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbPortlar
            // 
            this.cmbPortlar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbPortlar.FormattingEnabled = true;
            this.cmbPortlar.Location = new System.Drawing.Point(85, 57);
            this.cmbPortlar.Name = "cmbPortlar";
            this.cmbPortlar.Size = new System.Drawing.Size(121, 21);
            this.cmbPortlar.TabIndex = 0;
            // 
            // btnBaglan
            // 
            this.btnBaglan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBaglan.BackColor = System.Drawing.Color.OrangeRed;
            this.btnBaglan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaglan.FlatAppearance.BorderSize = 0;
            this.btnBaglan.Location = new System.Drawing.Point(237, 48);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(99, 36);
            this.btnBaglan.TabIndex = 1;
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.UseVisualStyleBackColor = false;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            // 
            // lblSicaklik
            // 
            this.lblSicaklik.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSicaklik.AutoSize = true;
            this.lblSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSicaklik.Location = new System.Drawing.Point(80, 18);
            this.lblSicaklik.Name = "lblSicaklik";
            this.lblSicaklik.Size = new System.Drawing.Size(127, 25);
            this.lblSicaklik.TabIndex = 2;
            this.lblSicaklik.Text = "Port Seçiniz";
            // 
            // bsltBtn
            // 
            this.bsltBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.bsltBtn.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.bsltBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bsltBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bsltBtn.Location = new System.Drawing.Point(393, 40);
            this.bsltBtn.Name = "bsltBtn";
            this.bsltBtn.Size = new System.Drawing.Size(142, 53);
            this.bsltBtn.TabIndex = 5;
            this.bsltBtn.Text = "Başlat";
            this.bsltBtn.UseVisualStyleBackColor = false;
            this.bsltBtn.Click += new System.EventHandler(this.bsltBtn_Click);
            // 
            // drdrBtn
            // 
            this.drdrBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.drdrBtn.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.drdrBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.drdrBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.drdrBtn.Location = new System.Drawing.Point(541, 40);
            this.drdrBtn.Name = "drdrBtn";
            this.drdrBtn.Size = new System.Drawing.Size(142, 53);
            this.drdrBtn.TabIndex = 6;
            this.drdrBtn.Text = "Durdur";
            this.drdrBtn.UseVisualStyleBackColor = false;
            this.drdrBtn.Click += new System.EventHandler(this.drdrBtn_Click);
            // 
            // sfrlBtn
            // 
            this.sfrlBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.sfrlBtn.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.sfrlBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sfrlBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.sfrlBtn.Location = new System.Drawing.Point(689, 40);
            this.sfrlBtn.Name = "sfrlBtn";
            this.sfrlBtn.Size = new System.Drawing.Size(142, 53);
            this.sfrlBtn.TabIndex = 7;
            this.sfrlBtn.Text = "Arduinoyu Sıfırla";
            this.sfrlBtn.UseVisualStyleBackColor = false;
            this.sfrlBtn.Click += new System.EventHandler(this.sfrlBtn_Click);
            // 
            // scklkNumeric
            // 
            this.scklkNumeric.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.scklkNumeric.Location = new System.Drawing.Point(93, 611);
            this.scklkNumeric.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.scklkNumeric.Name = "scklkNumeric";
            this.scklkNumeric.Size = new System.Drawing.Size(84, 20);
            this.scklkNumeric.TabIndex = 13;
            // 
            // scklkzamnLabel
            // 
            this.scklkzamnLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.scklkzamnLabel.AutoSize = true;
            this.scklkzamnLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.scklkzamnLabel.Location = new System.Drawing.Point(74, 563);
            this.scklkzamnLabel.Name = "scklkzamnLabel";
            this.scklkzamnLabel.Size = new System.Drawing.Size(305, 25);
            this.scklkzamnLabel.TabIndex = 12;
            this.scklkzamnLabel.Text = "Sıcaklığı  ve Süreyi Ayarlayınız";
            // 
            // VeriGonderBtn
            // 
            this.VeriGonderBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.VeriGonderBtn.BackColor = System.Drawing.Color.LightSteelBlue;
            this.VeriGonderBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.VeriGonderBtn.FlatAppearance.BorderSize = 0;
            this.VeriGonderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.VeriGonderBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.VeriGonderBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.VeriGonderBtn.Location = new System.Drawing.Point(353, 601);
            this.VeriGonderBtn.Name = "VeriGonderBtn";
            this.VeriGonderBtn.Size = new System.Drawing.Size(99, 36);
            this.VeriGonderBtn.TabIndex = 11;
            this.VeriGonderBtn.Text = "Gönder";
            this.VeriGonderBtn.UseVisualStyleBackColor = false;
            this.VeriGonderBtn.Click += new System.EventHandler(this.VeriGonderBtn_Click);
            // 
            // zmnNumeric
            // 
            this.zmnNumeric.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.zmnNumeric.Location = new System.Drawing.Point(214, 611);
            this.zmnNumeric.Maximum = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.zmnNumeric.Name = "zmnNumeric";
            this.zmnNumeric.Size = new System.Drawing.Size(84, 20);
            this.zmnNumeric.TabIndex = 16;
            // 
            // zoomOutBtn
            // 
            this.zoomOutBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.zoomOutBtn.BackColor = System.Drawing.Color.OrangeRed;
            this.zoomOutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.zoomOutBtn.FlatAppearance.BorderSize = 0;
            this.zoomOutBtn.Location = new System.Drawing.Point(1004, 470);
            this.zoomOutBtn.Name = "zoomOutBtn";
            this.zoomOutBtn.Size = new System.Drawing.Size(73, 66);
            this.zoomOutBtn.TabIndex = 19;
            this.zoomOutBtn.Text = "ZoomOut";
            this.zoomOutBtn.UseVisualStyleBackColor = false;
            // 
            // veriText1
            // 
            this.veriText1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.veriText1.Location = new System.Drawing.Point(93, 652);
            this.veriText1.Multiline = true;
            this.veriText1.Name = "veriText1";
            this.veriText1.ReadOnly = true;
            this.veriText1.Size = new System.Drawing.Size(222, 66);
            this.veriText1.TabIndex = 18;
            // 
            // farkLabel
            // 
            this.farkLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.farkLabel.AutoSize = true;
            this.farkLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.farkLabel.Location = new System.Drawing.Point(1004, 159);
            this.farkLabel.Name = "farkLabel";
            this.farkLabel.Size = new System.Drawing.Size(62, 25);
            this.farkLabel.TabIndex = 20;
            this.farkLabel.Text = "Fark :";
            // 
            // ardnLabel
            // 
            this.ardnLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ardnLabel.AutoSize = true;
            this.ardnLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.ardnLabel.Location = new System.Drawing.Point(1004, 226);
            this.ardnLabel.Name = "ardnLabel";
            this.ardnLabel.Size = new System.Drawing.Size(91, 25);
            this.ardnLabel.TabIndex = 21;
            this.ardnLabel.Text = "Arduino :";
            // 
            // araTextBox
            // 
            this.araTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.araTextBox.Location = new System.Drawing.Point(488, 652);
            this.araTextBox.Multiline = true;
            this.araTextBox.Name = "araTextBox";
            this.araTextBox.ReadOnly = true;
            this.araTextBox.Size = new System.Drawing.Size(222, 66);
            this.araTextBox.TabIndex = 22;
            this.araTextBox.Visible = false;
            // 
            // btnInterpolasyonYazdir
            // 
            this.btnInterpolasyonYazdir.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInterpolasyonYazdir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnInterpolasyonYazdir.Location = new System.Drawing.Point(753, 676);
            this.btnInterpolasyonYazdir.Name = "btnInterpolasyonYazdir";
            this.btnInterpolasyonYazdir.Size = new System.Drawing.Size(63, 41);
            this.btnInterpolasyonYazdir.TabIndex = 23;
            this.btnInterpolasyonYazdir.Text = "button1";
            this.btnInterpolasyonYazdir.UseVisualStyleBackColor = false;
            this.btnInterpolasyonYazdir.Visible = false;
            this.btnInterpolasyonYazdir.Click += new System.EventHandler(this.btnInterpolasyonYazdir_Click);
            // 
            // chart1
            // 
            this.chart1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.chart1.BackColor = System.Drawing.Color.Silver;
            chartArea2.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(33, 120);
            this.chart1.Name = "chart1";
            series3.BorderWidth = 3;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.IsValueShownAsLabel = true;
            series3.Legend = "Legend1";
            series3.Name = "Sıcaklık-Zaman";
            series4.BorderWidth = 2;
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Color = System.Drawing.Color.Green;
            series4.Legend = "Legend1";
            series4.Name = "ArduinoVerisi";
            this.chart1.Series.Add(series3);
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(965, 416);
            this.chart1.TabIndex = 17;
            this.chart1.Text = "chart1";
            // 
            // kayitSecimComboBox
            // 
            this.kayitSecimComboBox.FormattingEnabled = true;
            this.kayitSecimComboBox.Location = new System.Drawing.Point(488, 610);
            this.kayitSecimComboBox.Name = "kayitSecimComboBox";
            this.kayitSecimComboBox.Size = new System.Drawing.Size(109, 21);
            this.kayitSecimComboBox.TabIndex = 24;
            // 
            // frkardnKaydenBtn
            // 
            this.frkardnKaydenBtn.BackColor = System.Drawing.Color.DodgerBlue;
            this.frkardnKaydenBtn.FlatAppearance.BorderSize = 0;
            this.frkardnKaydenBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.frkardnKaydenBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.frkardnKaydenBtn.Location = new System.Drawing.Point(622, 600);
            this.frkardnKaydenBtn.Name = "frkardnKaydenBtn";
            this.frkardnKaydenBtn.Padding = new System.Windows.Forms.Padding(5);
            this.frkardnKaydenBtn.Size = new System.Drawing.Size(88, 37);
            this.frkardnKaydenBtn.TabIndex = 25;
            this.frkardnKaydenBtn.Text = "Kaydet";
            this.frkardnKaydenBtn.UseVisualStyleBackColor = false;
            this.frkardnKaydenBtn.Click += new System.EventHandler(this.frkardnKaydenBtn_Click);
            // 
            // btnGrafikTemizle
            // 
            this.btnGrafikTemizle.BackColor = System.Drawing.Color.PaleGreen;
            this.btnGrafikTemizle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGrafikTemizle.Location = new System.Drawing.Point(832, 542);
            this.btnGrafikTemizle.Name = "btnGrafikTemizle";
            this.btnGrafikTemizle.Size = new System.Drawing.Size(166, 58);
            this.btnGrafikTemizle.TabIndex = 26;
            this.btnGrafikTemizle.Text = "Grafiği Sıfırla";
            this.btnGrafikTemizle.UseVisualStyleBackColor = false;
            this.btnGrafikTemizle.Click += new System.EventHandler(this.btnGrafikTemizle_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyalarToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1178, 24);
            this.menuStrip1.TabIndex = 27;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyalarToolStripMenuItem
            // 
            this.dosyalarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniİnoAçToolStripMenuItem,
            this.hazırAçToolStripMenuItem});
            this.dosyalarToolStripMenuItem.Name = "dosyalarToolStripMenuItem";
            this.dosyalarToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.dosyalarToolStripMenuItem.Text = "Dosyalar";
            // 
            // yeniİnoAçToolStripMenuItem
            // 
            this.yeniİnoAçToolStripMenuItem.Name = "yeniİnoAçToolStripMenuItem";
            this.yeniİnoAçToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.yeniİnoAçToolStripMenuItem.Text = "Yeni İno Aç";
            this.yeniİnoAçToolStripMenuItem.Click += new System.EventHandler(this.yeniİnoAçToolStripMenuItem_Click_1);
            // 
            // hazırAçToolStripMenuItem
            // 
            this.hazırAçToolStripMenuItem.Name = "hazırAçToolStripMenuItem";
            this.hazırAçToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.hazırAçToolStripMenuItem.Text = "Hazır Aç";
            this.hazırAçToolStripMenuItem.Click += new System.EventHandler(this.hazırAçToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 802);
            this.Controls.Add(this.btnGrafikTemizle);
            this.Controls.Add(this.frkardnKaydenBtn);
            this.Controls.Add(this.kayitSecimComboBox);
            this.Controls.Add(this.btnInterpolasyonYazdir);
            this.Controls.Add(this.araTextBox);
            this.Controls.Add(this.ardnLabel);
            this.Controls.Add(this.farkLabel);
            this.Controls.Add(this.zoomOutBtn);
            this.Controls.Add(this.veriText1);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.zmnNumeric);
            this.Controls.Add(this.scklkNumeric);
            this.Controls.Add(this.scklkzamnLabel);
            this.Controls.Add(this.VeriGonderBtn);
            this.Controls.Add(this.sfrlBtn);
            this.Controls.Add(this.drdrBtn);
            this.Controls.Add(this.bsltBtn);
            this.Controls.Add(this.lblSicaklik);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.cmbPortlar);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Sıcaklık Arayüzü";
            ((System.ComponentModel.ISupportInitialize)(this.scklkNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zmnNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbPortlar;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Label lblSicaklik;
        private System.Windows.Forms.Button bsltBtn;
        private System.Windows.Forms.Button drdrBtn;
        private System.Windows.Forms.Button sfrlBtn;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.NumericUpDown scklkNumeric;
        private System.Windows.Forms.Label scklkzamnLabel;
        private System.Windows.Forms.Button VeriGonderBtn;
        private System.Windows.Forms.NumericUpDown zmnNumeric;
        private System.Windows.Forms.Button zoomOutBtn;
        private System.Windows.Forms.TextBox veriText1;
        private System.Windows.Forms.Label farkLabel;
        private System.Windows.Forms.Label ardnLabel;
        private System.Windows.Forms.TextBox araTextBox;
        private System.Windows.Forms.Button btnInterpolasyonYazdir;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ComboBox kayitSecimComboBox;
        private System.Windows.Forms.Button frkardnKaydenBtn;
        private System.Windows.Forms.Button btnGrafikTemizle;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyalarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yeniİnoAçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hazırAçToolStripMenuItem;
    }
}

