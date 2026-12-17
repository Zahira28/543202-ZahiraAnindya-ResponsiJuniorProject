using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace senpro
{
    public class DeveloperRepository : AbstractRepository
    {
        object Exec(string sql, DataTable dt, params NpgsqlParameter[] p)
        {
            try
            {
                using (var c = new Npgsql.NpgsqlConnection(cs))
                using (var cmd = new Npgsql.NpgsqlCommand(sql, c))
                {
                    cmd.Parameters.AddRange(p);
                    c.Open();
                    if (dt == null) return cmd.ExecuteScalar();
                    dt.Clear();
                    dt.Load(cmd.ExecuteReader());
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public override void LoadData(DataTable dt)
        {
            Exec("SELECT * FROM developer", dt);
        }
        public override void Insert(developer dev)
        {
            Exec("INSERT INTO developer (id_proyek, nama_developer, status_kontrak, fitur_selesai, jumlah_bug) VALUES (@id_developer, @nama_developer, @status_kontrak, @fitur_selesai, @jumlah_bug)",

        }

        public override void UpdateData(developer dev)
        {
            Exec("UPDATE developer SET nama_developer = @nama_developer, status_kontrak = @status_kontrak, fitur_selesai = @fitur_selesai, jumlah_bug = @jumlah_bug WHERE id_developer = @id_developer",
                null,
                new Npgsql.NpgsqlParameter("@id_developer", dev.IdDeveloper),
                new Npgsql.NpgsqlParameter("@nama_developer", dev.NamaDeveloper),
                new Npgsql.NpgsqlParameter("@status_kontrak", dev.status_kontrak),
                new Npgsql.NpgsqlParameter("@fitur_selesai", dev.fitur_selesai),
                new Npgsql.NpgsqlParameter("@jumlah_bug", dev.jumlah_bug));
        }

        public override void DeleteData(developer dev)
        {
            Exec("DELETE FROM developer WHERE id_developer = @id_developer",
                null,
                new Npgsql.NpgsqlParameter("@id_developer", dev.IdDeveloper));
        }