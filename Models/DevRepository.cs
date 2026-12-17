using System.Data;
using Npgsql;

namespace DevTracker.Models
{
    public class DevRepository
    {
        private readonly string connString =
            "Host=localhost;Port=5435;Username=postgres;Password=informatika;Database=devtracker";

        public DataTable GetDevelopers()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public DataTable GetProyek()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT * FROM proyek_select()", conn);
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public int Insert(Developer d)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT dev_insert(@nama, @id_proyek, @status, @fitur, @bug)", conn);
            cmd.Parameters.AddWithValue("nama", d.NamaDev);
            cmd.Parameters.AddWithValue("id_proyek", d.IdProyek);
            cmd.Parameters.AddWithValue("status", d.StatusKontrak);
            cmd.Parameters.AddWithValue("fitur", d.FiturSelesai);
            cmd.Parameters.AddWithValue("bug", d.JumlahBug);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int Update(Developer d)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT dev_update(@id, @nama, @id_proyek, @status, @fitur, @bug)", conn);
            cmd.Parameters.AddWithValue("id", d.Id);
            cmd.Parameters.AddWithValue("nama", d.NamaDev);
            cmd.Parameters.AddWithValue("id_proyek", d.IdProyek);
            cmd.Parameters.AddWithValue("status", d.StatusKontrak);
            cmd.Parameters.AddWithValue("fitur", d.FiturSelesai);
            cmd.Parameters.AddWithValue("bug", d.JumlahBug);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int Delete(int idDev)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT dev_delete(@id)", conn);
            cmd.Parameters.AddWithValue("id", idDev);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
