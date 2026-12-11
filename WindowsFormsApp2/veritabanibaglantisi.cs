using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    internal class veritabanibaglantisi
    {
        public SqlConnection baglanti_gerceklestir()
        {
            SqlConnection baglanti = new SqlConnection(@"Server=DESKTOP-SPJPRDV\SQLEXPRESS;Database=ogrenci;Trusted_Connection=True;");
            baglanti.Open();
            return baglanti;
            
        }
    }
}
