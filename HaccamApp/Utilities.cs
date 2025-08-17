using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace HaccamApp
{
    /// <summary>
    /// Proje genelinde kullanılacak yardımcı (utility) metotları barındıran statik sınıf.
    /// </summary>
    public static class Utilities
    {
        /// <summary>
        /// ComboBox içeriğini bir metin dosyasına kaydeder.
        /// </summary>
        public static void SaveComboBoxItems(string fileName, List<string> items)
        {
            try
            {
                File.WriteAllLines(fileName, items);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya yazma hatası ({fileName}): {ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Bir metin dosyasından okuduğu verilerle ComboBox'ı doldurur.
        /// </summary>
        public static void LoadComboBoxItems(ComboBox comboBox, List<string> items, string fileName)
        {
            try
            {
                if (File.Exists(fileName))
                {
                    items.Clear();
                    items.AddRange(File.ReadAllLines(fileName));
                }
                else
                {
                    // Dosya yoksa, varsayılan bir değerle oluşturulur.
                    items.Clear();
                    items.Add("YOK");
                    File.WriteAllLines(fileName, items);
                }

                comboBox.DataSource = null;
                comboBox.DataSource = items;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya okuma hatası ({fileName}): {ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Kullanıcıdan metin girdisi almak için bir diyalog penceresi gösterir.
        /// </summary>
        public static string ShowInputDialog(string prompt)
        {
            using (Form promptForm = new Form
            {
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = prompt,
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                TextBox textBox = new TextBox { Left = 50, Top = 20, Width = 400 };
                Button confirmation = new Button { Text = "Tamam", Left = 350, Width = 100, Top = 50, DialogResult = DialogResult.OK };
                confirmation.Click += (sender, e) => { promptForm.Close(); };
                promptForm.Controls.Add(textBox);
                promptForm.Controls.Add(confirmation);
                promptForm.AcceptButton = confirmation;

                return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }

        /// <summary>
        /// Verilen doğum tarihine göre burç bilgisini döndürür.
        /// </summary>
        public static string GetZodiacSign(DateTime birthdate)
        {
            int day = birthdate.Day;
            int month = birthdate.Month;
            if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) return "Koç";
            if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) return "Boğa";
            if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return "İkizler";
            if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return "Yengeç";
            if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return "Aslan";
            if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return "Başak";
            if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return "Terazi";
            if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return "Akrep";
            if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return "Yay";
            if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return "Oğlak";
            if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return "Kova";
            return "Balık";
        }
    }
}
