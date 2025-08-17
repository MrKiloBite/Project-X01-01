using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure.Annotations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Globalization;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HaccamApp
{
    public partial class frmControl : Form
    {
        string[] HeaderText = new string[5] { "Yeni Kayýt Oluþtur", "Kayýt Düzenle", "Kayýt Görüntüle", "Kayýt Sil", "Belirsiz Ýþlem" };
        Color labeldefaultColor = new();
        byte clickcount = 0, clicklimit = 3;
        public bool clearIDLimit = true, info_created = true, ignoreKeyPress = false;
        public static List<string> AgencyBoxItems = new List<string>();
        public static List<string> TypeBoxItems = new List<string>();
        protected double hesap = 0, depozit = 0;
        int? id = null;
        public frmControl(int? Id = null)
        {
            try
            {
                InitializeComponent();
                FormElements.InitializeTimer(this);
                if (Id != null) this.id = Id;
                this.Activated += (sender, args) => this.Opacity = 1.0; // Focused
                this.Deactivate += (sender, args) => this.Opacity = 0.8; // Not focused
            }//-try-//
            catch (Exception ex) { MessageBox.Show("Constructor için ID kýsmýnda hata! \r\n" + ex.Message, "Form Hatasý!", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }//-constructor-//
        private void frmShowPerson_Load(object sender, EventArgs e){
            FormElements.EffectStart(this);
            FormTypeLoad();
            GlobalScripts.LoadRead_fromFile_ComboBox(comboBox_musterituru, ref TypeBoxItems, Globals.Type_FileName);
            GlobalScripts.LoadRead_fromFile_ComboBox(comboBox_acenta, ref AgencyBoxItems, Globals.Agency_FileName);
        }//-void-//

        private void FormTypeLoad()
        {
            label_header.Text = HeaderText[Globals.order];

            switch (Globals.order)
            {
                case 0:
                    SetFormProperties(Color.DarkOliveGreen, SystemColors.Control, true);
                    EnableGroupBoxes(true, false, false, false);
                    EnableRadioButtons(true, false, false, false);
                    radioButton_addrecord.Select();
                    break;
                case 1:
                    SetFormProperties(Color.Tan, Color.SaddleBrown, true);
                    EnableGroupBoxes(false, true, false, false);
                    EnableRadioButtons(false, true, false, false);
                    radioButton_editrecord.Select();
                    break;
                case 2:
                    SetFormProperties(Color.Teal, SystemColors.Control, false);
                    EnableGroupBoxes(false, false, true, false);
                    EnableRadioButtons(false, false, true, false);
                    radioButton_showrecord.Select();
                    break;
                case 3:
                    SetFormProperties(Color.RosyBrown, Color.Black, false);
                    EnableGroupBoxes(false, false, false, true);
                    EnableRadioButtons(false, false, false, true);
                    radioButton_deleterecord.Select();
                    break;
                default:
                    SetFormProperties(SystemColors.ControlDark, SystemColors.GradientActiveCaption, false);
                    break;
            }//-switch-//
            if (labeldefaultColor == null || labeldefaultColor == Color.Empty) labeldefaultColor = Color.Black;
            label_id.Text = id != null ? id.ToString() : "YOK";
            SetLabelColors(groupBox_info.Controls);
        }//-void-//
        private void SetFormProperties(Color backgroundColor, Color foreColor, bool groupBoxEnabled)
        {
            groupBox_info.Enabled = groupBoxEnabled;
            label_header.BackColor = backgroundColor;
            label_header.ForeColor = foreColor;
        }//-void-//
        private void EnableGroupBoxes(bool add, bool edit, bool show, bool remove)
        {
            groupBox_add.Enabled = add;
            groupBox_edit.Enabled = edit;
            groupBox_show.Enabled = show;
            groupBox_remove.Enabled = remove;
        }//-void-//
        private void EnableRadioButtons(bool add, bool edit, bool show, bool remove)
        {
            radioButton_addrecord.Enabled = add;
            radioButton_editrecord.Enabled = edit;
            radioButton_showrecord.Enabled = show;
            radioButton_deleterecord.Enabled = remove;
        }//-void-//
        private void SetLabelColors(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Label label) label.ForeColor = labeldefaultColor;
            }//-foreach-//
        }//-void-//
        private void label_header_MouseEnter_1(object sender, EventArgs e)
        {
            Color _labeldefaultColor = labeldefaultColor; //make temp copy original color
            labeldefaultColor = label_header.BackColor;
            SetLabelColors(groupBox_info.Controls);
            SetLabelColors(groupBox_adres.Controls);
            SetLabelColors(groupBox_cinsiyet.Controls);
            labeldefaultColor = _labeldefaultColor; //assign the original "original color" value back
        }//-void-//
        private void label_header_MouseLeave(object sender, EventArgs e)
        {
            SetLabelColors(groupBox_adres.Controls);
            SetLabelColors(groupBox_cinsiyet.Controls);
            SetLabelColors(groupBox_info.Controls);
            if (Globals.order == 2 || Globals.order == 3 || Globals.order == 4) groupBox_info.Enabled = false;
        }//-void-//
        private void textBox_name_MouseEnter(object sender, EventArgs e) { label_ad.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_name_MouseLeave(object sender, EventArgs e) { label_ad.ForeColor = labeldefaultColor; }//-void-//
        private void dob_object_MouseEnter(object sender, EventArgs e) { label_dob.ForeColor = label_header.BackColor; }//-void-//
        private void dob_object_MouseLeave(object sender, EventArgs e) { label_dob.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_phone_MouseEnter(object sender, EventArgs e) { label_phone.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_phone_MouseLeave(object sender, EventArgs e) { label_phone.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_agency_MouseEnter(object sender, EventArgs e) { label_acenta.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_agency_MouseLeave(object sender, EventArgs e) { label_acenta.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_depozit_MouseEnter(object sender, EventArgs e) { label_depozit.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_depozit_MouseLeave(object sender, EventArgs e) { label_depozit.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_cost_MouseEnter(object sender, EventArgs e) { label_hesap.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_cost_MouseLeave(object sender, EventArgs e) { label_hesap.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_height_MouseEnter(object sender, EventArgs e) { label_eposta.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_height_MouseLeave(object sender, EventArgs e) { label_eposta.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_weight_MouseEnter(object sender, EventArgs e) { label_adres_daire.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_weight_MouseLeave(object sender, EventArgs e) { label_adres_daire.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_meds_MouseEnter(object sender, EventArgs e) { label_adres_sokak.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_meds_MouseLeave(object sender, EventArgs e) { label_adres_sokak.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_soyad_MouseEnter(object sender, EventArgs e) { label_soyad.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_adres_mahalle_MouseEnter(object sender, EventArgs e) { label_adres_mahalle.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_adres_ilce_MouseEnter(object sender, EventArgs e) { label_adres_ilce.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_adres_sehir_MouseEnter(object sender, EventArgs e) { label_adres_sehir.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_adres_bolge_MouseEnter(object sender, EventArgs e) { label_adres_bolge.ForeColor = label_header.BackColor; }//-void-//
        private void comboBox_adres_ulke_MouseEnter(object sender, EventArgs e) { label_adres_ulke.ForeColor = label_header.BackColor; }//-void-//
        private void dateTimePicker_sonsatinalma_MouseEnter(object sender, EventArgs e) { label_sonsatinalma.ForeColor = label_header.BackColor; }//-void-//
        private void comboBox_musterituru_MouseEnter(object sender, EventArgs e) { label_musterituru.ForeColor = label_header.BackColor; }//-void-//
        private void comboBox_acenta_MouseEnter(object sender, EventArgs e) { label_acenta.ForeColor = label_header.BackColor; }//-void-//
        private void comboBox_acenta_MouseLeave(object sender, EventArgs e) { label_acenta.ForeColor = labeldefaultColor; }//-void-//
        private void dateTimePicker_sonsatinalma_MouseLeave(object sender, EventArgs e) { label_sonsatinalma.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_adres_mahalle_MouseLeave(object sender, EventArgs e) { label_adres_mahalle.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_adres_ilce_MouseLeave(object sender, EventArgs e) { label_adres_ilce.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_adres_sehir_MouseLeave(object sender, EventArgs e) { label_adres_sehir.ForeColor = labeldefaultColor; }//-void-//
        private void textBox_adres_bolge_MouseLeave(object sender, EventArgs e) { label_adres_bolge.ForeColor = labeldefaultColor; }//-void-//
        private void comboBox_adres_ulke_MouseLeave(object sender, EventArgs e) { label_adres_ulke.ForeColor = labeldefaultColor; }//-void-//
        private void checkBox_aktif_MouseLeave(object sender, EventArgs e) { label_aktif.ForeColor = labeldefaultColor; }//-void-//
        private void checkBox_aktif_MouseEnter(object sender, EventArgs e) { label_aktif.ForeColor = label_header.BackColor; }//-void-//
        private void textBox_soyad_MouseLeave(object sender, EventArgs e) { label_soyad.ForeColor = labeldefaultColor; }//-void-//
        private void comboBox_musterituru_MouseLeave(object sender, EventArgs e) { label_musterituru.ForeColor = labeldefaultColor; }//-void-//
        private void radioButton_addrecord_CheckedChanged(object sender, EventArgs e)
        {
            Globals.order = radioButton_addrecord.Checked ? (byte)0 : Globals.order;
            FormTypeLoad();
            groupBox_add.Enabled = radioButton_addrecord.Checked;
        }//-void-//
        private void radioButton_editrecord_CheckedChanged(object sender, EventArgs e)
        {
            Globals.order = radioButton_editrecord.Checked ? (byte)1 : Globals.order;
            FormTypeLoad();
            groupBox_edit.Enabled = radioButton_editrecord.Checked;
        }//-void-//
        private void radioButton_showrecord_CheckedChanged(object sender, EventArgs e)
        {
            Globals.order = radioButton_showrecord.Checked ? (byte)2 : Globals.order;
            FormTypeLoad();
            groupBox_show.Enabled = radioButton_showrecord.Checked;
        }//-void-//
        private void radioButton_deleterecord_CheckedChanged(object sender, EventArgs e)
        {
            Globals.order = radioButton_deleterecord.Checked ? (byte)3 : Globals.order;
            FormTypeLoad();
            groupBox_remove.Enabled = radioButton_deleterecord.Checked;
        }//-void-//
        private void textBox_idsearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            //only allow numeric digits to be typed in inside the textbox
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }//-if-//
        }//-void-//
        private void button_edit_Click(object sender, EventArgs e){
            try{
                if (id == null){
                    Globals.order = 0;
                    FormTypeLoad();
                    DialogResult result = MessageBox.Show("Bu bilgilerle yeni bir kayýt oluþturulacaktýr, düzenleme iþlemi yapýlmayacaktýr.\nDevam etmek istiyor musunuz?", "Dikkat", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.OK){
                        AutoFill_AvoidCrash();
                        SQL_AddRecord();
                    }//-if DialogResult-//
                }//-IF ID-//
                else{
                    AutoFill_AvoidCrash();
                    // Update existing record
                    string sql = $"Update MUSTERI set AD = '{textBox_ad.Text}', SOYAD = '{textBox_soyad.Text}', MUSTERI_TURU = '{comboBox_musterituru.SelectedItem}', " +
                        $"HESAP = '{textBox_hesap.Text}', SON_SATIN_ALMA = '{dateTimePicker_sonsatinalma.Value}', ACENTA = '{comboBox_acenta.SelectedItem}', " +
                        $"DEPOZITO = '{textBox_depozit.Text}', DOGUM_TARIHI = '{dob_object.Value}', TELEFON = '{textBox_phone.Text}', EPOSTA = '{textBox_eposta.Text}', " +
                        $"ADRES_DAIRE = '{textBox_adres_daire.Text}', ADRES_SOKAK = '{textBox_meds.Text}', ADRES_MAHALLE = '{textBox_adres_mahalle.Text}', " +
                        $"ADRES_ILCE = '{textBox_adres_ilce.Text}', ADRES_SEHIR = '{textBox_adres_sehir.Text}', ADRES_BOLGE = '{textBox_adres_bolge.Text}', " +
                        $"ADRES_ULKE = '{comboBox_adres_ulke.SelectedItem}', CINSIYET = '{GetSelectedGender()}', NOTLAR = '{textBox_notes.Text}', AKTIF = '{GetCheckBox_Aktif()}', " +
                        $"KAYIT_TARIHI = '{DateTime.Now}' WHERE ID = {id}";
                    if (CRUD.ESG(sql)){
                        // Show a message box if the update is successful
                        info_created = true;
                        MessageBox.Show("Kayýt güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }//-if CRUD.ESG-//
                }//-else-//
                CallList();
            }//-try-//
            catch (System.Exception) { throw; }
        }//-void-//
        private void CallList(){
            Form1 frm1 = new();
            frm1.List(0);
        }//-void-//
        private void frmControl_FormClosed(object sender, FormClosedEventArgs e){
            Globals.order = 4;
            CallList();
        } //-void-//
        private void button_idclear_Click(object sender, EventArgs e){
            if (clearIDLimit == true){
                if (textBox_idsearch.TextLength < 1) clickcount++;
                textBox_idsearch.Clear();
                if (clickcount > (clicklimit - 1) && clickcount == clicklimit) { MessageBox.Show(("Bir süredir boþ olduðu halde ID temizle butonuna týklýyorsunuz.\n(Sayaç yine sýfýrlanacaktýr, toplam týklama :" + clickcount.ToString() + ")"), "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Warning); ; clickcount = 0; };
            }//-if-//
        }//-void-//
        private void autoNotes()
        {
            CommonScripts CS = new CommonScripts();
            //check if the first three chars of "textBox_notes.Text" equal to "Yaþ : " then empty textBox_notes
            try
            {
                if (textBox_notes.Text.Substring(0, 6) == "Yaþ : " || textBox_notes.Text.Substring(0, 6) == "Hata! ") textBox_notes.Clear();
                textBox_notes.Text = "Yaþ : " + get_Age() + "\r\n" + "Burç : " + CS.get_ZodiacSign(dob_object.Value) + "\r\n" + get_NoteStatus();
            }//-try-//
            catch (System.Exception ex)
            {
                textBox_notes.Text = ("Ýpucu! : Not oluþturma tuþuna notlar artýk deðiþmeyi býrakana kadar týklabilirsiniz.\r\n\n Kayýtlý bir not mevcutsa ikinci týklamanýz kayýtlý notu **Not yok!** yazýsý ile deðiþtirecektir :) \r\n");
            }//-catch-//
        }//-void-//
        private string get_NoteStatus()
        {
            if (string.IsNullOrWhiteSpace(textBox_notes.Text)) return "**Not yok!**";
            else return $"\n**Kayýtlý Not:{textBox_notes.Text}**";
        }//-string-//
        private int get_Age() { return (DateTime.Today.Year - dob_object.Value.Year); } //-int-//
        private void frmControl_FormClosing(object sender, FormClosingEventArgs e) { this.Opacity = 50; }//-void-//
        private void button_autonote_Click(object sender, EventArgs e) { autoNotes(); }
        private void groupBox_info_Enter(object sender, EventArgs e)
        {

        }//-void-//
        private string str_Cinsiyet() { return radioButton_cinsiyet_erkek.Checked ? "ERKEK" : radioButton_cinsiyet_kadin.Checked ? "KADIN" : radioButton_cinsiyet_diger.Checked ? "DÝÐER" : radioButton_cinsiyet_x.Checked ? "?" : "BÝLÝNMÝYOR"; }//-string-//
        private bool save_DeleteLog()
        {
            try
            {
                // Create a new text file named "delete_logs.txt" in the same directory as the exe file, if it doesn't already exist
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "silinen_musteriler_log.txt");
                if (!File.Exists(filePath)) { File.Create(filePath).Close(); }
                // Extract values from the form and append them to the text file
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine($"ID: {label_id.Text}");
                    sw.WriteLine($"Ad: {textBox_ad.Text}");
                    sw.WriteLine($"Soyad: {textBox_soyad.Text}");
                    sw.WriteLine($"Müþteri Türü: {comboBox_musterituru.SelectedItem}");
                    sw.WriteLine($"Hesap: {textBox_hesap.Text}");
                    sw.WriteLine($"Son Satýn Alma Tarihi: {dateTimePicker_sonsatinalma.Value.ToShortDateString()}");
                    sw.WriteLine($"Acenta: {comboBox_acenta.SelectedItem}");
                    sw.WriteLine($"Depozit: {textBox_depozit.Text}");
                    sw.WriteLine($"Doðum Tarihi: {dob_object.Value.ToShortDateString()}");
                    sw.WriteLine($"Telefon: {textBox_phone.Text}");
                    sw.WriteLine($"E-posta: {textBox_eposta.Text}");
                    sw.WriteLine($"Adres Daire: {textBox_adres_daire.Text}");
                    sw.WriteLine($"Adres Mahalle: {textBox_adres_mahalle.Text}");
                    sw.WriteLine($"Adres Ýlçe: {textBox_adres_ilce.Text}");
                    sw.WriteLine($"Adres Þehir: {textBox_adres_sehir.Text}");
                    sw.WriteLine($"Adres Bölge: {textBox_adres_bolge.Text}");
                    sw.WriteLine($"Adres Ülke: {comboBox_adres_ulke.SelectedItem}");
                    sw.WriteLine($"Notlar: {textBox_notes.Text}");
                    sw.WriteLine($"Kayýt Tarihi: {label_kayittarihi.Text}");
                    sw.WriteLine($"Aktif: {checkBox_aktif.Checked}");
                    sw.WriteLine($"Cinsiyet: {str_Cinsiyet()}");
                    // Add a separator between each record
                    sw.WriteLine();
                    sw.WriteLine("--------------------------------");
                }//-using-//
                return true;
            }//-try-//
            catch (Exception ex) { MessageBox.Show("Silme iþlemi günlüðe kaydedilirken bir sorun oluþtu.\r\n" + ex.Message, "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        }//-void-//
        private void DeleteAct()
        {
            try
            {
                if (MessageBox.Show("Seçili kayýt silinecek, onaylýyor musunuz?", "Dikkat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string sql = $"Delete from MUSTERI where Id='{id}'";
                    if (CRUD.ESG(sql)) ;
                    if (save_DeleteLog() == true) MessageBox.Show("Kayýt silindi ve silme iþlemi günlüðe kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else if (save_DeleteLog() == false) MessageBox.Show("Silme iþlemi günlüðe kaydedilirken bir sorun oluþtu.\r\n", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }//-if-//
            }
            catch (System.Exception ex) { System.Windows.Forms.MessageBox.Show($"Error: {ex.Message}", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error); }//-catch-//
        }//-void-//
        private void button_delete_Click(object sender, EventArgs e) { DeleteAct(); }//-void-//
        private void button_addrecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (id == null)
                {
                    Globals.order = 0;
                    FormTypeLoad();
                    DialogResult result = MessageBox.Show("Bu bilgilerle yeni bir kayýt oluþturulacaktýr.\nDevam etmek istiyor musunuz?", "Dikkat", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.OK)
                    {
                        AutoFill_AvoidCrash();
                        SQL_AddRecord();
                    }//-if-//
                }//-if-//
            }//-if-//
            catch (System.Exception ex) { throw; }
            CallList();
        }//-void-//
        void SQL_AddRecord(){
            try
            {
                //Create a new record
                string sql = "Insert into MUSTERI(AD, SOYAD, MUSTERI_TURU, HESAP, SON_SATIN_ALMA, ACENTA, DEPOZITO, DOGUM_TARIHI, TELEFON, EPOSTA, ADRES_DAIRE, ADRES_SOKAK, ADRES_MAHALLE, ADRES_ILCE, ADRES_SEHIR, ADRES_BOLGE, ADRES_ULKE, CINSIYET, KAYIT_TARIHI, AKTIF, NOTLAR) " +
                    $"Values('{textBox_ad.Text}', '{textBox_soyad.Text}', '{comboBox_musterituru.SelectedItem}', '{textBox_hesap.Text}', '{dateTimePicker_sonsatinalma.Value}', " +
                    $"'{comboBox_acenta.SelectedItem}', '{textBox_depozit.Text}', '{dob_object.Value}', '{textBox_phone.Text}', '{textBox_eposta.Text}', '{textBox_adres_daire.Text}', " +
                    $"'{textBox_meds.Text}', '{textBox_adres_mahalle.Text}', '{textBox_adres_ilce.Text}', '{textBox_adres_sehir.Text}', '{textBox_adres_bolge.Text}', '{comboBox_adres_ulke.SelectedItem}', " +
                    $"'{GetSelectedGender()}', '{DateTime.Now}', '{GetCheckBox_Aktif()}', '{textBox_notes.Text}')";

                if (CRUD.ESG(sql))
                {
                    // Show another message box if the user clicked OK in the first one
                    info_created = true;
                    MessageBox.Show("Yeni kayýt oluþturuldu!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }//-if-//
            }//-try-//
            catch (Exception ex) { MessageBox.Show("Kayýt eklenirken beklenmedik bir hata oluþtu!\r\n" + ex.Message, "Kayýt Hatasý!", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }//-void-//
        private void button_acenta_add_Click(object sender, EventArgs e){
            GlobalScripts.AddToComboBoxItems(comboBox_acenta, ref AgencyBoxItems, Globals.String_Agency);
            GlobalScripts.SaveComboBoxItems(Globals.Agency_FileName, AgencyBoxItems);
        }//-void-//

        private void button_acenta_delete_Click(object sender, EventArgs e){
            GlobalScripts.DeleteFromComboBoxItems(comboBox_acenta, ref AgencyBoxItems);
            GlobalScripts.SaveComboBoxItems(Globals.Agency_FileName, AgencyBoxItems);
        }//-void-//
        private void button_musterituru_add_Click(object sender, EventArgs e){
            GlobalScripts.AddToComboBoxItems(comboBox_musterituru, ref TypeBoxItems, Globals.String_Type);
            GlobalScripts.SaveComboBoxItems(Globals.Type_FileName, TypeBoxItems);
        }//-void-//
        private void button_musterituru_delete_Click(object sender, EventArgs e){
            GlobalScripts.DeleteFromComboBoxItems(comboBox_musterituru, ref TypeBoxItems);
            GlobalScripts.SaveComboBoxItems(Globals.Type_FileName, TypeBoxItems);
        }//-void-//
        private void button_set_hesap_Click(object sender, EventArgs e){Input.callMoneyInput(textBox_hesap);}//-void-//
        private void button_set_depozit_Click(object sender, EventArgs e){Input.callMoneyInput(textBox_depozit);}//-void-//
        private void textBox_depozit_KeyPress(object sender, KeyPressEventArgs e) {Input.ValidateNumericInput(e, textBox_depozit); }//-void-//

        private string GetSelectedGender(){
            if (radioButton_cinsiyet_erkek.Checked) return "ERKEK";
            else if (radioButton_cinsiyet_kadin.Checked) return "KADIN";
            else if (radioButton_cinsiyet_diger.Checked) return "DÝÐER";
            else return "BÝLÝNMÝYOR";
        }//-string-//
        private int GetCheckBox_Aktif() { return checkBox_aktif.Checked ? 1 : 0; }
        private void AutoFill_AvoidCrash()
        {
            if (comboBox_musterituru.SelectedItem == null) comboBox_musterituru.SelectedItem = 1;
            if (comboBox_acenta.SelectedItem == null) comboBox_acenta.SelectedItem = 1;
            if (!radioButton_cinsiyet_erkek.Checked && !radioButton_cinsiyet_kadin.Checked && !radioButton_cinsiyet_diger.Checked && !radioButton_cinsiyet_x.Checked) radioButton_cinsiyet_x.Select();
        }//-void-//
    }//-class-//
}//-namespace-//
