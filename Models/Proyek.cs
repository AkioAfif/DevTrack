namespace DevTracker.Models
{
    public class Proyek : Entitas
    {
        private string _nama = string.Empty;
        private string _client = string.Empty;
        private long _budget;

        public string NamaProyek
        {
            get => _nama;
            set => _nama = Validasi(value, "Nama proyek");
        }

        public string Client
        {
            get => _client;
            set => _client = Validasi(value, "Client");
        }

        public long Budget
        {
            get => _budget;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Budget tidak boleh negatif.");
                _budget = value;
            }
        }

        private static string Validasi(string value, string label)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{label} wajib diisi.");
            string hasil = value.Trim();
            if (hasil.Length > 100)
                throw new ArgumentException($"{label} maksimal 100 karakter.");
            return hasil;
        }

        public override string Deskripsi()
        {
            return $"{NamaProyek} ({Client}), budget Rp {Budget:N0}";
        }
    }
}
