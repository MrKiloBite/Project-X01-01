namespace HaccamApp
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label_header = new System.Windows.Forms.Label();
            this.groupBox_mm = new System.Windows.Forms.GroupBox();
            this.groupBox_search = new System.Windows.Forms.GroupBox();
            this.button_search = new System.Windows.Forms.Button();
            this.button_idsearch = new System.Windows.Forms.Button();
            this.textBox_idsearch = new System.Windows.Forms.TextBox();
            this.groupBox_kayit = new System.Windows.Forms.GroupBox();
            this.button_delete = new System.Windows.Forms.Button();
            this.button_show = new System.Windows.Forms.Button();
            this.button_edit = new System.Windows.Forms.Button();
            this.button_addnew = new System.Windows.Forms.Button();
            this.groupBox_tablo = new System.Windows.Forms.GroupBox();
            this.button_listele = new System.Windows.Forms.Button();
            this.button_duzenle = new System.Windows.Forms.Button();
            this.label_showup1 = new System.Windows.Forms.Label();
            this.label_showup2 = new System.Windows.Forms.Label();
            this.groupBox_curr = new System.Windows.Forms.GroupBox();
            this.label_h_curr = new System.Windows.Forms.Label();
            this.label_curr2 = new System.Windows.Forms.Label();
            this.label_curr1 = new System.Windows.Forms.Label();
            this.label_w_curr = new System.Windows.Forms.Label();
            this.groupBox_prew = new System.Windows.Forms.GroupBox();
            this.label_pre2 = new System.Windows.Forms.Label();
            this.label_pre1 = new System.Windows.Forms.Label();
            this.label_h_pre = new System.Windows.Forms.Label();
            this.label_w_pre = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.groupBox_mm.SuspendLayout();
            this.groupBox_search.SuspendLayout();
            this.groupBox_kayit.SuspendLayout();
            this.groupBox_tablo.SuspendLayout();
            this.groupBox_curr.SuspendLayout();
            this.groupBox_prew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label_header);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(867, 43);
            this.panel1.TabIndex = 0;
            // 
            // label_header
            // 
            this.label_header.BackColor = System.Drawing.Color.SteelBlue;
            this.label_header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_header.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label_header.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_header.Location = new System.Drawing.Point(0, 0);
            this.label_header.Name = "label_header";
            this.label_header.Size = new System.Drawing.Size(867, 43);
            this.label_header.TabIndex = 1;
            this.label_header.Text = "MÜŞTERİLER";
            this.label_header.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_header.Click += new System.EventHandler(this.label1_Click);
            this.label_header.MouseEnter += new System.EventHandler(this.label_header_MouseEnter);
            this.label_header.MouseLeave += new System.EventHandler(this.label_header_MouseLeave);
            // 
            // groupBox_mm
            // 
            this.groupBox_mm.BackColor = System.Drawing.Color.DimGray;
            this.groupBox_mm.Controls.Add(this.groupBox_search);
            this.groupBox_mm.Controls.Add(this.groupBox_kayit);
            this.groupBox_mm.Controls.Add(this.groupBox_tablo);
            this.groupBox_mm.Controls.Add(this.label_showup1);
            this.groupBox_mm.Controls.Add(this.label_showup2);
            this.groupBox_mm.Controls.Add(this.groupBox_curr);
            this.groupBox_mm.Controls.Add(this.groupBox_prew);
            this.groupBox_mm.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox_mm.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupBox_mm.Location = new System.Drawing.Point(0, 457);
            this.groupBox_mm.Name = "groupBox_mm";
            this.groupBox_mm.Size = new System.Drawing.Size(867, 112);
            this.groupBox_mm.TabIndex = 1;
            this.groupBox_mm.TabStop = false;
            this.groupBox_mm.Text = "Menü";
            // 
            // groupBox_search
            // 
            this.groupBox_search.BackColor = System.Drawing.Color.Transparent;
            this.groupBox_search.Controls.Add(this.button_search);
            this.groupBox_search.Controls.Add(this.button_idsearch);
            this.groupBox_search.Controls.Add(this.textBox_idsearch);
            this.groupBox_search.Location = new System.Drawing.Point(387, 15);
            this.groupBox_search.Name = "groupBox_search";
            this.groupBox_search.Size = new System.Drawing.Size(273, 52);
            this.groupBox_search.TabIndex = 17;
            this.groupBox_search.TabStop = false;
            this.groupBox_search.Text = "Arama";
            // 
            // button_search
            // 
            this.button_search.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_search.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_search.FlatAppearance.BorderSize = 2;
            this.button_search.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_search.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_search.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_search.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_search.ForeColor = System.Drawing.Color.Black;
            this.button_search.Location = new System.Drawing.Point(6, 17);
            this.button_search.Name = "button_search";
            this.button_search.Size = new System.Drawing.Size(119, 29);
            this.button_search.TabIndex = 16;
            this.button_search.Text = "Detaylı Arama";
            this.button_search.UseVisualStyleBackColor = false;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // button_idsearch
            // 
            this.button_idsearch.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_idsearch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_idsearch.FlatAppearance.BorderSize = 2;
            this.button_idsearch.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_idsearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_idsearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_idsearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_idsearch.ForeColor = System.Drawing.Color.Black;
            this.button_idsearch.Location = new System.Drawing.Point(208, 17);
            this.button_idsearch.Name = "button_idsearch";
            this.button_idsearch.Size = new System.Drawing.Size(58, 29);
            this.button_idsearch.TabIndex = 4;
            this.button_idsearch.Text = "ID Ara";
            this.button_idsearch.UseVisualStyleBackColor = false;
            this.button_idsearch.Click += new System.EventHandler(this.button_idsearch_Click);
            // 
            // textBox_idsearch
            // 
            this.textBox_idsearch.ForeColor = System.Drawing.Color.Black;
            this.textBox_idsearch.Location = new System.Drawing.Point(131, 20);
            this.textBox_idsearch.Name = "textBox_idsearch";
            this.textBox_idsearch.Size = new System.Drawing.Size(71, 23);
            this.textBox_idsearch.TabIndex = 5;
            // 
            // groupBox_kayit
            // 
            this.groupBox_kayit.BackColor = System.Drawing.Color.Transparent;
            this.groupBox_kayit.Controls.Add(this.button_delete);
            this.groupBox_kayit.Controls.Add(this.button_show);
            this.groupBox_kayit.Controls.Add(this.button_edit);
            this.groupBox_kayit.Controls.Add(this.button_addnew);
            this.groupBox_kayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox_kayit.Location = new System.Drawing.Point(12, 15);
            this.groupBox_kayit.Name = "groupBox_kayit";
            this.groupBox_kayit.Size = new System.Drawing.Size(178, 91);
            this.groupBox_kayit.TabIndex = 15;
            this.groupBox_kayit.TabStop = false;
            this.groupBox_kayit.Text = "Kayıt";
            // 
            // button_delete
            // 
            this.button_delete.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_delete.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_delete.FlatAppearance.BorderSize = 2;
            this.button_delete.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_delete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_delete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_delete.ForeColor = System.Drawing.Color.Black;
            this.button_delete.Location = new System.Drawing.Point(92, 54);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(80, 31);
            this.button_delete.TabIndex = 3;
            this.button_delete.Text = "Sil";
            this.button_delete.UseVisualStyleBackColor = false;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // button_show
            // 
            this.button_show.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_show.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_show.FlatAppearance.BorderSize = 2;
            this.button_show.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_show.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_show.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_show.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_show.ForeColor = System.Drawing.Color.Black;
            this.button_show.Location = new System.Drawing.Point(92, 17);
            this.button_show.Name = "button_show";
            this.button_show.Size = new System.Drawing.Size(80, 31);
            this.button_show.TabIndex = 6;
            this.button_show.Text = "Görüntüle";
            this.button_show.UseVisualStyleBackColor = false;
            this.button_show.Click += new System.EventHandler(this.button_show_Click);
            // 
            // button_edit
            // 
            this.button_edit.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_edit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_edit.FlatAppearance.BorderSize = 2;
            this.button_edit.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_edit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_edit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_edit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_edit.ForeColor = System.Drawing.Color.Black;
            this.button_edit.Location = new System.Drawing.Point(6, 54);
            this.button_edit.Name = "button_edit";
            this.button_edit.Size = new System.Drawing.Size(80, 31);
            this.button_edit.TabIndex = 1;
            this.button_edit.Text = "Düzenle";
            this.button_edit.UseVisualStyleBackColor = false;
            this.button_edit.Click += new System.EventHandler(this.button_edit_Click);
            // 
            // button_addnew
            // 
            this.button_addnew.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_addnew.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_addnew.FlatAppearance.BorderSize = 2;
            this.button_addnew.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_addnew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_addnew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_addnew.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_addnew.ForeColor = System.Drawing.Color.Black;
            this.button_addnew.Location = new System.Drawing.Point(6, 17);
            this.button_addnew.Name = "button_addnew";
            this.button_addnew.Size = new System.Drawing.Size(80, 31);
            this.button_addnew.TabIndex = 0;
            this.button_addnew.Text = "Yeni Ekle";
            this.button_addnew.UseVisualStyleBackColor = false;
            this.button_addnew.Click += new System.EventHandler(this.button_addnew_Click);
            // 
            // groupBox_tablo
            // 
            this.groupBox_tablo.BackColor = System.Drawing.Color.Transparent;
            this.groupBox_tablo.Controls.Add(this.button_listele);
            this.groupBox_tablo.Controls.Add(this.button_duzenle);
            this.groupBox_tablo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox_tablo.Location = new System.Drawing.Point(199, 15);
            this.groupBox_tablo.Name = "groupBox_tablo";
            this.groupBox_tablo.Size = new System.Drawing.Size(178, 91);
            this.groupBox_tablo.TabIndex = 14;
            this.groupBox_tablo.TabStop = false;
            this.groupBox_tablo.Text = "Tablo";
            // 
            // button_listele
            // 
            this.button_listele.BackColor = System.Drawing.Color.MediumPurple;
            this.button_listele.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button_listele.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_listele.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_listele.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_listele.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_listele.ForeColor = System.Drawing.Color.Black;
            this.button_listele.Location = new System.Drawing.Point(6, 17);
            this.button_listele.Name = "button_listele";
            this.button_listele.Size = new System.Drawing.Size(80, 31);
            this.button_listele.TabIndex = 2;
            this.button_listele.Text = "Yenile";
            this.button_listele.UseVisualStyleBackColor = false;
            this.button_listele.Click += new System.EventHandler(this.button_listele_Click);
            // 
            // button_duzenle
            // 
            this.button_duzenle.BackColor = System.Drawing.Color.MediumPurple;
            this.button_duzenle.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button_duzenle.FlatAppearance.CheckedBackColor = System.Drawing.Color.SeaGreen;
            this.button_duzenle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSeaGreen;
            this.button_duzenle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.MediumSeaGreen;
            this.button_duzenle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_duzenle.ForeColor = System.Drawing.Color.Black;
            this.button_duzenle.Location = new System.Drawing.Point(92, 17);
            this.button_duzenle.Name = "button_duzenle";
            this.button_duzenle.Size = new System.Drawing.Size(80, 31);
            this.button_duzenle.TabIndex = 13;
            this.button_duzenle.Text = "Toparla";
            this.button_duzenle.UseVisualStyleBackColor = false;
            this.button_duzenle.Click += new System.EventHandler(this.button_duzenle_Click);
            // 
            // label_showup1
            // 
            this.label_showup1.AutoSize = true;
            this.label_showup1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_showup1.Location = new System.Drawing.Point(387, 86);
            this.label_showup1.Name = "label_showup1";
            this.label_showup1.Size = new System.Drawing.Size(109, 16);
            this.label_showup1.TabIndex = 12;
            this.label_showup1.Text = "Aktif Pencere =";
            // 
            // label_showup2
            // 
            this.label_showup2.AutoSize = true;
            this.label_showup2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_showup2.Location = new System.Drawing.Point(620, 86);
            this.label_showup2.Name = "label_showup2";
            this.label_showup2.Size = new System.Drawing.Size(123, 16);
            this.label_showup2.TabIndex = 11;
            this.label_showup2.Text = "Önceki Pencere =";
            // 
            // groupBox_curr
            // 
            this.groupBox_curr.Controls.Add(this.label_h_curr);
            this.groupBox_curr.Controls.Add(this.label_curr2);
            this.groupBox_curr.Controls.Add(this.label_curr1);
            this.groupBox_curr.Controls.Add(this.label_w_curr);
            this.groupBox_curr.Location = new System.Drawing.Point(502, 70);
            this.groupBox_curr.Name = "groupBox_curr";
            this.groupBox_curr.Size = new System.Drawing.Size(112, 39);
            this.groupBox_curr.TabIndex = 10;
            this.groupBox_curr.TabStop = false;
            // 
            // label_h_curr
            // 
            this.label_h_curr.AutoSize = true;
            this.label_h_curr.BackColor = System.Drawing.Color.Transparent;
            this.label_h_curr.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_h_curr.ForeColor = System.Drawing.Color.Gold;
            this.label_h_curr.Location = new System.Drawing.Point(71, 23);
            this.label_h_curr.Name = "label_h_curr";
            this.label_h_curr.Size = new System.Drawing.Size(37, 16);
            this.label_h_curr.TabIndex = 13;
            this.label_h_curr.Text = "16605";
            // 
            // label_curr2
            // 
            this.label_curr2.AutoSize = true;
            this.label_curr2.BackColor = System.Drawing.Color.Transparent;
            this.label_curr2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_curr2.ForeColor = System.Drawing.Color.Goldenrod;
            this.label_curr2.Location = new System.Drawing.Point(59, 10);
            this.label_curr2.Name = "label_curr2";
            this.label_curr2.Size = new System.Drawing.Size(51, 16);
            this.label_curr2.TabIndex = 12;
            this.label_curr2.Text = "Yükseklik";
            // 
            // label_curr1
            // 
            this.label_curr1.AutoSize = true;
            this.label_curr1.BackColor = System.Drawing.Color.Transparent;
            this.label_curr1.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_curr1.ForeColor = System.Drawing.Color.Goldenrod;
            this.label_curr1.Location = new System.Drawing.Point(3, 10);
            this.label_curr1.Name = "label_curr1";
            this.label_curr1.Size = new System.Drawing.Size(46, 16);
            this.label_curr1.TabIndex = 12;
            this.label_curr1.Text = "Genişlik";
            // 
            // label_w_curr
            // 
            this.label_w_curr.AutoSize = true;
            this.label_w_curr.BackColor = System.Drawing.Color.Transparent;
            this.label_w_curr.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_w_curr.ForeColor = System.Drawing.Color.Gold;
            this.label_w_curr.Location = new System.Drawing.Point(8, 23);
            this.label_w_curr.Name = "label_w_curr";
            this.label_w_curr.Size = new System.Drawing.Size(37, 16);
            this.label_w_curr.TabIndex = 8;
            this.label_w_curr.Text = "16605";
            // 
            // groupBox_prew
            // 
            this.groupBox_prew.BackColor = System.Drawing.Color.Transparent;
            this.groupBox_prew.Controls.Add(this.label_pre2);
            this.groupBox_prew.Controls.Add(this.label_pre1);
            this.groupBox_prew.Controls.Add(this.label_h_pre);
            this.groupBox_prew.Controls.Add(this.label_w_pre);
            this.groupBox_prew.Location = new System.Drawing.Point(749, 69);
            this.groupBox_prew.Name = "groupBox_prew";
            this.groupBox_prew.Size = new System.Drawing.Size(112, 39);
            this.groupBox_prew.TabIndex = 9;
            this.groupBox_prew.TabStop = false;
            // 
            // label_pre2
            // 
            this.label_pre2.AutoSize = true;
            this.label_pre2.BackColor = System.Drawing.Color.Transparent;
            this.label_pre2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_pre2.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label_pre2.Location = new System.Drawing.Point(59, 10);
            this.label_pre2.Name = "label_pre2";
            this.label_pre2.Size = new System.Drawing.Size(51, 16);
            this.label_pre2.TabIndex = 11;
            this.label_pre2.Text = "Yükseklik";
            // 
            // label_pre1
            // 
            this.label_pre1.AutoSize = true;
            this.label_pre1.BackColor = System.Drawing.Color.Transparent;
            this.label_pre1.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_pre1.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label_pre1.Location = new System.Drawing.Point(3, 10);
            this.label_pre1.Name = "label_pre1";
            this.label_pre1.Size = new System.Drawing.Size(46, 16);
            this.label_pre1.TabIndex = 10;
            this.label_pre1.Text = "Genişlik";
            // 
            // label_h_pre
            // 
            this.label_h_pre.AutoSize = true;
            this.label_h_pre.BackColor = System.Drawing.Color.Transparent;
            this.label_h_pre.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_h_pre.ForeColor = System.Drawing.Color.Turquoise;
            this.label_h_pre.Location = new System.Drawing.Point(71, 23);
            this.label_h_pre.Name = "label_h_pre";
            this.label_h_pre.Size = new System.Drawing.Size(37, 16);
            this.label_h_pre.TabIndex = 8;
            this.label_h_pre.Text = "15050";
            // 
            // label_w_pre
            // 
            this.label_w_pre.AutoSize = true;
            this.label_w_pre.BackColor = System.Drawing.Color.Transparent;
            this.label_w_pre.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label_w_pre.ForeColor = System.Drawing.Color.Turquoise;
            this.label_w_pre.Location = new System.Drawing.Point(8, 23);
            this.label_w_pre.Name = "label_w_pre";
            this.label_w_pre.Size = new System.Drawing.Size(37, 16);
            this.label_w_pre.TabIndex = 7;
            this.label_w_pre.Text = "15050";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LightGray;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 43);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 25;
            this.dataGridView1.Size = new System.Drawing.Size(867, 414);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.MouseEnter += new System.EventHandler(this.dataGridView1_MouseEnter);
            this.dataGridView1.MouseLeave += new System.EventHandler(this.dataGridView1_MouseLeave);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(867, 569);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox_mm);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(680, 250);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Veritabanı Görüntüleme (Müşteriler)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
            this.panel1.ResumeLayout(false);
            this.groupBox_mm.ResumeLayout(false);
            this.groupBox_mm.PerformLayout();
            this.groupBox_search.ResumeLayout(false);
            this.groupBox_search.PerformLayout();
            this.groupBox_kayit.ResumeLayout(false);
            this.groupBox_tablo.ResumeLayout(false);
            this.groupBox_curr.ResumeLayout(false);
            this.groupBox_curr.PerformLayout();
            this.groupBox_prew.ResumeLayout(false);
            this.groupBox_prew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label label_header;
        private GroupBox groupBox_mm;
        private TextBox textBox_idsearch;
        private Button button_idsearch;
        private Button button_delete;
        private Button button_listele;
        private Button button_edit;
        private Button button_addnew;
        public DataGridView dataGridView1;
        private Button button_show;
        private Label label_w_curr;
        private Label label_w_pre;
        private GroupBox groupBox_curr;
        private Label label_h_curr;
        private Label label_curr2;
        private Label label_curr1;
        private GroupBox groupBox_prew;
        private Label label_pre2;
        private Label label_pre1;
        private Label label_h_pre;
        private Label label_showup2;
        private Label label_showup1;
        private GroupBox groupBox_kayit;
        private GroupBox groupBox_tablo;
        private Button button_duzenle;
        private Button button_search;
        private GroupBox groupBox_search;
    }
}