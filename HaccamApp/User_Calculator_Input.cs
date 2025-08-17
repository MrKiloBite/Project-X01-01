using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace HaccamApp
{
    public partial class User_Calculator_Input : Form
    {
        string keydownlabel_pretext = "Basılan Tuş : ";
        public User_Calculator_Input()
        {//+constructor+//
            InitializeComponent();
            FormElements.InitializeTimer(this);
            this.KeyPreview = true; // Crucial for receiving key events
            this.KeyPress += User_Calculator_Input_KeyPress;
            // Event handlers for focus changes
            this.Activated += (sender, args) => this.Opacity = 1.0; // Focused
            this.Deactivate += (sender, args) => this.Opacity = 0.8; // Not focused
        }//-constructor-//
        private void Label_QuickSet(string s) {label_caption_pressedbutton.Text = (keydownlabel_pretext + s);}//-void-//
        private void Label_QuickDo(char keyChar){label_caption_pressedbutton.Text = ($"Basılan Tuş : {keyChar}");}//-void-//
        private void User_Calculator_Input_KeyPress(object sender, KeyPressEventArgs e) {
            char keyChar = e.KeyChar;
                switch (keyChar){
                    case (char)Keys.Back:
                        Label_QuickSet("Silme(Backspace)");
                        button_delete_Click(null, null);
                        break;
                    case (char)Keys.Space:
                        Label_QuickSet("Boşluk");
                        break;
                case (char)Keys.Enter:
                    Button_OK();
                    Label_QuickSet("Enter");
                    break;
                default:
                    Label_QuickDo(keyChar);
                    break;
            }//-switch-//
            if (keyChar == Globals.shortcut_reset_calculator){
                button_reset_Click(null, null);
                Label_QuickSet("Temizle Kısayolu");
            }//-if-//
            else
            {
                switch (keyChar)
                {
                    case '0': button_zero_Click(null, null); break;
                    case '1': button_one_Click(null, null); break;
                    case '2': button_two_Click(null, null); break;
                    case '3': button_three_Click(null, null); break;
                    case '4': button_four_Click(null, null); break;
                    case '5': button_five_Click(null, null); break;
                    case '6': button_six_Click(null, null); break;
                    case '7': button_seven_Click(null, null); break;
                    case '8': button_eight_Click(null, null); break;
                    case '9': button_nine_Click(null, null); break;
                    case '.': button_dot_Click(null, null); break;
                    case ',': button_comma_Click(null, null); break;
                    case '-': button_minus_Click(null, null); break;
                    default: break; // Ignore keystrokes that don't match our set
                }//-switch-//
            }//-else-//
            GlobalScripts.CenterLabel(this, label_caption_pressedbutton);
        }//-void-//
        private void Acter(char number){
            if (ValidatePostDecimalDigits('.', 3) && ValidatePostCommaDigits(2)) textBox_userinput.Text += number; // Invoke the passed-in element as if it's a standard function
        }//-void-//
        private void button_zero_Click(object sender, EventArgs e) { Acter('0'); }
        private void button_one_Click(object sender, EventArgs e){ Acter('1'); }
        private void button_two_Click(object sender, EventArgs e){ Acter('2'); }
        private void button_three_Click(object sender, EventArgs e){ Acter('3'); }
        private void button_four_Click(object sender, EventArgs e){ Acter('4'); }
        private void button_five_Click(object sender, EventArgs e){ Acter('5'); }
        private void button_six_Click(object sender, EventArgs e){ Acter('6'); }
        private void button_seven_Click(object sender, EventArgs e){ Acter('7'); }
        private void button_eight_Click(object sender, EventArgs e){ Acter('8'); }
        private void button_nine_Click(object sender, EventArgs e){ Acter('9'); }
        private void button_reset_Click(object sender, EventArgs e){textBox_userinput.Clear();}
        private void button_delete_Click(object sender, EventArgs e){
            // Check if the textbox contains any text.
            if (textBox_userinput.Text.Length > 0){
                // Get the current text in the textbox.
                string currentText = textBox_userinput.Text;

                // Remove the last character from the text.
                string newText = currentText.Substring(0, currentText.Length - 1);

                // Set the new text in the textbox.
                textBox_userinput.Text = newText;
            }//-if-//
        }//-void-//

        private void button_cancel_Click(object sender, EventArgs e){this.Close();}

        private bool char_IsExisting(char specialcharacter){
            if (textBox_userinput.Text.Length > 0 && !string.IsNullOrEmpty(textBox_userinput.Text))
            {//+if textbox is not empty+//
                if (textBox_userinput.Text.Contains(specialcharacter)){//if already exists, show message instead 
                    GlobalConstants.ShowMessageBoxes(2);
                    return true;
                }//-if-// 
            }//-if textbox is not empty-//
            return false;
        }//-bool-//
        private void button_minus_Click(object sender, EventArgs e){
            if (char_IsExisting('-') == false){
                if (textBox_userinput.Text.Length == 0 || System.String.IsNullOrEmpty(textBox_userinput.Text)) textBox_userinput.Text += "-";
                else{
                    if (MessageBox.Show("Eksi işaretini (-) yalnızca en başta kullanabilirsiniz.\r\nDeğeri negatif bir değere döndürmek istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes){
                        if (char_IsExisting('-') == false) textBox_userinput.Text = ("-" + textBox_userinput.Text);
                        else MessageBox.Show("Mümkün değil, değer zaten negatif sembolü içeriyor.","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning); ;
                    }//-if-//
                }//-else-//
            }//-if-//
        }//-void-//
        private bool char_IsCleanBefore_IsDigitBefore(){
            if (textBox_userinput.Text.Length > 0 && textBox_userinput.Text[textBox_userinput.Text.Length - 1] != '_' && textBox_userinput.Text[textBox_userinput.Text.Length - 1] != '.' && textBox_userinput.Text[textBox_userinput.Text.Length - 1] != ',' && textBox_userinput.Text[textBox_userinput.Text.Length - 1] != ' ' && char.IsDigit(textBox_userinput.Text[textBox_userinput.Text.Length - 1]))
            {//if the last char is not special char and if it's a digit
                return true;
            }//-if-//
            else{
                GlobalConstants.ShowMessageBoxes(3);
                return false;
            }//-else-//
        }//-bool-//
        private void AddDot(){
            StringBuilder builder = new StringBuilder(textBox_userinput.Text);
            builder.Append(".");
            textBox_userinput.Text = builder.ToString();
        }//-void-//
        private 
            void PopMessage(string code){
            if (code == "hasComma") MessageBox.Show("Mümkün değil, değer zaten kuruş değerini belirten bir virgül işareti içeriyor. TRY para biriminin yazım kurallarına göre kuruşlardan sonra tekrar liralar gelemez.\r\nLütfen geçerli bir değer giriniz.", "Geçersiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (code == "hasDot") MessageBox.Show("Zaten nokta mevcut.\r\nÜç rakam arka arkaya geldiğinde ayırmak için kullanabilirsiniz.\r\nOnun dışında yalnızca tek kullanımlık hakkınız var.\r\nDoğru TRY yazım kuralları için kritik önem taşımaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (code == "hasDigitLast") MessageBox.Show("Son karakter bir rakam olmalıdır, özel karakter olamaz!", "Geçersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (code == "WrongDot") MessageBox.Show("Yazım yanlışı algılandı ve otomatik olarak değiştirilerek düzeltildi.\r\nTRY para biriminde kuruşları belli etmek için genellikle virgül kullanılmaktadır.\r\nSizin nokta kullandığınızı algıladık ve hemen değiştirdik.\r\nAmacımız size yardımcı olmak, böyle bir veri türü bulunmamaktadır. Lütfen dikkat ediniz.", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (code == "DoubleZero") MessageBox.Show("Yazım yanlışı algılandı ve otomatik olarak değiştirilerek düzeltildi.\r\nÜlkemizde sıfırla başlayarak sıfırla devam eden ve fiziki karşılığı olan bir para birimi yoktur.\r\nÇift sıfır girdiniz, tek sıfır ile kısıtladık.\r\nMatematikle çelişen bir sayı girmeye çalıştığınızı algıladık ve hemen değiştirdik.\r\nAmacımız size yardımcı olmak, böyle bir veri türü bulunmamaktadır. Lütfen dikkat ediniz.", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (code == "DigitAfterZero") MessageBox.Show("Yazım yanlışı algılandı ve otomatik olarak değiştirilerek düzeltildi.\r\nBaşında sıfır ve sonrasında rakamlar içeren bir para girişi geçersiz kabul edilir.\r\nÖrnekteki gibi türler geçersizdir :\r\n(Örnek : 0531 TRY veya 0013535 EUR).\r\nMatematikle çelişen bir sayı girmeye çalıştığınızı algıladık ve hemen değiştirdik.\r\nAmacımız size yardımcı olmak, böyle bir veri türü bulunmamaktadır. Lütfen dikkat ediniz.", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }//-void-//
        private void action_dotVoid(){
            string text = textBox_userinput.Text;
            // Check if there's a dot already existing
            bool hasDot = text.Contains('.');
            // Check if there's a comma existing before the dot sign
            bool hasComma = text.Contains(',');
            // Check if the last char is a digit
            bool hasDigitLast = char.IsDigit(text[text.Length - 1]);
            // Check if there are existing digits already
            int digitCount = text.Count(char.IsDigit);

            if (text.Length > 0){
                if (char.IsDigit(text[text.Length - 1])){
                    if (!hasComma){
                        if (!hasDot){
                            AddDot();
                        }else { PopMessage("hasDot"); }
                    }else { PopMessage("hasComma"); }
                }//-if-//
                else{ PopMessage("hasDigitLast"); }
            }//-if-//

        }//-void-//
        private void button_dot_Click(object sender, EventArgs e){
            action_dotVoid();
    }//-void-//

        private void button_comma_Click(object sender, EventArgs e){
                if (char_IsExisting(',') == false){
                    if (char_IsCleanBefore_IsDigitBefore() == true){textBox_userinput.Text += ",";}
                }//-if-//
        }//-void-//
        private bool ValidatePostDecimalDigits(char decimalSeparator, int maximumDigits)
        {
            int separatorIndex = textBox_userinput.Text.IndexOf(decimalSeparator);

            if (separatorIndex >= 0)
            {
                if (textBox_userinput.Text.Contains(','))
                { //Check for a pre-existing comma
                    return true; // Immediately allow input after the decimal when the TRY comma rule is active
                }

                // Standard digit limit enforcement when no comma was used yet
                int lengthAfterSeparator = textBox_userinput.Text.Length - separatorIndex - 1;
                return lengthAfterSeparator < maximumDigits;
            }

            return true;
        }
        private bool ValidatePostCommaDigits(int maximumDigits){
            int commaIndex = textBox_userinput.Text.IndexOf(',');

            if (commaIndex >= 0)
            {
                int lengthAfterComma = textBox_userinput.Text.Length - commaIndex - 1;
                if (!textBox_userinput.Text.Contains('.'))
                {
                    //Globals.postCommaDigitLimit = 2; // Increased if a comma comes with no prior decimal
                }

                if (lengthAfterComma >= Globals.postCommaDigitLimit)
                {
                    //Globals.postCommaDigitLimit = 2; // Reset the limit
                    return false;
                }
                else
                {
                    return true;
                }

            }

            return true; // Default to allowing input
        }
        private void FixValue(System.Windows.Forms.TextBox txbx){
            if (txbx.Text.Length >= 2 && txbx.Text[0] == '0') {
                txbx.Text = txbx.Text[1].ToString();}
            PopMessage("DigitAfterZero");
        }//-void-//
        private void textBox_userinput_TextChanged(object sender, EventArgs e){
            if (textBox_userinput.Text.Length > 0 && textBox_userinput.Text.Length == 2)
            {
                if (textBox_userinput.Text[0] == '0')
                {
                    if (textBox_userinput.Text[1] == '.')
                    {
                        textBox_userinput.Text = "0,";
                        PopMessage("WrongDot");
                        if (textBox_userinput.Text[1] == '0')
                        {
                            textBox_userinput.Text = "0";
                            PopMessage("DoubleZero");
                        }//-if-//
                    }//-if-//
                        if (char.IsDigit(textBox_userinput.Text[1]))
                        {
                            FixValue(textBox_userinput);
                        }//-if-//
                }//-if-//
            }//-if-//
        }//void-//

        public void Button_OK(){
            this.DialogResult = DialogResult.OK;
            this.Close();
        }//-void-//
        private void button_ok_Click(object sender, EventArgs e){
            Button_OK();
        }//-void-//

        private void User_Calculator_Input_Load(object sender, EventArgs e){
            FormElements.EffectStart(this);
        }//-void-//
        private void User_Calculator_Input_KeyDown(object sender, KeyEventArgs e){
            
        }//-void-//

        private void label_caption_pressedbutton_TextChanged(object sender, EventArgs e){
            GlobalScripts.CenterLabel(this,label_caption_pressedbutton);
        }//-void-//
    }//-class-//
}//-namespace-//
