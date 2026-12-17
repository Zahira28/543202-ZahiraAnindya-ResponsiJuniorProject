using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace senpro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshData(); LoadCombo();
        }
        void RefreshData()
        {
            DataTable dt = new DataTable();
            DeveloperRepository repo = new DeveloperRepository();
            repo.LoadData(dt);
            dataGridView1.DataSource = dt;
        }
        void LoadCombo()
        {
            try
            {
                using (var c = new Npgsql.NpgsqlConnection("Host = localhost; Port = 5432; Database = praktikum; Username = postgres; Password = zahira")) ;
                var t = new DataTable();
                new Npgsql.NpgsqlDataAdapter("SELECT id_proyek FROM proyek", c).Fill(t);
                cbProyek.DataSource = t;
                cbProyek.DisplayMember = "id_proyek";
                cbProyek.ValueMember = "id_proyek";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        developer Read()
        {
            if (tbNama.Text == "" || tbFitur.Text == "" || tbBug.Text == "")
            {
                MessageBox.Show("Data tidak boleh kosong");
                return null;
            }
            return new developer
            {
                NamaDeveloper = tbNama.Text,
                IdProyek = cbProyek.SelectedValue.ToString(),
                status_kontrak = cbStatus.SelectedItem.ToString(),
                fitur_selesai = int.Parse(tbFitur.Text),
                jumlah_bug = int.Parse(tbBug.Text)
            };
        }


        private void button1_Click(object sender, EventArgs e)
        {
            var dev = Read();
            if (dev == null) return;
            AbstractRepository.InsertData(dev);
            RefreshData();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dari tabel");
                return;
            }
            var dev = Read();
            if (dev == null) return;
            repo.UpdateData(dev);
            RefreshData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dari tabel");
                return;
            }
            if (MessageBox.Show("Apakah anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                AbstractRepository.Delete(new developer { IdDeveloper = dataGridView1.SelectedRows[0].Cells["id_developer"].Value.ToString() });
                RefreshData();
            }   

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            tbNama.Text = row.Cells["nama_developer"].Value.ToString();
            cbProyek.SelectedValue = row.Cells["id_proyek"].Value.ToString();
        }
    }
}
