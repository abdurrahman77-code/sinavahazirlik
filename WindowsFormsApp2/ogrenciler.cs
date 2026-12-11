using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    internal class ogrenciler
    {
        public string ogrenciAd { get; set; }
        public string ogrenciSoyad { get; set; }

        public int ogrenciNo { get; set; }
        public int ogrenciİd { get; set; }

        SqlConnection baglanti;
        SqlCommand komut;
        


        public ogrenciler()
        {
            veritabanibaglantisi vt = new veritabanibaglantisi();
            baglanti = vt.baglanti_gerceklestir();
            komut = new SqlCommand();
            komut.Connection = baglanti;
            

        }
        public void ekle()
        {
            komut.CommandText = "INSERT INTO ogrenciler (ogrenciAd, ogrenciSoyad, ogrenciNo, ogrenciİd) VALUES (@ad, @soyad, @no, @id)";
            komut.Parameters.AddWithValue("@ad", ogrenciAd);
            komut.Parameters.AddWithValue("@soyad", ogrenciSoyad);
            komut.Parameters.AddWithValue("@no", ogrenciNo);
            komut.Parameters.AddWithValue("@id", ogrenciİd);
                komut.ExecuteNonQuery();
        }

        public void sil()
        {
            komut.CommandText = "DELETE FROM ogrenciler WHERE ogrenciİd=@id";
            komut.Parameters.AddWithValue("@id", ogrenciİd);
            komut.ExecuteNonQuery();
            
        }

        public void guncelle()
        {
            komut.CommandText ="UPDATE ogrenciler SET ogrenciAd=@ad, ogrenciSoyad=@soyad, ogrenciNo=@no, ogrenciİd=@id";
            komut.Parameters.AddWithValue("@ad", ogrenciAd);
            komut.Parameters.AddWithValue("@soyad", ogrenciSoyad);
            komut.Parameters.AddWithValue("@no", ogrenciNo);
            komut.Parameters.AddWithValue("@id", ogrenciİd);
            komut.ExecuteNonQuery();
        }

        public DataTable listele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter dataadapter= new SqlDataAdapter("SELECT * FROM ogrenciler",baglanti);
            dataadapter.Fill(dt);
            return dt;

        }




    }
}
