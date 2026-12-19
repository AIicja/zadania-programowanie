namespace BasenApp
{
    public interface ICennik
    {
        decimal ObliczCene(Karnet karnet);
    }

    public class CennikZwykly : ICennik
    {
        public decimal ObliczCene(Karnet karnet)
        {
            return karnet.Cena;
        }
    }

    public class CennikWakacyjny : ICennik
    {
        public decimal ObliczCene(Karnet karnet)
        {
            return karnet.Cena * 0.80m;
        }
    }
}
