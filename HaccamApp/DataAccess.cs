using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HaccamApp
{
    public static class DataAccess
    {
        private static readonly string connectionString = "Data source=.\\Databased.db;Version=3";

        private static SQLiteConnection GetConnection()
        {
            var connection = new SQLiteConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası: {ex.Message}", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static DataTable GetDataTable(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var connection = GetConnection())
                {
                    if (connection == null) return null;
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri okuma hatası: {ex.Message}\nSorgu: {sql}", "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool AddMusteri(Musteri m)
        {
            string sql = @"INSERT INTO MUSTERI (Ad, Soyad, MusteriTuru, Hesap, SonSatinAlma, Acenta, Depozito, DogumTarihi, Telefon, Eposta, AdresDaire, AdresSokak, AdresMahalle, AdresIlce, AdresSehir, AdresBolge, AdresUlke, Cinsiyet, KayitTarihi, Aktif, IsDeleted, IsArchived, Notlar) 
                           VALUES (@Ad, @Soyad, @MusteriTuru, @Hesap, @SonSatinAlma, @Acenta, @Depozito, @DogumTarihi, @Telefon, @Eposta, @AdresDaire, @AdresSokak, @AdresMahalle, @AdresIlce, @AdresSehir, @AdresBolge, @AdresUlke, @Cinsiyet, @KayitTarihi, @Aktif, @IsDeleted, @IsArchived, @Notlar)";
            return ExecuteMusteriCommand(sql, m);
        }

        public static bool UpdateMusteri(Musteri m)
        {
            string sql = @"UPDATE MUSTERI SET 
                           Ad = @Ad, Soyad = @Soyad, MusteriTuru = @MusteriTuru, Hesap = @Hesap, SonSatinAlma = @SonSatinAlma, Acenta = @Acenta, Depozito = @Depozito, DogumTarihi = @DogumTarihi, Telefon = @Telefon, Eposta = @Eposta, 
                           AdresDaire = @AdresDaire, AdresSokak = @AdresSokak, AdresMahalle = @AdresMahalle, AdresIlce = @AdresIlce, AdresSehir = @AdresSehir, AdresBolge = @AdresBolge, AdresUlke = @AdresUlke, 
                           Cinsiyet = @Cinsiyet, Aktif = @Aktif, IsDeleted = @IsDeleted, IsArchived = @IsArchived, Notlar = @Notlar
                           WHERE ID = @ID";
            return ExecuteMusteriCommand(sql, m);
        }
        
        /// <summary>
        /// Bir müşterinin durumunu (silinmiş, arşivlenmiş) günceller.
        /// </summary>
        /// <param name="musteriId">Müşteri ID'si</param>
        /// <param name="field">Güncellenecek alan ('IsDeleted' veya 'IsArchived')</param>
        /// <param name="state">Yeni durum (true/false)</param>
        private static bool SetMusteriState(int musteriId, string field, bool state)
        {
            // Sadece izin verilen alanların güncellendiğinden emin olalım.
            if (field != "IsDeleted" && field != "IsArchived") return false;

            string sql = $"UPDATE MUSTERI SET {field} = @State WHERE ID = @ID";
            try
            {
                using (var connection = GetConnection())
                {
                    if (connection == null) return false;
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@State", state ? 1 : 0);
                        command.Parameters.AddWithValue("@ID", musteriId);
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Durum güncelleme hatası: {ex.Message}", "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Bir müşteriyi çöp kutusuna gönderir veya geri yükler.
        /// </summary>
        public static bool SetDeletedStatus(int musteriId, bool isDeleted)
        {
            return SetMusteriState(musteriId, "IsDeleted", isDeleted);
        }

        /// <summary>
        /// Bir müşteriyi arşive gönderir veya arşivden çıkarır.
        /// </summary>
        public static bool SetArchivedStatus(int musteriId, bool isArchived)
        {
            return SetMusteriState(musteriId, "IsArchived", isArchived);
        }

        /// <summary>
        /// Bir müşteri kaydını veritabanından kalıcı olarak siler.
        /// </summary>
        public static bool PermanentDeleteMusteri(int musteriId)
        {
            string sql = "DELETE FROM MUSTERI WHERE ID = @ID";
            try
            {
                using (var connection = GetConnection())
                {
                    if (connection == null) return false;
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", musteriId);
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kalıcı silme hatası: {ex.Message}", "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static bool ExecuteMusteriCommand(string sql, Musteri m)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    if (connection == null) return false;
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", m.ID);
                        command.Parameters.AddWithValue("@Ad", m.Ad);
                        command.Parameters.AddWithValue("@Soyad", m.Soyad);
                        command.Parameters.AddWithValue("@MusteriTuru", m.MusteriTuru);
                        command.Parameters.AddWithValue("@Hesap", m.Hesap);
                        command.Parameters.AddWithValue("@SonSatinAlma", m.SonSatinAlma);
                        command.Parameters.AddWithValue("@Acenta", m.Acenta);
                        command.Parameters.AddWithValue("@Depozito", m.Depozito);
                        command.Parameters.AddWithValue("@DogumTarihi", m.DogumTarihi);
                        command.Parameters.AddWithValue("@Telefon", m.Telefon);
                        command.Parameters.AddWithValue("@Eposta", m.Eposta);
                        command.Parameters.AddWithValue("@AdresDaire", m.AdresDaire);
                        command.Parameters.AddWithValue("@AdresSokak", m.AdresSokak);
                        command.Parameters.AddWithValue("@AdresMahalle", m.AdresMahalle);
                        command.Parameters.AddWithValue("@AdresIlce", m.AdresIlce);
                        command.Parameters.AddWithValue("@AdresSehir", m.AdresSehir);
                        command.Parameters.AddWithValue("@AdresBolge", m.AdresBolge);
                        command.Parameters.AddWithValue("@AdresUlke", m.AdresUlke);
                        command.Parameters.AddWithValue("@Cinsiyet", m.Cinsiyet);
                        command.Parameters.AddWithValue("@KayitTarihi", m.KayitTarihi);
                        command.Parameters.AddWithValue("@Aktif", m.Aktif);
                        command.Parameters.AddWithValue("@IsDeleted", m.IsDeleted);
                        command.Parameters.AddWithValue("@IsArchived", m.IsArchived);
                        command.Parameters.AddWithValue("@Notlar", m.Notlar);
                        
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri işleme hatası: {ex.Message}", "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
