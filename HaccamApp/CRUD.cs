using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaccamApp
{
    public class CRUD
    {
        static DataTable dt;
        public static DataTable Listem(string sql)
        {
            dt = new DataTable();
            SQLiteDataAdapter adtr = new SQLiteDataAdapter(sql, Connect.connection);
            adtr.Fill(dt);
            return dt;
        }
        public static bool ESG(string sql){
                int dogrula = 0;
                SQLiteCommand command = new SQLiteCommand(sql, Connect.connection);
                Connect.connection.Open();
                dogrula = command.ExecuteNonQuery();
                Connect.connection.Close();
            if (dogrula == 0) return false;
            else return true;
        }//-bool ESG-//
    }//-CLASS-//
}//-namespace-//
