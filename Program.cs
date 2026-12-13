namespace GIK299_L2_Labbgrupp36;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet maj. Konstruktorn laddar in temperaturerna direkt.
        Temperaturmatning maj = new Temperaturmatning();

        // Kör analyserna genom att använda objektets metoder
        maj.SkrivUtAlla();
        Console.WriteLine($"Medeltemperatur: {maj.BeraknaMedel():F1} grader");
        maj.SkrivUtHogsta();
        maj.SkrivUtLagsta();
        Console.WriteLine($"Median: {maj.BeraknaMedian():F1} grader");
    }
}