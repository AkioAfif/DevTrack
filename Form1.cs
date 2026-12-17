using System.Data;
using DevTracker.Models;

namespace DevTracker
{
    public partial class Form1 : Form
    {
        private readonly DevRepository repo = new();
        private int? idTerpilih;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            MuatProyek();
            MuatData();
            Reset();
        }

        private void MuatProyek()
        {
            try
            {
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                cbProyek.DataSource = repo.GetProyek();
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private void MuatData()
        {
            try
            {
                DataTable dt = repo.GetDevelopers();
                dt.Columns.Add("skor", typeof(double));
                dt.Columns.Add("total_gaji", typeof(decimal));
                dt.Columns.Add("keterangan", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    Developer dev = BuatDariBaris(row);
                    row["skor"] = dev.HitungSkor();
                    row["total_gaji"] = dev.HitungGaji();
                    row["keterangan"] = dev.Keterangan();
                }

                dgvDeveloper.DataSource = dt;
                dgvDeveloper.Columns["id_proyek"]!.Visible = false;
                dgvDeveloper.Columns["budget"]!.Visible = false;
                dgvDeveloper.Columns["id_dev"]!.HeaderText = "ID";
                dgvDeveloper.Columns["nama_dev"]!.HeaderText = "Nama Developer";
                dgvDeveloper.Columns["nama_proyek"]!.HeaderText = "Proyek";
                dgvDeveloper.Columns["status_kontrak"]!.HeaderText = "Status Kontrak";
                dgvDeveloper.Columns["fitur_selesai"]!.HeaderText = "Fitur Selesai";
                dgvDeveloper.Columns["jumlah_bug"]!.HeaderText = "Jumlah Bug";
                dgvDeveloper.Columns["skor"]!.HeaderText = "Skor";
                dgvDeveloper.Columns["total_gaji"]!.HeaderText = "Total Gaji";
                dgvDeveloper.Columns["keterangan"]!.HeaderText = "Keterangan";
                dgvDeveloper.Columns["skor"]!.DefaultCellStyle.Format = "F2";
                dgvDeveloper.Columns["total_gaji"]!.DefaultCellStyle.Format = "'Rp' #,##0";

                dgvProyek.DataSource = repo.GetProyek();
                dgvProyek.Columns["id_proyek"]!.HeaderText = "ID";
                dgvProyek.Columns["nama_proyek"]!.HeaderText = "Nama Proyek";
                dgvProyek.Columns["client"]!.HeaderText = "Client";
                dgvProyek.Columns["budget"]!.HeaderText = "Budget";

                dgvDeveloper.ClearSelection();
                dgvProyek.ClearSelection();
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private static Developer BuatDariBaris(DataRow row)
        {
            Developer dev = Developer.Buat(row["status_kontrak"].ToString() ?? string.Empty);
            dev.Id = Convert.ToInt32(row["id_dev"]);
            dev.NamaDev = row["nama_dev"].ToString() ?? string.Empty;
            dev.IdProyek = Convert.ToInt32(row["id_proyek"]);
            dev.FiturSelesai = Convert.ToInt32(row["fitur_selesai"]);
            dev.JumlahBug = Convert.ToInt32(row["jumlah_bug"]);
            dev.BudgetProyek = Convert.ToInt64(row["budget"]);
            return dev;
        }

        private Developer AmbilDariInput()
        {
            if (cbProyek.SelectedValue == null)
                throw new ArgumentException("Pilih proyek terlebih dahulu.");

            Developer dev = Developer.Buat(cbStatus.Text);
            dev.NamaDev = tbNama.Text;
            dev.IdProyek = Convert.ToInt32(cbProyek.SelectedValue);
            dev.FiturSelesai = (int)nudFitur.Value;
            dev.JumlahBug = (int)nudBug.Value;
            return dev;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = AmbilDariInput();
                int status = repo.Insert(dev);
                TampilStatus(status, "ditambahkan", "Proyek tidak ditemukan.");
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idTerpilih == null)
            {
                MessageBox.Show("Pilih data developer di tabel terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Developer dev = AmbilDariInput();
                dev.Id = idTerpilih.Value;
                int status = repo.Update(dev);
                TampilStatus(status, "diperbarui", "Developer atau proyek tidak ditemukan.");
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (idTerpilih == null)
            {
                MessageBox.Show("Pilih data developer di tabel terlebih dahulu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult jawab = MessageBox.Show(
                $"Yakin ingin menghapus developer \"{tbNama.Text}\"?", "Konfirmasi Hapus",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (jawab != DialogResult.Yes) return;

            try
            {
                int status = repo.Delete(idTerpilih.Value);
                TampilStatus(status, "dihapus", "Developer tidak ditemukan.");
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private void dgvDeveloper_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                if (dgvDeveloper.Rows[e.RowIndex].DataBoundItem is not DataRowView view) return;
                DataRow row = view.Row;

                idTerpilih = Convert.ToInt32(row["id_dev"]);
                tbNama.Text = row["nama_dev"].ToString();
                cbProyek.SelectedValue = Convert.ToInt32(row["id_proyek"]);
                cbStatus.SelectedItem = row["status_kontrak"].ToString();
                nudFitur.Value = Convert.ToInt32(row["fitur_selesai"]);
                nudBug.Value = Convert.ToInt32(row["jumlah_bug"]);

                TampilInfo(BuatDariBaris(row));
            }
            catch (Exception ex) { TampilError(ex); }
        }

        private void TampilInfo(Entitas item)
        {
            lblTerpilih.Text = "Terpilih: " + item.Deskripsi();
        }

        private void dgvProyek_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvProyek.Columns[e.ColumnIndex].Name != "budget") return;

            e.Value = Convert.ToInt64(e.Value).ToString("'Rp' #,##0");
            e.FormattingApplied = true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void Reset()
        {
            idTerpilih = null;
            tbNama.Clear();
            if (cbProyek.Items.Count > 0) cbProyek.SelectedIndex = 0;
            if (cbStatus.Items.Count > 0) cbStatus.SelectedIndex = 0;
            nudFitur.Value = 0;
            nudBug.Value = 0;
            dgvDeveloper.ClearSelection();
            lblTerpilih.Text = "Terpilih: -";
        }

        private void TampilStatus(int status, string aksi, string pesan404)
        {
            if (status == 200 || status == 201)
            {
                MessageBox.Show($"Data developer berhasil {aksi}.", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatData();
                Reset();
            }
            else if (status == 404)
            {
                MessageBox.Show($"Gagal: {pesan404}", "Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Status tidak dikenal: {status}", "Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void TampilError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
