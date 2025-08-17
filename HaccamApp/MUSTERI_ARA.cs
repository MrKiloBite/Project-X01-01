using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection.Emit;

namespace HaccamApp
{
    public partial class MUSTERI_ARA : Form
    {
        protected static string SQLTable = "MUSTERI";
        private static string SQLSearch = $"SELECT * FROM {SQLTable} WHERE ";
        private bool isAnyActive = false;
        protected List<string> Type_BoxItems;
        protected List<string> Agency_BoxItems;
        public MUSTERI_ARA(){
            InitializeComponent();
            FormElements.InitializeTimer(this);
            // Event handlers for focus changes
            this.Activated += (sender, args) => this.Opacity = 1.0; // Focused
            this.Deactivate += (sender, args) => this.Opacity = 0.5; // Not focused
        }//-constructor-//
        private void CheckActive(){
            // Check if any checkbox in the groupBox_options or its child groupboxes is checked
            bool anyChecked = groupBox_options.Controls.OfType<GroupBox>().SelectMany(g => g.Controls.OfType<CheckBox>()).Any(cb => cb.Checked);
            // Update isAnyActive based on the result
            isAnyActive = anyChecked;
        }//-void-//
        private void CheckBox_CheckedChanged(object sender, EventArgs e){CheckActive();}//-void-//
        private void Subscribe(){
            // Subscribe all checkboxes' CheckedChanged event to the CheckBox_CheckedChanged method
            foreach (var groupBox in groupBox_options.Controls.OfType<GroupBox>()){
                foreach (var checkBox in groupBox.Controls.OfType<CheckBox>()){
                    checkBox.CheckedChanged += CheckBox_CheckedChanged;
                }//-foreach-//
            }//-foreach-//
        }//-void-//
        private void updateRemaining(System.Windows.Forms.TextBox txbx, System.Windows.Forms.Label lbl){
            lbl.Text = (txbx.MaxLength - txbx.Text.Length).ToString();
            if ((txbx.MaxLength - txbx.Text.Length) < 1){
                txbx.Clear();
                lbl.Text = "0";
                MessageBox.Show("Girilen veri çok uzun, lütfen daha kısa bir veri girmeyi deneyin.\r\nGirmiş olduğunuz veri otomatik olarak silinecek.", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }//-if-//
        }//-void-//
        private void CenterLabel(System.Windows.Forms.Label lbl, System.Windows.Forms.DateTimePicker dPobject, bool isDisabled){
            lbl.Text = isDisabled ? "GEÇERLİ" : "GEÇERSİZ";
            // Calculate the center position based on the DateTimePicker's width and label's width
            int centerX = dPobject.Left + ((dPobject.Width - lbl.Width) / 2);

            // Keep the original Y location
            int yLocation = lbl.Top;

            // Set the location with the calculated X position and the original Y position
            lbl.Location = new Point(centerX, yLocation);
        }//-void-//
        private void orderEnable(CheckBox cbx, Control obj, System.Windows.Forms.Label lbl, bool Normal){
            if (cbx.Checked == true){
                cbx.ForeColor = Color.YellowGreen;
                obj.Enabled = true;
                obj.BackColor = Normal ? SystemColors.MenuBar : Color.Silver;
                lbl.ForeColor = Color.Goldenrod;
                if(obj is System.Windows.Forms.DateTimePicker dPobject){
                    CenterLabel(lbl, dPobject, true);
                }//-if-//
            }//-if-//
            else{
                if (obj is System.Windows.Forms.TextBox textbox) textbox.Clear();
                else if (obj is System.Windows.Forms.ComboBox comboBox){
                    ResetComboBox(comboBox,lbl);
                }//-else if-//
                else if (obj is System.Windows.Forms.DateTimePicker dPobject){
                    CenterLabel(lbl, dPobject, false);
                    dPobject.ResetText();
                }//-else if-//
                cbx.ForeColor = Color.LightCoral;
                obj.Enabled = false;
                obj.BackColor = Color.DimGray;
                lbl.ForeColor = Color.Tan;
            }//-else-//
        }//-void-//
        void ResetComboBox(System.Windows.Forms.ComboBox comboBox, System.Windows.Forms.Label label){
            comboBox.SelectedIndex = -1; // Clear selection
            comboBox.Text = "Lütfen seçin..."; // Optional: set default text
            label.Text = "0";
        }//-void-//
        
        private void orderEnable_buttons(System.Windows.Forms.Button bttn, CheckBox cbox){
            bttn.Enabled = cbox.Checked;
            bttn.BackgroundImage = cbox.Checked ? Properties.Resources.add : Properties.Resources.del;
        }//-void-//
        private void ComboVoid(System.Windows.Forms.ComboBox comboBox, System.Windows.Forms.Label label){comboBox.Text = comboBox.SelectedIndex != -1 ? label.Text = (comboBox.SelectedIndex + 1).ToString() : label.Text = "0";}//-void-//
        private void textBox_ad_TextChanged(object sender, EventArgs e){updateRemaining(textBox_ad, label_ad);}//-void-//
        private void checkBox_ad_CheckedChanged(object sender, EventArgs e){orderEnable(checkBox_ad,textBox_ad,label_ad, true);}//-void-//
        private void textBox_soyad_TextChanged(object sender, EventArgs e){updateRemaining(textBox_soyad,label_soyad);}//-void-//
        private void checkBox_soyad_CheckedChanged(object sender, EventArgs e){orderEnable(checkBox_soyad, textBox_soyad,label_soyad, true);}//-void-//
        private void checkBox_musterituru_CheckedChanged(object sender, EventArgs e){orderEnable(checkBox_musterituru, comboBox_musterituru, label_musterituru, true);}//-void-//
        private void comboBox_musterituru_SelectedIndexChanged(object sender, EventArgs e){ ComboVoid(comboBox_musterituru, label_musterituru); }//-void-//
        private void checkBox_agency_CheckedChanged(object sender, EventArgs e){orderEnable(checkBox_agency, comboBox_agency, label_agency, true); }//-void-//
        private void comboBox_agency_SelectedIndexChanged(object sender, EventArgs e){ComboVoid(comboBox_agency, label_agency);}//-void-//
        private void button_runc_hesap_Click(object sender, EventArgs e){Input.callMoneyInput(textBox_hesap);}//-void-//
        private void MUSTERI_ARA_Load(object sender, EventArgs e){
            GlobalScripts.LoadRead_fromFile_ComboBox(comboBox_musterituru, ref frmControl.TypeBoxItems, Globals.Type_FileName);
            GlobalScripts.LoadRead_fromFile_ComboBox(comboBox_agency, ref frmControl.AgencyBoxItems, Globals.Agency_FileName);
            ResetComboBox(comboBox_musterituru, label_musterituru);
            ResetComboBox(comboBox_agency, label_agency);
            orderEnable_buttons(button_runc_hesap,checkBox_hesap);
            orderEnable_buttons(button_runc_deposit,checkBox_deposit);
            Subscribe();
            FormElements.EffectStart(this);
        }//-void-//

        private void checkBox_hesap_CheckedChanged(object sender, EventArgs e){
            orderEnable(checkBox_hesap, textBox_hesap, label_hesap, false);
            orderEnable_buttons(button_runc_hesap,checkBox_hesap);
        }//-void-///

        private void textBox_hesap_TextChanged(object sender, EventArgs e){updateRemaining(textBox_hesap, label_hesap);}//-void-//

        private void checkBox_deposit_CheckedChanged(object sender, EventArgs e){
            orderEnable(checkBox_deposit, textBox_deposit, label_deposit, false);
            orderEnable_buttons(button_runc_deposit,checkBox_deposit);
        }//-void-//

        private void button_runc_deposit_Click(object sender, EventArgs e){Input.callMoneyInput(textBox_deposit);}//-void-//

        private void textBox_deposit_TextChanged(object sender, EventArgs e){updateRemaining(textBox_deposit, label_deposit);}//-void-//

        private void checkBox_sonsatinalma_CheckedChanged(object sender, EventArgs e){
            orderEnable(checkBox_sonsatinalma, dPc_sonsatinalma, label_sonsatinalma, true);
        }//-void-//
    }//-class-//
}//-namespace-//
