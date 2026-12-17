namespace DevTracker.Models
{
    public class FreelanceDeveloper : Developer
    {
        public override string StatusKontrak => "Freelance";

        public override double HitungSkor()
        {
            if (FiturSelesai == 0)
                return 0;
            double skor = 100 * (1 - (2.0 * JumlahBug) / (3.0 * FiturSelesai));
            return Math.Max(0, skor);
        }

        public override decimal HitungGaji()
        {
            double skor = HitungSkor();
            decimal tarif;
            if (skor >= 80)
                tarif = 500_000m;
            else if (skor >= 50)
                tarif = 400_000m;
            else
                tarif = 250_000m;
            return tarif * FiturSelesai;
        }
    }
}
