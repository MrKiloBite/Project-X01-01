using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaccamApp
{
    public class Connect
    {
        public static SQLiteConnection connection = new SQLiteConnection("Data source=.\\Databased.db;Versiyon=3");
    }
}
