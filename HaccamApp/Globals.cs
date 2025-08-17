using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HaccamApp
{
    public static class Globals
    {
        public enum Order : byte
        {
            create = 0,
            update,
            show,
            delete,
            unknown
        }//-enum-//
        public const string Agency_FileName = "Acenta_Liste.txt";
        public const string Type_FileName = "MusteriTuru_Liste.txt";
        public const string String_Agency = "Yeni Acenta Ekleyin :";
        public const string String_Type = "Yeni Müþteri Türü Ekleyin : ";
        public const int DoubleByteCount = sizeof(double);
        public const int MaxLength = DoubleByteCount * 2;
        public const byte postCommaDigitLimit = 2;  // Initial limit after commas
        public static byte order = 4;//default = 4
        public static byte SQL_AKTIF = 1;
        public static string SQL_tableName = "";
        public static string SQL_default = "SELECT * FROM " + SQL_tableName;
        public static string SQL = "SELECT * FROM " + SQL_tableName;
        public static char shortcut_reset_calculator = '<';
        public static bool EFFECT_FADEIN, EFFECT_FOCUS; 
    }//-Class-//

    public static class Features{
        public static string RemoveSpecialCharacters_ExceptDoubleChars(string text){
            Regex rgx = new Regex("[^a-zA-Z0-9\\-,.]");
            return rgx.Replace(text, "");
        }//-string-//
    }//-class-//

    public static class GlobalConstants{
        public static void ShowMessageBoxes(byte number){
            if (number == 0) MessageBox.Show("Zaten mevcut.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (number == 1) MessageBox.Show("Lütfen silmek için bir seçim yapýn.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (number == 2) MessageBox.Show("Zaten mevcut. En fazla bir adet kullanabilirsiniz.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (number == 3) MessageBox.Show("Lütfen aþaðýdaki kurallara dikkat edin\r\n1-)Özel karakterlerden hemen sonra özel karakter ekleyemezsiniz.\r\n2-)Özel karakterden önceki karakter bir rakam olmalýdýr.\r\n3-)Boþ metin için virgül veya nokta iþareti kullanamazsýnýz.\r\nTürkiye kültüründe TRY para biriminin yazým kurallarýna uygun olmasý gerekmektedir.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }//-void-//
    }//-class-//
    public class GlobalScripts{
        public static void SaveComboBoxItems(string FileName, List<string> ListName){
            File.WriteAllLines(FileName, ListName);
        }//-void-//
        public static void CenterLabel(Form frm, Label lbl){lbl.Location = new System.Drawing.Point(((frm.ClientSize.Width - lbl.Width) / 2), lbl.Location.Y);}//-void-//
        public static void AddToComboBoxItems(ComboBox comboBox, ref List<string> BoxItems, string prompt){
            // Prompt the user for a new item using a MessageBox with a TextBox
            string newItem = ShowInputDialog(prompt);
            if (!string.IsNullOrWhiteSpace(newItem)){
                // Check if the item is not already in the ComboBox
                if (!BoxItems.Contains(newItem)){
                    // Add the new item to the ComboBox and the list
                    BoxItems.Add(newItem);
                    // Update the ComboBox with the updated items
                    comboBox.DataSource = null;
                    comboBox.DataSource = BoxItems;
                }//-if-//
                else GlobalConstants.ShowMessageBoxes(0);
            }//-if-//
        }//-void-//
        public static void DeleteFromComboBoxItems(ComboBox comboBox, ref List<string> ListName){
            // Remove selected item from the ComboBox and the list
            if (comboBox.SelectedItem != null){
                string selectedItem = comboBox.SelectedItem.ToString();
                ListName.Remove(selectedItem);
                comboBox.DataSource = null;
                comboBox.DataSource = ListName;
            }//-if-//
            else GlobalConstants.ShowMessageBoxes(1);
        }//-void-//
        public static void LoadRead_fromFile_ComboBox(ComboBox comboBox, ref List<string> List_BoxItems, string FileName){
            // Check if the file exists
            if (File.Exists(FileName)){
                List_BoxItems = new List<string>(File.ReadAllLines(FileName));
                comboBox.DataSource = null; //refresh
                comboBox.DataSource = List_BoxItems;
            }//-if-//
            else{
                // If the file does not exist, create a new one with a default value
                File.WriteAllText(FileName, "YOK");
                List_BoxItems.Add("YOK");
                comboBox.DataSource = null; //refresh
                comboBox.DataSource = List_BoxItems;
            }//-else-//
        }//-void-//
        public static string ShowInputDialog(string prompt){
            Form promptForm = new Form(){
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = prompt,
                StartPosition = FormStartPosition.CenterScreen
            };
            System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox() { Left = 50, Top = 20, Width = 400 };
            System.Windows.Forms.Button confirmation = new System.Windows.Forms.Button() { Text = "Ok", Left = 350, Width = 100, Top = 50 };
            confirmation.Click += (sender, e) => { promptForm.Close(); };
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(confirmation);
            promptForm.ShowDialog();
            return textBox.Text;
        }//-string-//
       
    }//-class-//
public static class Input{
        public static void callMoneyInput(System.Windows.Forms.TextBox receiver){
            // Enable te receiver textbox
            receiver.Enabled = true;
            // Create an instance of the User_Calculator_Input form.
            User_Calculator_Input USI = new User_Calculator_Input();
            // Show the form as a dialog.
            DialogResult result = USI.ShowDialog();
            // If the user clicked "OK", then update the value of the textbox.
            if (result == DialogResult.OK) { receiver.Text = ((Input.ToCurrency(USI.textBox_userinput.Text)).ToString()); }
        }//-void-//
    public static string ToCurrency(this string input){
        if (decimal.TryParse(input, out decimal value)){return value.ToString("C2", System.Globalization.CultureInfo.CreateSpecificCulture("tr-TR"));}
        return string.Empty;
    }//-string-//
    public static void TextBox2Currency(System.Windows.Forms.TextBox sender){
        try{
            int pos = sender.SelectionStart;
            int oriLen = sender.Text.Length;
            string currTx = sender.Text.Replace(".", "").ToCurrency();
            int modLen = currTx.Length;
            if (modLen != oriLen)
                pos += (modLen - oriLen);
            sender.Text = currTx;
            if (pos >= 0)
                sender.SelectionStart = pos;
        }catch (Exception) { throw; }//-catch-//
    }//-void-//
        public static void ValidateNumericInput(KeyPressEventArgs e, TextBox textBox)
        {
            if (e.KeyChar == '\b')
            {
                e.Handled = false;
                return;
            }//-allow backspace (if)-//
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '.' && e.KeyChar != ',' ||
                (e.KeyChar == '-' && textBox.Text.Length > 0) ||
                (e.KeyChar == '.' && textBox.Text.Length == 0) ||
                (e.KeyChar == ',' && textBox.Text.Length == 0) ||
                (e.KeyChar == '-' && textBox.SelectionStart != 0) ||
                (e.KeyChar == '.' && textBox.SelectionStart > 0 && !char.IsDigit(textBox.Text[textBox.SelectionStart - 1])) ||
                (e.KeyChar == ',' && textBox.SelectionStart > 0 && !char.IsDigit(textBox.Text[textBox.SelectionStart - 1])) ||
                (e.KeyChar == '.' && textBox.Text.Contains('.')) ||
                (e.KeyChar == ',' && textBox.Text.Length < 2) ||
                (e.KeyChar == ',' && textBox.Text.Contains(',')) ||
                (e.KeyChar == '-' && textBox.Text.Contains('-')) ||
                (e.KeyChar == ',' && textBox.Text[textBox.SelectionStart - 1] == '.'))
            {
                e.Handled = true;
                return;
            }//-if-//
            if (e.KeyChar == '0' && textBox.Text.Length > 0 && textBox.Text[textBox.SelectionStart - 1] == '0' && !textBox.Text.Contains('.'))
            {
                e.Handled = true;
                return;
            }//-if-//
            if (textBox.Text.Length == 0 && e.KeyChar == '0')
            {
                textBox.Text = "0,";
                textBox.SelectionStart = 2;
                e.Handled = true;
                return;
            }//-if-//
            if ((textBox.Text.Length == 1 && textBox.Text[0] == '-') && e.KeyChar == '0')
            {
                textBox.Text = "-0,";
                textBox.SelectionStart = 3;
                e.Handled = true;
                return;
            }//-if-//
             // Limit 2 digits after comma
            if (e.KeyChar == ',' && textBox.Text.Contains(','))
            {
                e.Handled = true; // Already has a comma
                return;
            }//-if-//
            if (e.KeyChar == ',' && char.IsDigit(e.KeyChar))
            {
                int commaIndex = textBox.Text.IndexOf(',');
                // Check if there are two digits after the comma (disregard text after the selection index)
                if (commaIndex >= 0 && textBox.Text.Substring(commaIndex + 1, Math.Min(textBox.SelectionStart - commaIndex - 1, textBox.Text.Length - commaIndex - 1)).Length >= 2)
                {
                    e.Handled = true;
                    return;
                }//-if-//
            }//-if-//
            // Limit 3 digits after decimal point (similar logic)
            if (e.KeyChar == '.' && textBox.Text.Contains('.'))
            {
                e.Handled = true; // Already has a decimal point
                return;
            }//-if-//
            if (e.KeyChar == '.' && char.IsDigit(e.KeyChar))
            {
                int decimalIndex = textBox.Text.IndexOf('.');
                if (decimalIndex >= 0 && textBox.Text.Substring(decimalIndex + 1, Math.Min(textBox.SelectionStart - decimalIndex - 1, textBox.Text.Length - decimalIndex - 1)).Length >= 3)
                {
                    e.Handled = true;
                    return;
                }
            }//-if-//
            // Check if the cursor is at the beginning of the text
            if (textBox.SelectionStart == 0)
            {
                // Allow leading '-'
                if (e.KeyChar == '-')
                {
                    e.Handled = false;
                    return;
                }
                // Disallow leading '.' and ','
                if (e.KeyChar == '.' || e.KeyChar == ',')
                {
                    e.Handled = true;
                    return;
                }
            }//-if-//

            // Handle the case when the user selects all the text and types a new digit
            if (textBox.SelectionLength == textBox.Text.Length && char.IsDigit(e.KeyChar))
            {
                textBox.Text = e.KeyChar.ToString();
                textBox.SelectionStart = 1;
                e.Handled = true;
                return;
            }//-if-//
        }//-void-//
    }//-class-//
    public static class FormElements{
        public static double currentOpacity;
        public static double targetOpacity = 1.0;
        public static double opacityIncrement = 0.05;
        public static System.Windows.Forms.Timer fadeInTimer;

        public static void InitializeTimer(Form form){
            fadeInTimer = new System.Windows.Forms.Timer();
            fadeInTimer.Interval = 5; // Set the interval in milliseconds
            fadeInTimer.Tick += (sender, e) => FadeInTimer_Tick(form, e);
        }//-void-//

        private static void FadeInTimer_Tick(object sender, EventArgs e){
            var form = sender as Form;
            if (form == null) return;

            if (currentOpacity < targetOpacity){
                currentOpacity += opacityIncrement;
                form.Opacity = currentOpacity;
            }else fadeInTimer.Enabled = false; // Disable the timer when the target opacity is reached
        }//-void-//

        public static void EffectStart(Form form){
            FormElements.currentOpacity = 0.0; // Set initial opacity to 0
            form.Opacity = FormElements.currentOpacity;
            FormElements.fadeInTimer.Enabled = true; // Start the timer
        }//-void-//
    }//-class-//
}//-NameSpace-//
