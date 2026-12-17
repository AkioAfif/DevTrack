namespace DevTracker.Models
{
    public abstract class Entitas
    {
        private int _id;

        public int Id
        {
            get => _id;
            set
            {
                if (value < 0)
                    throw new ArgumentException("ID tidak boleh negatif.");
                _id = value;
            }
        }

        public abstract string Deskripsi();
    }
}
