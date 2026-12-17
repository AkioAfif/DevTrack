namespace DevTracker.Models
{
    public abstract class Developer : Entitas
    {
        private string _nama = string.Empty;
        private int _fiturSelesai;
        private int _jumlahBug;

        public string NamaDev
        {
            get => _nama;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama developer wajib diisi.");
                string hasil = value.Trim();
                if (hasil.Length > 100)
                    throw new ArgumentException("Nama developer maksimal 100 karakter.");
                _nama = hasil;
            }
        }

        public int FiturSelesai
        {
            get => _fiturSelesai;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fitur selesai tidak boleh negatif.");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get => _jumlahBug;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Jumlah bug tidak boleh negatif.");
                _jumlahBug = value;
            }
        }

        public int IdProyek { get; set; }

        public long BudgetProyek { get; set; }

        public abstract string StatusKontrak { get; }

        public abstract double HitungSkor();

        public abstract decimal HitungGaji();

        public bool MelebihiBudget()
        {
            return HitungGaji() > BudgetProyek;
        }

        public string Keterangan()
        {
            return MelebihiBudget() ? "Melebihi Budget" : "Sesuai Budget";
        }

        public override string Deskripsi()
        {
            return $"{NamaDev} ({StatusKontrak}): skor {HitungSkor():F2}, gaji Rp {HitungGaji():N0}";
        }

        public static Developer Buat(string status)
        {
            return status switch
            {
                "Fulltime" => new FullTimeDeveloper(),
                "Freelance" => new FreelanceDeveloper(),
                _ => throw new ArgumentException("Status kontrak harus Fulltime atau Freelance.")
            };
        }
    }
}
