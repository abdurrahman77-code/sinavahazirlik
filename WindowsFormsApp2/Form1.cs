using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int secilenİD = -1;
        private void Form1_Load(object sender, EventArgs e)
        {

            ogrenciler ogrenci = new ogrenciler();
            dgw.DataSource = ogrenci.listele();
        }

        private void dgw_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgw_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            secilenİD = Convert.ToInt32(dgw.CurrentRow.Cells[0].Value);
            txdad.Text = dgw.CurrentRow.Cells[1].Value.ToString();
            txdsoyad.Text = dgw.CurrentRow.Cells[2].Value.ToString();
            txdno.Text = dgw.CurrentRow.Cells[3].Value.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ogrenciler ogrenci = new ogrenciler();
            ogrenci.ogrenciAd = txdad.Text;
            ogrenci.ogrenciSoyad = txdsoyad.Text;
            ogrenci.ogrenciNo = int.Parse(txdno.Text);
            ogrenci.ekle();
            dgw.DataSource = ogrenci.listele();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            ogrenciler ogrenci = new ogrenciler();
            ogrenci.ogrenciİd = secilenİD;
            ogrenci.sil();
            dgw.DataSource = ogrenci.listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ogrenciler ogrenci = new ogrenciler();
            ogrenci.ogrenciİd = secilenİD;
            ogrenci.ogrenciAd = txdad.Text;
            ogrenci.ogrenciSoyad = txdsoyad.Text;
            ogrenci.ogrenciNo = int.Parse(txdno.Text);
            ogrenci.guncelle();
            dgw.DataSource = ogrenci.listele();
        }
    }
}
