namespace DevTracker.Models
{
    public class FullTimeDeveloper : Developer
    {
        public override string StatusKontrak => "Fulltime";

        public override double HitungSkor()
        {
            return 10 * FiturSelesai - 5 * JumlahBug;
        }

        public override decimal HitungGaji()
        {
            decimal gaji = 5_000_000m + (decimal)HitungSkor() * 20_000m;
            return gaji < 0 ? 0 : gaji;
        }
    }
}
