namespace ProlabProje3Yeni
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelMenu = new Panel();
            pictureBox1 = new PictureBox();
            labelKCore = new Label();
            labelBulVeCiz = new Label();
            btnBetweenness = new Button();
            btnKCore = new Button();
            txtKDegeri = new TextBox();
            lblEnCokVeren = new Label();
            lblEnCokAlnan = new Label();
            lblToplamReferans = new Label();
            lblToplamMakale = new Label();
            btnAra = new Button();
            txtArama = new TextBox();
            btnYukle = new Button();
            panelCizim = new Panel();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Gray;
            panelMenu.Controls.Add(pictureBox1);
            panelMenu.Controls.Add(labelKCore);
            panelMenu.Controls.Add(labelBulVeCiz);
            panelMenu.Controls.Add(btnBetweenness);
            panelMenu.Controls.Add(btnKCore);
            panelMenu.Controls.Add(txtKDegeri);
            panelMenu.Controls.Add(lblEnCokVeren);
            panelMenu.Controls.Add(lblEnCokAlnan);
            panelMenu.Controls.Add(lblToplamReferans);
            panelMenu.Controls.Add(lblToplamMakale);
            panelMenu.Controls.Add(btnAra);
            panelMenu.Controls.Add(txtArama);
            panelMenu.Controls.Add(btnYukle);
            panelMenu.Dock = DockStyle.Right;
            panelMenu.Location = new Point(1589, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(250, 1175);
            panelMenu.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(41, 922);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(178, 174);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // labelKCore
            // 
            labelKCore.AutoSize = true;
            labelKCore.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelKCore.ForeColor = Color.White;
            labelKCore.Location = new Point(11, 355);
            labelKCore.Name = "labelKCore";
            labelKCore.Size = new Size(236, 20);
            labelKCore.TabIndex = 0;
            labelKCore.Text = "K-Core Analizi İçin Değer Giriniz :";
            labelKCore.Click += labelKCore_Click;
            // 
            // labelBulVeCiz
            // 
            labelBulVeCiz.Anchor = AnchorStyles.Top;
            labelBulVeCiz.AutoSize = true;
            labelBulVeCiz.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelBulVeCiz.ForeColor = Color.White;
            labelBulVeCiz.Location = new Point(31, 167);
            labelBulVeCiz.Name = "labelBulVeCiz";
            labelBulVeCiz.Size = new Size(188, 20);
            labelBulVeCiz.TabIndex = 0;
            labelBulVeCiz.Text = "Aranan Makale ID Giriniz :";
            labelBulVeCiz.Click += labelBulVeCiz_Click;
            // 
            // btnBetweenness
            // 
            btnBetweenness.BackColor = Color.DarkGreen;
            btnBetweenness.Cursor = Cursors.Hand;
            btnBetweenness.FlatAppearance.BorderSize = 2;
            btnBetweenness.FlatStyle = FlatStyle.Flat;
            btnBetweenness.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBetweenness.ForeColor = Color.White;
            btnBetweenness.Location = new Point(41, 567);
            btnBetweenness.Name = "btnBetweenness";
            btnBetweenness.Size = new Size(169, 58);
            btnBetweenness.TabIndex = 4;
            btnBetweenness.Text = "Betweenness Hesapla";
            btnBetweenness.UseVisualStyleBackColor = false;
            btnBetweenness.Click += btnBetweenness_Click_1;
            // 
            // btnKCore
            // 
            btnKCore.BackColor = Color.DarkGreen;
            btnKCore.Cursor = Cursors.Hand;
            btnKCore.FlatAppearance.BorderSize = 2;
            btnKCore.FlatStyle = FlatStyle.Flat;
            btnKCore.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKCore.ForeColor = Color.White;
            btnKCore.Location = new Point(41, 411);
            btnKCore.Name = "btnKCore";
            btnKCore.Size = new Size(167, 42);
            btnKCore.TabIndex = 0;
            btnKCore.Text = "K-Core Analizi Yap";
            btnKCore.UseVisualStyleBackColor = false;
            btnKCore.Click += btnKCore_Click_1;
            // 
            // txtKDegeri
            // 
            txtKDegeri.Location = new Point(99, 378);
            txtKDegeri.Name = "txtKDegeri";
            txtKDegeri.Size = new Size(59, 27);
            txtKDegeri.TabIndex = 0;
            txtKDegeri.TextChanged += txtKDegeri_TextChanged;
            // 
            // lblEnCokVeren
            // 
            lblEnCokVeren.AutoSize = true;
            lblEnCokVeren.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEnCokVeren.ForeColor = Color.WhiteSmoke;
            lblEnCokVeren.Location = new Point(41, 840);
            lblEnCokVeren.Name = "lblEnCokVeren";
            lblEnCokVeren.Size = new Size(194, 40);
            lblEnCokVeren.TabIndex = 0;
            lblEnCokVeren.Text = "En Çok Atıf Veren Makale : \r\n-\r\n";
            lblEnCokVeren.Click += lblEnCokVeren_Click;
            // 
            // lblEnCokAlnan
            // 
            lblEnCokAlnan.AutoSize = true;
            lblEnCokAlnan.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEnCokAlnan.ForeColor = Color.WhiteSmoke;
            lblEnCokAlnan.Location = new Point(41, 776);
            lblEnCokAlnan.Name = "lblEnCokAlnan";
            lblEnCokAlnan.Size = new Size(185, 40);
            lblEnCokAlnan.TabIndex = 0;
            lblEnCokAlnan.Text = "En Çok Atıf Alan Makale : \r\n-";
            lblEnCokAlnan.Click += lblEnCokAlnan_Click;
            // 
            // lblToplamReferans
            // 
            lblToplamReferans.AutoSize = true;
            lblToplamReferans.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamReferans.ForeColor = Color.WhiteSmoke;
            lblToplamReferans.Location = new Point(41, 726);
            lblToplamReferans.Name = "lblToplamReferans";
            lblToplamReferans.Size = new Size(138, 20);
            lblToplamReferans.TabIndex = 0;
            lblToplamReferans.Text = "Toplam Referans: 0";
            lblToplamReferans.Click += lblToplamReferans_Click;
            // 
            // lblToplamMakale
            // 
            lblToplamMakale.AutoSize = true;
            lblToplamMakale.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamMakale.ForeColor = Color.WhiteSmoke;
            lblToplamMakale.Location = new Point(41, 676);
            lblToplamMakale.Name = "lblToplamMakale";
            lblToplamMakale.Size = new Size(129, 20);
            lblToplamMakale.TabIndex = 3;
            lblToplamMakale.Text = "Toplam Makale: 0";
            lblToplamMakale.Click += lblToplamMakale_Click;
            // 
            // btnAra
            // 
            btnAra.Anchor = AnchorStyles.Top;
            btnAra.BackColor = Color.DarkGreen;
            btnAra.Cursor = Cursors.Hand;
            btnAra.FlatAppearance.BorderSize = 2;
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(68, 223);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(125, 41);
            btnAra.TabIndex = 2;
            btnAra.Text = "Bul ve Çiz";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click_1;
            // 
            // txtArama
            // 
            txtArama.Anchor = AnchorStyles.Top;
            txtArama.Location = new Point(31, 190);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(188, 27);
            txtArama.TabIndex = 1;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // btnYukle
            // 
            btnYukle.Anchor = AnchorStyles.Top;
            btnYukle.BackColor = Color.DarkGreen;
            btnYukle.Cursor = Cursors.Hand;
            btnYukle.FlatAppearance.BorderSize = 2;
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYukle.ForeColor = Color.White;
            btnYukle.Location = new Point(55, 44);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(151, 50);
            btnYukle.TabIndex = 0;
            btnYukle.Text = "Dosya Yükle";
            btnYukle.UseVisualStyleBackColor = false;
            btnYukle.Click += btnYukle_Click_1;
            // 
            // panelCizim
            // 
            panelCizim.BackColor = Color.WhiteSmoke;
            panelCizim.Dock = DockStyle.Fill;
            panelCizim.Location = new Point(0, 0);
            panelCizim.Name = "panelCizim";
            panelCizim.Size = new Size(1589, 1175);
            panelCizim.TabIndex = 1;
            panelCizim.Paint += panelCizim_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1839, 1175);
            Controls.Add(panelCizim);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "Form1";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelCizim;
        private Button btnYukle;
        private Button btnAra;
        private TextBox txtArama;
        private Label lblToplamReferans;
        private Label lblToplamMakale;
        private Label lblEnCokAlnan;
        private Label lblEnCokVeren;
        private Button btnKCore;
        private TextBox txtKDegeri;
        private Button btnBetweenness;
        private Label labelBulVeCiz;
        private Label labelKCore;
        private PictureBox pictureBox1;
    }
}
