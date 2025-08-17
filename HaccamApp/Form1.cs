namespace HaccamApp
{
    public partial class Form1 : Form
    {
        private Size gpSize, originalIdSearchSize, originalAddNewSize, originalListeleSize, originalEditSize, originalShowSize, originalDeleteSize, originalTextBoxSize;
        private Point originalAddNewLocation, originalListeleLocation, originalEditLocation, originalShowLocation, originalDeleteLocation, originalTextBoxLocation, originalIdSearchLocation;
        private bool isChanged = false, onFigger = false, alreadyActive = false;
        private int currentWidth, previousWidth, currentHeight, previousHeight;
        public Form1()
        {//+constructor+//
            InitializeComponent();
            FormElements.InitializeTimer(this);
            currentWidth = previousWidth = this.Width;
            currentHeight = previousHeight = this.Height;
            List(0);
        }//-constructor-//
        private void Form1_Load(object sender, EventArgs e){
            StoreOriginalLocationsAndSizes();
            SetWindowDataDullTexts();
            ShowWindowDataExtended(false);
            FormElements.EffectStart(this);
        }//-void-//
        private void SetWindowDataDullTexts(){
            label_w_pre.Text = "000";
            label_w_curr.Text = currentWidth.ToString();
            label_h_pre.Text = "000";
            label_h_curr.Text = currentHeight.ToString();
        }//-void-//
        private void StoreOriginalLocationsAndSizes(){
            gpSize = groupBox_mm.Size;
            originalIdSearchSize = button_idsearch.Size;
            originalAddNewSize = button_addnew.Size;
            originalListeleSize = button_listele.Size;
            originalEditSize = button_edit.Size;
            originalShowSize = button_show.Size;
            originalDeleteSize = button_delete.Size;
            originalTextBoxSize = textBox_idsearch.Size;
            originalIdSearchSize = button_idsearch.Size;
            originalAddNewLocation = button_addnew.Location;
            originalListeleLocation = button_listele.Location;
            originalEditLocation = button_edit.Location;
            originalShowLocation = button_show.Location;
            originalDeleteLocation = button_delete.Location;
            originalTextBoxLocation = textBox_idsearch.Location;
            originalIdSearchLocation = button_idsearch.Location;
        }//-void-//

        private void button_addnew_Click(object sender, EventArgs e){
            Globals.order = 0;
            OpenControlForm();
        }//-void-//

        private void OpenControlForm(int? id = null){
            frmControl frmKontrol = new frmControl(id);
            frmKontrol.ShowDialog();
            if (frmKontrol.info_created == true) List(0);
        }//-void-//

        private void button_duzenle_Click(object sender, EventArgs e){TabloDuzenle();}//-void-//

        private void button_search_Click(object sender, EventArgs e){
            MUSTERI_ARA m_ara = new MUSTERI_ARA(); 
            m_ara.ShowDialog();
            //string sql = "SELECT * FROM MUSTERI WHERE LOWER(AD) = '"+ad+"' ";
            string sql = $"SELECT* FROM MUSTERI WHERE AKTIF = '{(int)Globals.SQL_AKTIF}' ";
            dataGridView1.DataSource = CRUD.Listem(sql);
        }//-void-//

        private void Fill(){
            try{
                int aktifID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value.ToString());
                frmControl frmKontrol = new frmControl(aktifID);
                SetFormDataFromGrid(frmKontrol);
                frmKontrol.ShowDialog();
                if (frmKontrol.info_created == true) List(0);
            }//-try-//
            catch (Exception ex) { MessageBox.Show("Hata! \r\n"+ex.Message,"Veritabaný Hatasý!",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }//-void-//

        private void SetFormDataFromGrid(frmControl frmKontrol)
        {
            DataGridViewRow selectedRow = dataGridView1.CurrentRow;
            frmKontrol.label_id.Text = selectedRow.Cells["ID"].Value.ToString();
            frmKontrol.textBox_ad.Text = selectedRow.Cells["AD"].Value.ToString();
            frmKontrol.textBox_soyad.Text = selectedRow.Cells["SOYAD"].Value.ToString();
            frmKontrol.comboBox_musterituru.SelectedItem = selectedRow.Cells["MUSTERI_TURU"].Value.ToString();
            frmKontrol.textBox_hesap.Text = selectedRow.Cells["HESAP"].Value.ToString();
            frmKontrol.dateTimePicker_sonsatinalma.Value = Convert.ToDateTime(selectedRow.Cells["SON_SATIN_ALMA"].Value);
            frmKontrol.comboBox_acenta.SelectedItem = selectedRow.Cells["ACENTA"].Value.ToString();
            frmKontrol.textBox_depozit.Text = selectedRow.Cells["DEPOZITO"].Value.ToString();
            frmKontrol.dob_object.Value = Convert.ToDateTime(selectedRow.Cells["DOGUM_TARIHI"].Value);
            frmKontrol.textBox_phone.Text = selectedRow.Cells["TELEFON"].Value.ToString();
            frmKontrol.textBox_eposta.Text = selectedRow.Cells["EPOSTA"].Value.ToString();
            frmKontrol.textBox_adres_daire.Text = selectedRow.Cells["ADRES_DAIRE"].Value.ToString();
            frmKontrol.textBox_meds.Text = selectedRow.Cells["ADRES_SOKAK"].Value.ToString();
            frmKontrol.textBox_adres_mahalle.Text = selectedRow.Cells["ADRES_MAHALLE"].Value.ToString();
            frmKontrol.textBox_adres_ilce.Text = selectedRow.Cells["ADRES_ILCE"].Value.ToString();
            frmKontrol.textBox_adres_sehir.Text = selectedRow.Cells["ADRES_SEHIR"].Value.ToString();
            frmKontrol.textBox_adres_bolge.Text = selectedRow.Cells["ADRES_BOLGE"].Value.ToString();
            frmKontrol.comboBox_adres_ulke.SelectedItem = selectedRow.Cells["ADRES_ULKE"].Value.ToString();
            frmKontrol.textBox_notes.Text = selectedRow.Cells["NOTLAR"].Value.ToString();
            frmKontrol.label_kayittarihi.Text = selectedRow.Cells["KAYIT_TARIHI"].Value.ToString();
            // Set the value for checkBox_aktif
            frmKontrol.checkBox_aktif.Checked = Convert.ToBoolean(selectedRow.Cells["AKTIF"].Value);
            string gender = selectedRow.Cells["CINSIYET"].Value.ToString();
            SetGenderRadioButton(frmKontrol, gender);
        }//-void-//
        
        private void SetGenderRadioButton(frmControl frmKontrol, string gender){
            switch (gender){
                case "ERKEK":
                    frmKontrol.radioButton_cinsiyet_erkek.Checked = true;
                    break;
                case "KADIN":
                    frmKontrol.radioButton_cinsiyet_kadin.Checked = true;
                    break;
                case "DÝÐER":
                    frmKontrol.radioButton_cinsiyet_diger.Checked = true;
                    break;
                case "BÝLÝNMÝYOR":
                    frmKontrol.radioButton_cinsiyet_x.Checked = true;
                    break;
                default:
                    // Handle default case if needed
                    break;
            }//-switch-//
        }//-void-//

        public void List(byte code){
            if (code == 0){
                string sql = "SELECT * from MUSTERI";
                dataGridView1.DataSource = CRUD.Listem(sql);
            }//-if-//
            else if (code == 1){
                try{
                    string idSearchValue = textBox_idsearch.Text;
                    string sql = $"SELECT * FROM MUSTERI WHERE ID = '{idSearchValue}'";
                    dataGridView1.DataSource = CRUD.Listem(sql);
                }//-try-//
                catch (Exception ex) { MessageBox.Show("Bir hata oluþtu!\r\n" + ex.Message, "Hata!", MessageBoxButtons.OK, MessageBoxIcon.Error); }       
            }//-else if-//
        }//-void-//

        private void button_edit_Click(object sender, EventArgs e){
                Globals.order = 1;
                Fill();
        }//-void-//

        public void DeleteButton(){
            try{
                Globals.order = 3;
                Fill();
            }//-try-//
            catch (System.Exception ex){MessageBox.Show($"Detay : {ex.Message}", "Hata!", MessageBoxButtons.OK, MessageBoxIcon.Error);}
        }//-void-//

        private void button_delete_Click(object sender, EventArgs e){DeleteButton();}

        private void button_show_Click(object sender, EventArgs e){
            Globals.order = 2;
            Fill();
        }//-void-//

        private void Form1_SizeChanged(object sender, EventArgs e){UpdateWidthValuesAndMoveControls();}

        private void UpdateWidthValuesAndMoveControls(){
            previousWidth = currentWidth;
            previousHeight = currentHeight;
            currentWidth = this.Width;
            currentHeight = this.Height;
            label_w_pre.Text = previousWidth.ToString();
            label_w_curr.Text = currentWidth.ToString();
            label_h_pre.Text = previousHeight.ToString();
            label_h_curr.Text = currentHeight.ToString();
            MoveControlsOnSizeChange();
        }//-void-//

        private void MoveControlsOnSizeChange(){
            groupBox_curr.Location = new Point(this.Width - 125, groupBox_curr.Location.Y);
            if (Width < 880 && label_showup2.Visible == true || label_showup1.Visible == true || groupBox_prew.Visible == true) ShowWindowDataExtended(false);
            ShowWindowDataExtended(true);
        }//-void-//
        private void label1_Click(object sender, EventArgs e)
        {
            //play a sound
        }

        private void dataGridView1_MouseEnter(object sender, EventArgs e) {dataGridView1.BackgroundColor = Color.Gainsboro;}

        private void dataGridView1_MouseLeave(object sender, EventArgs e){dataGridView1.BackgroundColor = Color.LightGray;}

        private void label_header_MouseEnter(object sender, EventArgs e){
            label_header.BackColor = Color.DodgerBlue;
            if(!alreadyActive)ShowWindowDataExtended(true);
        }//-void-//

        private void label_header_MouseLeave(object sender, EventArgs e){
            label_header.BackColor = Color.SteelBlue;
            ShowWindowDataExtended(false);
        }//-void-//

        private void button_idsearch_Click(object sender, EventArgs e){List(1);}

        private void button_listele_Click(object sender, EventArgs e){List(0);}

        private void ShowWindowDataExtended(bool extend){
            alreadyActive = true;
            if (extend == true && this.Width > 863){
                groupBox_prew.Location = new Point(this.Width - 125, groupBox_prew.Location.Y);
                label_showup2.Location = new Point(groupBox_prew.Location.X - 125, groupBox_prew.Location.Y + 15);
                label_showup2.Visible = true;
                groupBox_prew.Visible = true;
                groupBox_curr.Location = new Point(label_showup2.Location.X - 125, groupBox_prew.Location.Y);
                label_showup1.Location = new Point(groupBox_curr.Location.X - 113, groupBox_curr.Location.Y + 15);
                label_showup1.Visible = true;
            }//-if-//
            else if (extend == false){
                label_showup2.Visible = false;
                label_showup1.Visible = false;
                groupBox_prew.Visible = false;
                groupBox_curr.Location = new Point(this.Width - 125, groupBox_curr.Location.Y);
            }//-else if-//
            alreadyActive = false;
        }//-void-//

        private void TabloDuzenle(){
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.Columns[0].Width = 35;   // ID
            dataGridView1.Columns[1].Width = 95;   // AD
            dataGridView1.Columns[2].Width = 85;   // SOYAD
            dataGridView1.Columns[3].Width = 115;  // MUSTERI_TURU
            dataGridView1.Columns[4].Width = 70;   // HESAP
            dataGridView1.Columns[5].Width = 130;  // SON_SATIN_ALMA
            dataGridView1.Columns[6].Width = 105;  // ACENTA
            dataGridView1.Columns[7].Width = 80;   // DEPOZITO
            dataGridView1.Columns[8].Width = 130;  // DOGUM_TARIHI
            dataGridView1.Columns[9].Width = 125;  // TELEFON
            dataGridView1.Columns[10].Width = 180; // EPOSTA
            dataGridView1.Columns[11].Width = 125; // ADRES_DAIRE
            dataGridView1.Columns[12].Width = 180; // ADRES_SOKAK
            dataGridView1.Columns[13].Width = 125; // ADRES_MAHALLE
            dataGridView1.Columns[14].Width = 100; // ADRES_ILCE
            dataGridView1.Columns[15].Width = 100; // ADRES_SEHIR
            dataGridView1.Columns[16].Width = 100; // ADRES_BOLGE
            dataGridView1.Columns[17].Width = 100; // ADRES_ULKE
            dataGridView1.Columns[18].Width = 100; // CINSIYET
            dataGridView1.Columns[19].Width = 130; // KAYIT_TARIHI
            dataGridView1.Columns[20].Width = 60;  // AKTIF
            dataGridView1.Columns[21].Width = 250; // NOTLAR
            // Center text in cells
            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // Center text in header cells
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }//-void-//

    }//-class-//
}//-namespace-//
